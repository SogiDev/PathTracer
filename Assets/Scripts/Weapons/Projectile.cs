using UnityEngine;

namespace DS
{
    /// <summary>
    /// Projectile spawned by <see cref="RangedWeapon"/>. Needs a trigger Collider; a kinematic Rigidbody is added if missing.
    /// Moves itself, so no physics forces are involved.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        private CharacterManager owner;
        private DamageOutput damage;
        private Vector3 velocity;

        public void Launch(CharacterManager shooter, DamageOutput damageOutput, Vector3 launchVelocity, float lifetime)
        {
            owner = shooter;
            damage = damageOutput;
            velocity = launchVelocity;
            Destroy(gameObject, lifetime);
        }

        private void Awake()
        {
            var col = GetComponentInChildren<Collider>();
            if (col != null) col.isTrigger = true;

            if (col != null && col.attachedRigidbody == null)
            {
                var body = gameObject.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
            }
        }

        private void Update()
        {
            transform.position += velocity * Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            var target = other.GetComponentInParent<CharacterManager>();
            if (target != null)
            {
                if (target == owner) return;
                target.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            // Ignore triggers (pickups, zones); stop on solid geometry.
            if (!other.isTrigger) Destroy(gameObject);
        }
    }
}
