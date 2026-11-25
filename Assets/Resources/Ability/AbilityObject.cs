using UnityEngine;

namespace DS
{
    public enum AbilityType
    {
        None,
        Dash,
        Flight,
        Fireball,
        IceBlast,
        LightningStrike,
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
        Area
    }

    public enum AbilityCostType
    {
        Mana,
        Stamina,
        Health,
        Energy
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

    public enum AbilityElement
    {
        Fire,
        Water,
        Earth,
        Air,
        Lightning,
        Ice,
        Light,
        Dark
    }

    public enum AbilityDurationType
    {
        Instant,
        Timed,
        Toggle
    }

    [CreateAssetMenu(fileName = "AbilityObject", menuName = "Scriptable Objects/AbilityObject")]

    public class AbilityObject : ScriptableObject
    {
        public string abilityName = "New Ability";

        [TextArea(3, 5)]
        public string description = "Ability Description";

        [Header("Ability Details")]
        public AbilityType abilityType = AbilityType.None;
        public AbilityRarity abilityRarity = AbilityRarity.Common;
        public AbilityTarget abilityTarget = AbilityTarget.Self;
        public AbilityCostType abilityCostType = AbilityCostType.Stamina;
        public AbilityEffect abilityEffect = AbilityEffect.Damage;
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
        public int abilityCooldown = 10;
        public int abilityDuration = 30;

    }
}