using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// Base weapon. Reads its stats from a <see cref="WeaponObject"/> and defines the attack lifecycle:
    /// <c>BeginAttack</c> (attack starts) -> <c>ActivateAttack</c> (hit / shot / special goes off) -> <c>DeactivateAttack</c>.
    /// The lifecycle is driven by <see cref="CharacterCombatManager"/> or by animation events through <see cref="HandWeaponHolder"/>.
    /// Subclasses override <see cref="OnActivate"/> to define what "going off" means.
    /// </summary>
    public class Weapon : MonoBehaviour
    {
        [SerializeField] protected WeaponObject weaponObject;

        protected CharacterManager owner;
        protected float damageMultiplier = 1f;
        private float nextAttackTime;

        public WeaponObject Data => weaponObject;
        public WeaponType Type => weaponObject.weaponType;
        public bool IsActive { get; private set; }
        public virtual bool CanAttack => weaponObject != null && Time.time >= nextAttackTime;

        public virtual void Initialize(WeaponObject data, CharacterManager weaponOwner)
        {
            weaponObject = data;
            owner = weaponOwner;
        }

        /// <summary>Called when an attack starts. Applies the cooldown and remembers the damage multiplier.</summary>
        public virtual void BeginAttack(float multiplier = 1f)
        {
            damageMultiplier = multiplier;
            nextAttackTime = Time.time + weaponObject.attackCooldown;
        }

        /// <summary>The attack's damage moment (swing hitbox on, projectile out, special triggered).</summary>
        public void ActivateAttack()
        {
            if (IsActive || weaponObject == null) return;
            IsActive = true;
            OnActivate();
        }

        public void DeactivateAttack()
        {
            if (!IsActive) return;
            IsActive = false;
            OnDeactivate();
        }

        protected virtual void OnActivate() { }
        protected virtual void OnDeactivate() { }

        public float GetDamage() => weaponObject.damage * damageMultiplier;

        /// <summary>Applies damage to whatever character owns <paramref name="other"/>, ignoring the weapon's own owner.</summary>
        protected bool TryDamage(Collider other, ISet<CharacterManager> alreadyHit = null)
        {
            var target = other.GetComponentInParent<CharacterManager>();
            if (target == null || target == owner) return false;
            if (alreadyHit != null && !alreadyHit.Add(target)) return false;

            target.TakeDamage(GetDamage());
            return true;
        }

        protected virtual void OnDisable()
        {
            // Holstered / switched away mid-swing: make sure hitboxes don't stay armed for next time.
            DeactivateAttack();
        }
    }
}
