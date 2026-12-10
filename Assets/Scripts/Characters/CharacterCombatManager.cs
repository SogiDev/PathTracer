using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace DS
{
    public enum AttackType
    {
        Light,
        Special,
        Heavy,
        Ability,
    }

    public class CharacterCombatManager : MonoBehaviour
    {
        protected CharacterManager character;
        protected CharacterSoundManager soundManager;
        protected CharacterAnimationManager animationManager;

        [Header("Weapon")]
        [SerializeField] protected HandWeaponHolder weaponHolder;
        public HandWeaponHolder WeaponHolder => weaponHolder;

        [Tooltip("Runtime only: mirrors the weapon currently held by the holder. Don't assign it.")]
        [SerializeField] protected Weapon currentWeapon;
        public Weapon CurrentWeapon => currentWeapon;

        [Header("Status")]
        [SerializeField] protected float searchRadius = 5.0f;

        /// Damage Types
        protected float damageMultiplier = 1f;

        [Header("Attack Information")]
        [SerializeField] protected AttackType attackType;
        [SerializeField] protected float attackSpeed = 5.0f, 
            attackTimer = 1.0f,
            attackForce = 5.0f,
            attackCooldown = 1.0f,
            attackRange = 1.0f;

        [Header("Target Info")]
        [SerializeField] protected GameObject target;
        [SerializeField] protected LayerMask targetLayer;
        [SerializeField] protected string targetTag = "Entity";

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
            soundManager = GetComponent<CharacterSoundManager>();
            animationManager = GetComponent<CharacterAnimationManager>();

            // Required (checked here instead of RequireComponent, since the holder may live on a child hand bone).
            if (weaponHolder == null) weaponHolder = GetComponentInChildren<HandWeaponHolder>();
            if (weaponHolder == null)
            {
                Debug.LogError($"{name}: CharacterCombatManager requires a HandWeaponHolder on itself or a child.", this);
                return;
            }

            currentWeapon = weaponHolder.CurrentWeapon;
            weaponHolder.WeaponChanged += OnWeaponChanged;
        }

        protected virtual void OnDestroy()
        {
            if (weaponHolder != null) weaponHolder.WeaponChanged -= OnWeaponChanged;
        }

        private void OnWeaponChanged(Weapon weapon) => currentWeapon = weapon;

        #region Weapons
        /// <summary>Adds a weapon to the holder (equipping it by default). False if the holder refused it.</summary>
        public bool AddWeapon(WeaponObject data, bool equip = true)
        {
            return weaponHolder != null && weaponHolder.AddWeapon(data, equip);
        }

        /// <summary>Removes a weapon from the holder and destroys it. False if it isn't owned or the owner is mid-attack.</summary>
        public bool RemoveWeapon(WeaponObject data)
        {
            return weaponHolder != null && weaponHolder.RemoveWeapon(data);
        }
        #endregion

        protected virtual void Start()
        {
            // Get Global Objects
        }

        protected virtual void Update()
        {
            
        }

        /// <summary>Never drops below 0.1x.</summary>
        internal void AddDamageMultiplier(float amount)
        {
            damageMultiplier = Mathf.Max(0.1f, damageMultiplier + amount);
        }

        #region Detection
        // Search For Target In Range
        internal virtual GameObject FindTargetInRange()
        {
            if (FindTargetInRange(target)) { return target; }

            if (Physics2D.OverlapCircle(transform.position, searchRadius, targetLayer) is var hit)
            {
                // Check For Self or Null
                if (hit == null || hit.gameObject == null || hit.gameObject == gameObject) { return null; }

                // Check for Target Tag
                if (targetTag != null && !hit.gameObject.CompareTag(targetTag)) { return null; }

                target = hit.gameObject;
                return hit.gameObject;

            }

            target = null;
            return null;
        }

        internal virtual bool FindTargetInRange(GameObject currentTarget, float additive = 0)
        {
            if (currentTarget == null) { return false; }

            // Check if Target is In distance
            var distance = transform.position - currentTarget.transform.position;
            var length = distance.magnitude;

            return length <= searchRadius + additive;
        }
        #endregion

        #region Attack

        protected virtual void AttackTarget()
        {
            // An equipped weapon decides the attack (Light / Heavy / Ranged / Special); otherwise fall back to fists.
            if (weaponHolder != null && weaponHolder.HasWeapon)
            {
                StartCoroutine(WeaponAttack(weaponHolder.CurrentWeapon));
                return;
            }
        }

        // Weapon Attack (Light / Heavy / Ranged / Special share one flow; the WeaponObject supplies the numbers)
        internal virtual IEnumerator WeaponAttack(Weapon weapon)
        {
            if (character.IsDead || !character.canAttack || !weapon.CanAttack) yield break;

            var data = weapon.Data;
            character.canAttack = false;
            character.IsAttacking = true;

            weapon.BeginAttack(damageMultiplier);

            // Combat Animation
            character.animator.SetTrigger("Attack");            

            if (soundManager != null) soundManager.PlaySound(soundManager.AttackSound);

            try
            {
                if (data.driveByAnimationEvents)
                {
                    // Animation calls HandWeaponHolder.EnableWeaponCollider / DisableWeaponCollider.
                    yield return new WaitForSeconds(data.attackDuration);
                }
                else
                {
                    yield return new WaitForSeconds(data.activeDelay);
                    weapon.ActivateAttack();

                    // Instant weapons (ranged, special) deactivate themselves, so this simply passes.
                    yield return new WaitForSeconds(data.activeDuration);
                    weapon.DeactivateAttack();
                    //character.animationManager.SetActiveLayer("BaseLayer");

                    var remaining = data.attackDuration - data.activeDelay - data.activeDuration;
                    if (remaining > 0f) yield return new WaitForSeconds(remaining);
                }
            }
            finally
            {
                // Also runs if the coroutine is stopped (e.g. the character is disabled mid-swing).
                if (weapon != null) weapon.DeactivateAttack();
                character.IsAttacking = false;
                character.canAttack = true;
            }
        }

        /// <summary>Uses the ability in this slot of the character's ability list. An empty or missing slot does nothing.</summary>
        internal virtual void UseAbility(int abilityIndex)
        {
            var abilities = character.abilityManager.AbilityList;
            if (abilityIndex < 0 || abilityIndex >= abilities.Count) return;

            var ability = abilities[abilityIndex];
            if (ability != null) ability.Activate();
        }

        #endregion

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, searchRadius);
        }
    }
}