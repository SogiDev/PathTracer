using UnityEngine;
using System.Collections;

namespace DS
{
    public class CharacterCombatManager : MonoBehaviour
    {
        public enum AttackType
        {
            Light,
            Special,
            Heavy,
            Ability,
        }

        protected CharacterManager character;
        private CharacterSoundManager soundManager;

        [Header("Status")]
        [SerializeField] protected float searchRadius = 5.0f;

        /// Damage Types
        protected float damageMultiplier = 1f;
        [SerializeField] protected float baseDamage = 5.0f;
        public float Damage { get; protected set; }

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

        protected virtual void Start()
        {
            character = GetComponent<CharacterManager>();
            soundManager = GetComponent<CharacterSoundManager>();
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

        protected void AttackTarget()
        {
            switch (attackType)
            {
                case AttackType.Light:
                    //StartCoroutine(CloseAttack());
                    break;
                case AttackType.Special:
                    //StartCoroutine(ProjectileAttack());
                    break;
                case AttackType.Heavy:
                    //StartCoroutine(ProjectileAttack());
                    break;
                case AttackType.Ability:
                    //StartCoroutine(ProjectileAttack());
                    break;
            }
        }

        /*
        // Close Combat Attack
        internal virtual IEnumerator CloseAttack()
        {
            if (character.statusManager.isAttacking) yield break;
            if (!character.statusManager.canAttack) yield break;

            if (target.TryGetComponent<CharacterManager>(out var entity))
            {
                Damage = baseDamage * damageMultiplier;
                entity.TakeDamage(Damage);
                soundManager.PlaySound(soundManager.AttackSound);
                yield return new WaitForSeconds(attackTimer);
                character.statusManager.isAttacking = false;
                yield break;
            }


            character.statusManager.isAttacking = false;
            yield break;

        }

        // Projectile Attack
        internal virtual IEnumerator ProjectileAttack()
        {
            if (character.statusManager.isAttacking) yield break;
            if (!character.statusManager.canAttack) yield break;

            // Players draw from a magazine; anything without a luck manager fires unlimited Neutral shots
            var type = ProjectileType.Neutral;
            if (TryGetComponent<PlayerLuckManager>(out var luck) && !luck.TryConsumeShot(out type)) { yield break; }

            character.statusManager.isAttacking = true;

            soundManager.PlaySound(soundManager.AttackSound);

            // Fire Projetile
            Vector3 direction = transform.forward;
            var projectile = CreateProjectile();
            projectile.GetComponent<Rigidbody>().AddForce(direction * (attackSpeed * projectileForce), ForceMode.Impulse);

            Damage = baseDamage * damageMultiplier;
            var bullet = projectile.AddComponent<Projectile>();
            bullet.sender = gameObject;
            bullet.type = type;
            bullet.damage = Damage;

            yield return new WaitForSeconds(attackTimer);
            character.statusManager.isAttacking = false;
        }

        protected virtual GameObject CreateProjectile()
        {
            var clone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            clone.name = "Projectile";
            clone.tag = "Projectile";
            clone.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            var collider = clone.AddComponent<SphereCollider>();
            collider.isTrigger = true;

            var rigidBody = clone.AddComponent<Rigidbody>();

            Destroy(clone, 3.0f);

            return clone;
        }
        */
        #endregion

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, searchRadius);
        }
    }
}