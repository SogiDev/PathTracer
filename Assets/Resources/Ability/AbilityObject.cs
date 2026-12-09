using System;
using UnityEngine;

namespace DS
{
    public enum AbilityType
    {
        None,
        Dash,
        Flight,
        Projectile,
        Stationary,
        Healing,
        HealingWave,
        Shield,
        Teleportation,
        Invisibility,
        SummonCreature
    }

    public enum AbilityRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    public enum AbilityTarget
    {
        Self,
        Enemy,
        Ally,
        Area,
        Any
    }

    // Assets store the number, not the name: these keep the values they had before Mana (0) was removed
    public enum AbilityCostType
    {
        Stamina = 1,
        Health = 2,
        Energy = 3
    }

    public enum AbilityEffect
    {
        Damage,
        Heal,
        Buff,
        Debuff,
        CrowdControl,
        Summon
    }

    [Flags] // Powers of 2
    public enum AbilityElement
    {
        None = 0,
        Fire = 1 << 0,
        Water = 1 << 1,
        Earth = 1 << 2,
        Air = 1 << 3,
        Lightning = 1 << 4,
        Ice = 1 << 5,
        Light = 1 << 6,
        Dark = 1 << 7
    }

    public enum AbilityDurationType
    {
        Instant,
        Timed,
        Toggle
    }

    /// <summary>
    /// Shows a string field as a script slot that takes Ability scripts and saves the script's class name.
    /// A script reference (MonoScript) is editor-only and won't build; a class name works in builds too.
    /// </summary>
    public class AbilityScriptAttribute : PropertyAttribute { }

    [CreateAssetMenu(fileName = "AbilityObject", menuName = "Scriptable Objects/AbilityObject")]

    public class AbilityObject : ScriptableObject
    {
        public string abilityName = "New Ability";

        [TextArea(3, 5)]
        public string description = "Ability Description";
        [Tooltip("The Ability script that runs this ability: drag it here. Leave it empty to use the script named like this asset.")]
        [AbilityScript] public string abilityFunction = "";
        public GameObject prefab = null;
        public GameObject[] effects = null;

        [Header("Ability Details")]
        [Tooltip("The ability's own damage, added to the character's Base Damage and multiplied by its points in the Ability Element.")]
        public int baseDamage = 1;
        public AbilityType abilityType = AbilityType.None;
        public AbilityRarity abilityRarity = AbilityRarity.Common;
        public AbilityTarget abilityTarget = AbilityTarget.Self;
        public AbilityCostType abilityCostType = AbilityCostType.Stamina;
        public AbilityEffect abilityEffect = AbilityEffect.Damage;
        [Tooltip("The element(s) the damage is done in. None: physical damage. With several, the damage is split evenly between them.")]
        public AbilityElement abilityElement = AbilityElement.Fire;
        public AbilityDurationType abilityDurationType = AbilityDurationType.Instant;

        [Header("Ability Stats")]
        public int abilityLevel = 1;
        public int abilityMaxLevel = 5;
        public int abilityUpgradeCost = 0;
        public int abilityUpgradeCooldownReduction = 0;
        public int abilityUpgradeDurationIncrease = 0;

        [Header("Ability Conditions")]
        public int abilityCost = 5;
        public int abilityCooldown = 3;
        public int abilityDuration = 10;
        [Tooltip("Element points a character needs to activate this ability.")]
        public ElementStats elementRequirements = new();

    }
}