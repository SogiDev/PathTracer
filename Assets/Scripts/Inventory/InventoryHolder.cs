using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// Gives a GameObject an inventory: the player, a chest, a shop. InventoryUI shows it; StorageContainer opens it.
    /// </summary>
    public class InventoryHolder : MonoBehaviour
    {
        [SerializeField] private string displayName = "Inventory";
        [SerializeField, Min(1)] private int capacity = 20;

        [Tooltip("What the inventory holds when the scene starts.")]
        [SerializeField] private List<ItemStack> startingItems = new();

        [Tooltip("Only these item types can be put in. Empty: any item.")]
        [SerializeField] private List<ItemType> allowedTypes = new();

        private Inventory inventory;

        public string DisplayName => displayName;

        /// <summary>The inventory, made on first use so other scripts can reach it in their Awake.</summary>
        public Inventory Inventory
        {
            get
            {
                if (inventory == null) Build();
                return inventory;
            }
        }

        private void Awake()
        {
            if (inventory == null) Build();
        }

        private void Build()
        {
            inventory = new Inventory(capacity);
            if (allowedTypes.Count > 0) inventory.Filter = item => allowedTypes.Contains(item.ItemType);

            foreach (var stack in startingItems)
            {
                if (stack.IsEmpty) continue;
                var leftOver = inventory.Add(stack.item, stack.amount);
                if (leftOver > 0) Debug.LogWarning($"{name}: {leftOver} {stack.item} didn't fit in the inventory.", this);
            }
        }

        public ItemStackData[] Save() => Inventory.ToData();

        public void Load(ItemStackData[] data) => Inventory.FromData(data, ItemDatabase.Instance);
    }
}
