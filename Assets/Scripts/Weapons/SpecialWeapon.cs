using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// Special weapons. The default special is an area burst around the owner that damages everything in
    /// <see cref="WeaponObject.specialRadius"/>. Derive and override <see cref="PerformSpecial"/> for custom behavior.
    /// </summary>
    public class SpecialWeapon : Weapon
    {
        private readonly Collider[] buffer = new Collider[32];

        protected override void OnActivate()
        {
            PerformSpecial();
            DeactivateAttack();
        }

        protected virtual void PerformSpecial()
        {
            var center = owner != null ? owner.transform.position : transform.position;
            var count = Physics.OverlapSphereNonAlloc(center, weaponObject.specialRadius, buffer,
                weaponObject.specialLayers, QueryTriggerInteraction.Ignore);

            var hit = new HashSet<CharacterManager>();
            for (var i = 0; i < count; i++) TryDamage(buffer[i], hit);
        }

        private void OnDrawGizmosSelected()
        {
            if (weaponObject == null) return;
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(owner != null ? owner.transform.position : transform.position, weaponObject.specialRadius);
        }
    }
}
