using System.Collections;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// Enemy attacks. <see cref="EnemyManager"/> asks with <see cref="TryAttack"/>; an equipped weapon uses the shared
    /// weapon attack, otherwise the enemy punches. The enemy stands still and holds its facing until the swing ends.
    /// A punch does the character's Base Damage (CharacterManager) as physical damage; the pause between attacks is
    /// Attack Cooldown from the base class.
    /// </summary>
    public class EnemyCombatManager : CharacterCombatManager
    {
        [Header("Enemy Attack")]
        [Tooltip("Only attack, and only land a punch, when the target is within this cone in front.")]
        [SerializeField, Range(0f, 360f)] private float hitAngle = 90f;

        [Header("Unarmed")]
        [SerializeField] private string unarmedAnimation = "Attack";
        [SerializeField] private float unarmedDuration = 1f;
        [Tooltip("Time from the start of the punch until it lands.")]
        [SerializeField] private float unarmedHitDelay = 0.4f;

        private float nextAttackTime;
        private bool inAttack;
        private bool couldMove, couldRotate;
        private Weapon attackWeapon;

        /// <summary>Starts an attack on <paramref name="victim"/> if one is ready and it is in front and within reach.</summary>
        public bool TryAttack(CharacterManager victim, float reach)
        {
            if (inAttack || victim == null || !character.canAttack || Time.time < nextAttackTime) return false;
            if (!IsInFront(victim.transform.position, reach)) return false;

            var weapon = weaponHolder != null ? weaponHolder.CurrentWeapon : null;
            if (weapon != null && !weapon.CanAttack) return false;

            StartCoroutine(Attack(weapon, victim, reach));
            return true;
        }

        private IEnumerator Attack(Weapon weapon, CharacterManager victim, float reach)
        {
            inAttack = true;
            attackWeapon = weapon;
            couldMove = character.canMove;
            couldRotate = character.canRotate;
            character.canMove = false;
            character.canRotate = false;

            if (weapon != null)
            {
                yield return WeaponAttack(weapon); // The weapon's hitbox / projectile does the damage
            }
            else
            {
                character.canAttack = false;
                character.IsAttacking = true;
                animationManager.PlayTargetAnimation(unarmedAnimation, false);
                if (soundManager != null) soundManager.PlaySound(soundManager.AttackSound);

                yield return new WaitForSeconds(unarmedHitDelay);
                Punch(victim, reach);

                yield return new WaitForSeconds(Mathf.Max(0f, unarmedDuration - unarmedHitDelay));
            }

            EndAttack();
        }

        // The target may have stepped away since the punch started, so check again
        private void Punch(CharacterManager victim, float reach)
        {
            if (victim == null || !IsInFront(victim.transform.position, reach)) return;

            // No weapon: only the character's own base damage counts
            var damage = DamageOutput.Calculate(character, 0f, AbilityElement.None) * damageMultiplier;
            victim.TakeDamage(damage);
            //Debug.Log($"{name} hit {victim.name} for {damage.Total} ({victim.Health.Current} health left)", gameObject);
        }

        private bool IsInFront(Vector3 position, float reach)
        {
            var offset = position - transform.position;
            if (offset.magnitude > reach) return false;

            offset.y = 0f;
            return Vector3.Angle(transform.forward, offset) <= hitAngle * 0.5f;
        }

        private void EndAttack()
        {
            inAttack = false;
            attackWeapon = null;
            character.canMove = couldMove;
            character.canRotate = couldRotate;
            character.canAttack = true;
            character.IsAttacking = false;
            nextAttackTime = Time.time + attackCooldown;
        }

        // Unity drops coroutines without finishing them when the object is disabled, so tidy up by hand
        private void OnDisable() => CancelAttack();

        /// <summary>Abandons the attack in progress, if any.</summary>
        public void CancelAttack()
        {
            if (!inAttack) return;

            StopAllCoroutines();
            if (attackWeapon != null) attackWeapon.DeactivateAttack();
            EndAttack();
        }
    }
}
