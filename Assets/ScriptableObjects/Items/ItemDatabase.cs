using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DS
{
    public enum ItemSortField
    {
        Name,
        Type,
        Element,
        Cost,
        Rarity,
        Weight
    }

    /// <summary>
    /// Every item in the game, so items can be found by id or name (saves store ids) and listed by type, element,
    /// cost, rarity and weight. Keep one at Resources/ItemDatabase so <see cref="Instance"/> can load it.
    /// </summary>
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Scriptable Objects/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        public const string ResourcePath = "ItemDatabase";

        [SerializeField] private List<Item> items = new();

        private Dictionary<string, Item> byId;
        private Dictionary<string, Item> byName;

        private static ItemDatabase instance;

        /// <summary>The database at Resources/ItemDatabase, loaded the first time it's asked for.</summary>
        public static ItemDatabase Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<ItemDatabase>(ResourcePath);
                    if (instance == null) Debug.LogError($"No ItemDatabase at Resources/{ResourcePath}.");
                }
                return instance;
            }
        }

        public IReadOnlyList<Item> Items => items;

        private void OnEnable() => byId = byName = null;

        private void BuildLookups()
        {
            byId = new Dictionary<string, Item>();
            byName = new Dictionary<string, Item>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in items)
            {
                if (item == null) continue;

                if (!string.IsNullOrEmpty(item.Id) && !byId.TryAdd(item.Id, item))
                    Debug.LogWarning($"{item} has the same id as {byId[item.Id]}.", item);

                if (!string.IsNullOrEmpty(item.itemName)) byName.TryAdd(item.itemName, item);
            }
        }

        #region Lookup

        public Item GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (byId == null) BuildLookups();
            return byId.TryGetValue(id, out var item) ? item : null;
        }

        public T GetById<T>(string id) where T : Item => GetById(id) as T;

        /// <summary>The first item with this name, case ignored. Names aren't unique: prefer ids for anything saved.</summary>
        public Item GetByName(string itemName)
        {
            if (string.IsNullOrEmpty(itemName)) return null;
            if (byName == null) BuildLookups();
            return byName.TryGetValue(itemName, out var item) ? item : null;
        }

        public bool Contains(Item item) => item != null && GetById(item.Id) == item;

        #endregion

        #region Queries

        /// <summary>Items of one class, such as every WeaponObject or AbilityObject.</summary>
        public IEnumerable<T> GetAll<T>() where T : Item => items.OfType<T>();

        public IEnumerable<Item> GetByType(ItemType type) => Where(i => i.ItemType == type);

        public IEnumerable<Item> GetByRarity(ItemRarity rarity) => Where(i => i.rarity == rarity);

        /// <summary>
        /// Items with any of the given elements (Fire | Ice gives fire items and ice items).
        /// None gives the items with no element.
        /// </summary>
        public IEnumerable<Item> GetByElement(AbilityElement element) =>
            element == AbilityElement.None
                ? Where(i => i.element == AbilityElement.None)
                : Where(i => (i.element & element) != 0);

        public IEnumerable<Item> GetByCost(int minCost, int maxCost = int.MaxValue) =>
            Where(i => i.cost >= minCost && i.cost <= maxCost);

        /// <summary>Items whose name contains the text, case ignored.</summary>
        public IEnumerable<Item> Search(string text) =>
            string.IsNullOrEmpty(text)
                ? Where(_ => true)
                : Where(i => i.itemName != null && i.itemName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);

        /// <summary>Items that pass any test, for data points the other queries don't cover.</summary>
        public IEnumerable<Item> Where(Func<Item, bool> predicate) => items.Where(i => i != null && predicate(i));

        #endregion

        #region Sorting

        /// <summary>Any set of items sorted by one field, then by name. Chain it after a query.</summary>
        public static IEnumerable<Item> Sort(IEnumerable<Item> source, ItemSortField field, bool ascending = true)
        {
            Func<Item, IComparable> key = field switch
            {
                ItemSortField.Type => i => i.ItemType,
                ItemSortField.Element => i => (int)i.element,
                ItemSortField.Cost => i => i.cost,
                ItemSortField.Rarity => i => i.rarity,
                ItemSortField.Weight => i => i.weight,
                _ => i => i.itemName ?? string.Empty
            };

            var sorted = ascending ? source.OrderBy(key) : source.OrderByDescending(key);
            return sorted.ThenBy(i => i.itemName, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Every item sorted by one field.</summary>
        public IEnumerable<Item> Sorted(ItemSortField field, bool ascending = true) => Sort(Where(_ => true), field, ascending);

        #endregion

#if UNITY_EDITOR
        /// <summary>Fills the list with every Item asset in the project (weapons and abilities included), sorted by type then name.</summary>
        [ContextMenu("Find All Items In Project")]
        public void FindAllItems()
        {
            var found = new List<Item>();
            foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:DS.Item"))
            {
                var item = UnityEditor.AssetDatabase.LoadAssetAtPath<Item>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
                if (item == null) continue;
                item.EnsureId();
                found.Add(item);
            }

            items = Sort(found, ItemSortField.Type).ToList();
            byId = byName = null;
            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"{name}: found {items.Count} items.", this);
        }

        /// <summary>Sorts the list in the inspector.</summary>
        [ContextMenu("Sort By Type")] private void SortByType() => SortList(ItemSortField.Type);
        [ContextMenu("Sort By Name")] private void SortByName() => SortList(ItemSortField.Name);
        [ContextMenu("Sort By Element")] private void SortByElement() => SortList(ItemSortField.Element);
        [ContextMenu("Sort By Cost")] private void SortByCost() => SortList(ItemSortField.Cost);

        private void SortList(ItemSortField field)
        {
            items = Sort(items.Where(i => i != null), field).ToList();
            UnityEditor.EditorUtility.SetDirty(this);
        }

        private void OnValidate() => byId = byName = null;
#endif
    }
}
