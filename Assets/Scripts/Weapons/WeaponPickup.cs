using UnityEngine;

namespace DS
{
    public class WeaponPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private WeaponObject weapon;
        [SerializeField] private bool equipOnPickup = true;

        [Tooltip("Ammo this pickup carries. -1 = a full magazine. Dropped weapons keep the ammo they had.")]
        [SerializeField] private int ammo = -1;

        /// <summary>Configures a pickup spawned at runtime (used when a weapon is dropped).</summary>
        public void Setup(WeaponObject data, int carriedAmmo = -1)
        {
            weapon = data;
            ammo = carriedAmmo;
        }

        public void OnInteract(CharacterManager interactor)
        {
            if (weapon == null || interactor == null) return;

            var holder = interactor.combatManager != null ? interactor.combatManager.WeaponHolder : null;
            if (holder == null) return;

            if (holder.Owns(weapon))
            {
                if (holder.TryAddAmmo(weapon, ammo)) Destroy(gameObject);
                return;
            }

            if (!holder.AddWeapon(weapon, equipOnPickup)) return;

            if (ammo >= 0 && holder.GetWeapon(weapon) is RangedWeapon ranged) ranged.SetAmmo(ammo);
            Destroy(gameObject);
        }
    }
}
