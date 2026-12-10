using UnityEngine;
using UnityEngine.Serialization;

namespace DS
{
    public enum ItemType
    {
        Misc,
        Weapon,
        Ability,
        Consumable,
        Material,
        Key
    }

    // Assets store the number: AbilityRarity used the same values before it was folded into ItemRarity
    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    /// <summary>
    /// The data every item shares: what the inventory, the item database and the UI read.
    /// WeaponObject and AbilityObject derive from it; plain items (materials, keys, consumables) use it as is.
    /// </summary>
    [CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
    public class Item : ScriptableObject
    {
        [Header("Item")]
        [Tooltip("Unique and stable: saves and the item database find the item by it. Filled in from the asset's GUID in the editor.")]
        [SerializeField] private string id;

        // Weapons and abilities named these differently before they derived from Item: keep their saved values
        [FormerlySerializedAs("weaponName")]
        [FormerlySerializedAs("abilityName")]
        public string itemName = "New Item";

        [TextArea(2, 4)] public string description;

        [Tooltip("Shown in inventory slots.")]
        public Sprite icon;

        [Tooltip("Plain items choose their type. Weapons and abilities are always Weapon and Ability.")]
        [SerializeField] private ItemType itemType = ItemType.Misc;

        [FormerlySerializedAs("abilityRarity")]
        public ItemRarity rarity = ItemRarity.Common;

        [Tooltip("The element(s) of the item. None: physical. With several, damage is split evenly between them.")]
        [FormerlySerializedAs("abilityElement")]
        public AbilityElement element = AbilityElement.None;

        [Tooltip("What the item is worth when bought or sold.")]
        [Min(0)] public int cost;

        [Tooltip("How much a character can carry.")]
        [Min(0)] public float weight;

        [Tooltip("How many fit in one inventory slot.")]
        [Min(1)] public int maxStack = 1;

        public string Id => id;
        public virtual ItemType ItemType => itemType;
        public virtual int MaxStack => Mathf.Max(1, maxStack);
        public bool IsStackable => MaxStack > 1;

#if UNITY_EDITOR
        protected virtual void OnValidate() => EnsureId();

        /// <summary>Editor only: sets the id from the asset's GUID. OnValidate only runs once an asset is loaded, so the database calls this too.</summary>
        public void EnsureId()
        {
            // The asset GUID is unique, survives renames and changes when the asset is duplicated, so copies never share an id
            var path = UnityEditor.AssetDatabase.GetAssetPath(this);
            if (string.IsNullOrEmpty(path)) return;

            var guid = UnityEditor.AssetDatabase.AssetPathToGUID(path);
            if (id != guid)
            {
                id = guid;
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif

        public override string ToString() => string.IsNullOrEmpty(itemName) ? name : itemName;
    }
}
