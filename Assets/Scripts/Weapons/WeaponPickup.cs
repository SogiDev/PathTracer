using UnityEngine;

namespace DS
{
    /// <summary>
    /// A weapon lying in the world. Put it on an object with a Collider on the player's interaction layer
    /// (and whatever model you want to show). Interacting:
    /// - weapon not owned: adds it to the interactor's HandWeaponHolder (and equips it);
    /// - weapon already owned: refills its ammo and is consumed, unless there was nothing to refill.
    /// Does nothing if the holder is full.
    /// </summary>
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
