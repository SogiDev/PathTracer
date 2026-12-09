using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    public enum WeaponType
    {
        Light,      // Fast melee swings
        Heavy,      // Slow, high-damage melee swings
        Ranged,     // Fires projectiles
        Special,    // Area / utility attack, overridable per weapon
    }

    [CreateAssetMenu(fileName = "WeaponObject", menuName = "Scriptable Objects/WeaponObject")]
    public class WeaponObject : ScriptableObject
    {
        [Header("Details")]
        public string weaponName = "New Weapon";
        [TextArea(2, 4)] public string description;
        public WeaponType weaponType = WeaponType.Light;

        [Tooltip("Spawned under the HandWeaponHolder when equipped. If it has no Weapon component, one matching the type is added.")]
        public GameObject prefab;

        [Tooltip("Spawned in the world when this weapon is dropped. Required for dropping; a prefab with a WeaponPickup.")]
        public WeaponPickup pickupPrefab;

        [Header("Holding")]
        public Vector3 holdPosition;
        public Vector3 holdRotation;

        [Header("Stats")]
        [Tooltip("The weapon's own damage, added to the owner's Base Damage and multiplied by the owner's points in the element below.")]
        public float damage = 10f;
        [Tooltip("The element(s) the damage is done in. None: physical damage. With several, the damage is split evenly between them.")]
        public AbilityElement element = AbilityElement.None;
        [Tooltip("Impulse applied to the target on hit (reserved for when characters support knockback).")]
        public float knockback = 2f;
        [Tooltip("Minimum time between the start of one attack and the start of the next.")]
        public float attackCooldown = 0.5f;

        [Header("Requirements")]
        [Tooltip("Element points a character needs to pick up and equip this weapon.")]
        public ElementStats elementRequirements = new();

        [Header("Animation")]
        [Tooltip("Animator state the attack plays. The combo overrides below replace this state's clip.")]
        /*
        public string attackAnimation = "Attack";
        [Tooltip("Attack overrides played in order as a combo while this weapon is equipped (like the player's unarmed combo). " +
                 "Empty: every attack plays attackAnimation with the base controller's clip.")]
        */
        public List<AttackSO> combo = new();
        [Tooltip("True: the animation calls HandWeaponHolder.EnableWeaponCollider / DisableWeaponCollider as animation events. " +
                 "False: the combat manager activates the attack on a timer using the values below.")]
        public bool driveByAnimationEvents = false;
        [Tooltip("Total time the character is locked in the attack.")]
        public float attackDuration = 0.6f;
        [Tooltip("Timer mode: delay before the hit / shot / special goes off.")]
        public float activeDelay = 0.15f;
        [Tooltip("Timer mode (melee): how long the hitbox stays on.")]
        public float activeDuration = 0.25f;

        [Header("Ranged")]
        public Projectile projectilePrefab;
        public float projectileSpeed = 20f;
        public float projectileLifetime = 3f;
        [Tooltip("0 = unlimited.")]
        public int maxAmmo = 0;

        [Header("Special")]
        public float specialRadius = 3f;
        public LayerMask specialLayers = ~0;

        public bool IsMelee => weaponType == WeaponType.Light || weaponType == WeaponType.Heavy;
    }
}
