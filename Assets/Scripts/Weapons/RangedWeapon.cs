using UnityEngine;

namespace DS
{
    /// <summary>
    /// Fires a <see cref="Projectile"/> from <see cref="muzzle"/> (or the weapon's transform) along the owner's forward.
    /// </summary>
    public class RangedWeapon : Weapon
    {
        [SerializeField] private Transform muzzle;

        public int Ammo { get; private set; }
        public bool HasAmmo => weaponObject.maxAmmo <= 0 || Ammo > 0;
        public override bool CanAttack => base.CanAttack && HasAmmo && weaponObject.projectilePrefab != null;

        public override void Initialize(WeaponObject data, CharacterManager weaponOwner)
        {
            base.Initialize(data, weaponOwner);
            Ammo = data.maxAmmo;
        }

        public void Reload() => Ammo = weaponObject.maxAmmo;

        /// <summary>Adds ammo up to the cap. Returns false if the weapon is unlimited or already full.</summary>
        public bool AddAmmo(int amount)
        {
            var max = weaponObject.maxAmmo;
            if (max <= 0 || amount <= 0 || Ammo >= max) return false;

            Ammo = amount >= max - Ammo ? max : Ammo + amount;
            return true;
        }

        public void SetAmmo(int amount)
        {
            if (weaponObject.maxAmmo > 0) Ammo = Mathf.Clamp(amount, 0, weaponObject.maxAmmo);
        }

        protected override void OnActivate()
        {
            // Instant: the shot is the whole "active" window.
            Fire();
            DeactivateAttack();
        }

        private void Fire()
        {
            if (!HasAmmo) return;
            if (weaponObject.maxAmmo > 0) Ammo--;

            var origin = muzzle != null ? muzzle : transform;
            var direction = owner != null ? owner.transform.forward : origin.forward;

            var projectile = Instantiate(weaponObject.projectilePrefab, origin.position, Quaternion.LookRotation(direction));
            projectile.Launch(owner, GetDamage(), direction * weaponObject.projectileSpeed, weaponObject.projectileLifetime);
        }
    }
}
