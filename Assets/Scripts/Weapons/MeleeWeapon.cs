using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// Light and Heavy weapons. Both are the same mechanic (a trigger hitbox that is on during the swing);
    /// the difference lives in the WeaponObject (damage, cooldown, animation, timings).
    /// Needs a trigger Collider on the weapon prefab (or a child).
    /// </summary>
    public class MeleeWeapon : Weapon
    {
        private Collider hitbox;
        private readonly HashSet<CharacterManager> hitThisSwing = new();

        private void Awake()
        {
            hitbox = GetComponentInChildren<Collider>();
            if (hitbox == null)
            {
                Debug.LogError($"{name}: MeleeWeapon needs a Collider on the weapon prefab.", this);
                return;
            }

            hitbox.isTrigger = true;
            hitbox.enabled = false;

            // Trigger events only fire if one side has a Rigidbody, and they are delivered to the Rigidbody's
            // GameObject. Put it on this object so child hitboxes still reach OnTriggerEnter below.
            if (hitbox.attachedRigidbody == null)
            {
                var body = gameObject.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
            }
        }

        public override void BeginAttack(float multiplier = 1f)
        {
            base.BeginAttack(multiplier);
            hitThisSwing.Clear();
        }

        protected override void OnActivate()
        {
            if (hitbox != null) hitbox.enabled = true;
        }

        protected override void OnDeactivate()
        {
            if (hitbox != null) hitbox.enabled = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsActive) return;
            TryDamage(other, hitThisSwing);
        }
    }
}
