using System;
using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    /// <summary>One inventory slot's contents: an item and how many of it. Empty when item is null.</summary>
    [Serializable]
    public struct ItemStack
    {
        public Item item;
        [Min(0)] public int amount;

        public ItemStack(Item item, int amount)
        {
            this.item = item;
            this.amount = item != null ? amount : 0;
        }

        public static readonly ItemStack Empty = default;

        public bool IsEmpty => item == null || amount <= 0;
        /// <summary>How many more of the item this stack takes.</summary>
        public int Space => IsEmpty ? 0 : Mathf.Max(0, item.MaxStack - amount);
    }

    /// <summary>The save form of a stack: the item's id, so it can be found in the ItemDatabase again.</summary>
    [Serializable]
    public struct ItemStackData
    {
        public int slot;
        public string itemId;
        public int amount;
    }

    /// <summary>
    /// A fixed number of slots holding item stacks. The data behind the player's inventory and every storage object;
    /// the UI only shows it and asks it to change. Moving between two inventories is <see cref="Move"/>.
    /// </summary>
    [Serializable]
    public class Inventory
    {
        [SerializeField] private List<ItemStack> slots = new();

        /// <summary>Raised with the slot index whenever a slot's contents change.</summary>
        public event Action<int> SlotChanged;
        /// <summary>Raised when the number of slots changes or everything is replaced.</summary>
        public event Action Rebuilt;

        /// <summary>Which items this inventory takes, such as only materials in a material chest. Null takes everything.</summary>
        public Predicate<Item> Filter { get; set; }

        public Inventory(int capacity) => Resize(capacity);

        public bool Accepts(Item item) => item != null && (Filter == null || Filter(item));

        public int Capacity => slots.Count;
        public ItemStack this[int index] => slots[index];
        public IReadOnlyList<ItemStack> Slots => slots;

        public bool IsValidIndex(int index) => index >= 0 && index < slots.Count;

        /// <summary>Changes the number of slots. Shrinking drops what was in the removed slots.</summary>
        public void Resize(int capacity)
        {
            capacity = Mathf.Max(0, capacity);
            while (slots.Count < capacity) slots.Add(ItemStack.Empty);
            if (slots.Count > capacity) slots.RemoveRange(capacity, slots.Count - capacity);
            Rebuilt?.Invoke();
        }

        #region Queries

        public int Count(Item item)
        {
            if (item == null) return 0;
            var total = 0;
            foreach (var stack in slots) if (stack.item == item) total += stack.amount;
            return total;
        }

        public bool Contains(Item item, int amount = 1) => Count(item) >= amount;

        public int IndexOf(Item item)
        {
            for (var i = 0; i < slots.Count; i++) if (slots[i].item == item && !slots[i].IsEmpty) return i;
            return -1;
        }

        public int FirstEmptySlot()
        {
            for (var i = 0; i < slots.Count; i++) if (slots[i].IsEmpty) return i;
            return -1;
        }

        /// <summary>How many of the item would fit, filling partial stacks first and then empty slots.</summary>
        public int SpaceFor(Item item)
        {
            if (!Accepts(item)) return 0;
            var space = 0;
            foreach (var stack in slots)
            {
                if (stack.IsEmpty) space += item.MaxStack;
                else if (stack.item == item) space += stack.Space;
            }
            return space;
        }

        #endregion

        #region Adding and removing

        /// <summary>Adds as many as fit: topping up stacks of the item first, then empty slots. Returns how many didn't fit.</summary>
        public int Add(Item item, int amount = 1)
        {
            if (amount <= 0) return 0;
            if (!Accepts(item)) return amount;

            for (var i = 0; i < slots.Count && amount > 0; i++)
            {
                if (slots[i].IsEmpty || slots[i].item != item) continue;
                amount -= AddTo(i, item, amount);
            }

            for (var i = 0; i < slots.Count && amount > 0; i++)
            {
                if (!slots[i].IsEmpty) continue;
                amount -= AddTo(i, item, amount);
            }

            return amount;
        }

        /// <summary>Adds only if all of them fit.</summary>
        public bool TryAdd(Item item, int amount = 1)
        {
            if (item == null || amount <= 0 || SpaceFor(item) < amount) return false;
            Add(item, amount);
            return true;
        }

        /// <summary>Removes up to this many of the item, from the last slots first. Returns how many were removed.</summary>
        public int Remove(Item item, int amount = 1)
        {
            if (item == null || amount <= 0) return 0;
            var removed = 0;
            for (var i = slots.Count - 1; i >= 0 && removed < amount; i--)
            {
                if (slots[i].item != item || slots[i].IsEmpty) continue;
                removed += RemoveAt(i, amount - removed);
            }
            return removed;
        }

        /// <summary>Removes up to this many from one slot. Returns how many were removed.</summary>
        public int RemoveAt(int index, int amount = int.MaxValue)
        {
            if (!IsValidIndex(index) || slots[index].IsEmpty || amount <= 0) return 0;

            var stack = slots[index];
            var removed = Mathf.Min(amount, stack.amount);
            stack.amount -= removed;
            Set(index, stack.amount > 0 ? stack : ItemStack.Empty);
            return removed;
        }

        /// <summary>Replaces a slot's contents, ignoring stack limits. For loading and editor tools.</summary>
        public void Set(int index, ItemStack stack)
        {
            if (!IsValidIndex(index)) return;
            slots[index] = stack.IsEmpty ? ItemStack.Empty : stack;
            SlotChanged?.Invoke(index);
        }

        public void Clear()
        {
            for (var i = 0; i < slots.Count; i++) slots[i] = ItemStack.Empty;
            Rebuilt?.Invoke();
        }

        private int AddTo(int index, Item item, int amount)
        {
            var stack = slots[index].IsEmpty ? new ItemStack(item, 0) : slots[index];
            var added = Mathf.Min(amount, item.MaxStack - stack.amount);
            if (added <= 0) return 0;

            stack.amount += added;
            Set(index, stack);
            return added;
        }

        #endregion

        #region Moving

        /// <summary>
        /// Moves a slot's stack to a slot of this or another inventory, as dragging in the UI does.
        /// Onto the same item: fills that stack and leaves the rest. Onto an empty slot: moves (amount below 0 moves all,
        /// otherwise only that many, which splits the stack). Onto a different item: the two swap.
        /// Returns false if nothing moved.
        /// </summary>
        public static bool Move(Inventory from, int fromIndex, Inventory to, int toIndex, int amount = -1)
        {
            if (from == null || to == null || !from.IsValidIndex(fromIndex) || !to.IsValidIndex(toIndex)) return false;
            if (from == to && fromIndex == toIndex) return false;

            var source = from[fromIndex];
            if (source.IsEmpty) return false;

            var moving = amount < 0 ? source.amount : Mathf.Min(amount, source.amount);
            if (moving <= 0) return false;

            var target = to[toIndex];
            if (!to.Accepts(source.item)) return false;

            if (target.IsEmpty)
            {
                to.Set(toIndex, new ItemStack(source.item, moving));
                from.RemoveAt(fromIndex, moving);
                return true;
            }

            if (target.item == source.item)
            {
                var added = Mathf.Min(moving, target.Space);
                if (added <= 0) return false;
                to.Set(toIndex, new ItemStack(target.item, target.amount + added));
                from.RemoveAt(fromIndex, added);
                return true;
            }

            // Different items: a split can't swap, since the rest of the stack would have nowhere to go
            if (moving < source.amount) return false;
            if (!from.Accepts(target.item)) return false;

            to.Set(toIndex, source);
            from.Set(fromIndex, target);
            return true;
        }

        /// <summary>Moves everything in a slot to another inventory wherever it fits. Returns false if none of it fit.</summary>
        public static bool Transfer(Inventory from, int fromIndex, Inventory to)
        {
            if (from == null || to == null || from == to || !from.IsValidIndex(fromIndex)) return false;

            var source = from[fromIndex];
            if (source.IsEmpty) return false;

            var leftOver = to.Add(source.item, source.amount);
            var moved = source.amount - leftOver;
            if (moved <= 0) return false;

            from.RemoveAt(fromIndex, moved);
            return true;
        }

        #endregion

        #region Saving

        public ItemStackData[] ToData()
        {
            var data = new List<ItemStackData>();
            for (var i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty) continue;
                data.Add(new ItemStackData { slot = i, itemId = slots[i].item.Id, amount = slots[i].amount });
            }
            return data.ToArray();
        }

        /// <summary>Replaces the contents with saved data, finding each item in the database. Unknown ids are skipped.</summary>
        public void FromData(ItemStackData[] data, ItemDatabase database)
        {
            for (var i = 0; i < slots.Count; i++) slots[i] = ItemStack.Empty;

            if (data != null && database != null)
            {
                foreach (var entry in data)
                {
                    var item = database.GetById(entry.itemId);
                    if (item == null)
                    {
                        Debug.LogWarning($"Saved item {entry.itemId} isn't in {database.name}; skipped.");
                        continue;
                    }
                    if (IsValidIndex(entry.slot)) slots[entry.slot] = new ItemStack(item, entry.amount);
                    else Add(item, entry.amount);
                }
            }

            Rebuilt?.Invoke();
        }

        #endregion
    }
}
