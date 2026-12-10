using System;
using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    [RequireComponent(typeof(SphereCollider))]
    public class HandWeaponHolder : MonoBehaviour
    {
        [SerializeField] private WeaponObject startingWeapon;
        [Tooltip("Runtime only: the active weapon instance, set by Select. Leave empty in the prefab.")]
        [SerializeField] private Weapon currentWeapon;
        [SerializeField] private int maxWeapons = 4;
        [SerializeField] private SphereCollider sphereCollider;

        [Header("Dropping")]
        [Tooltip("How far in front of the owner a dropped weapon lands.")]
        [SerializeField] private float dropDistance = 1f;
        [SerializeField] private float dropHeight = 1f;

        [Tooltip("The fists' own damage. Like a weapon's, it is added to the owner's Base Damage, as physical damage.")]
        [SerializeField] private float punchDamage = 1.0f;

        private CharacterManager owner;
        private readonly List<Weapon> weapons = new();
        private int activeIndex = -1;

        public IReadOnlyList<Weapon> Weapons => weapons;
        public Weapon CurrentWeapon => currentWeapon;
        public bool HasWeapon => CurrentWeapon != null;

        /// <summary>Raised after the active weapon changes. The argument is null when holstered.</summary>
        public event Action<Weapon> WeaponChanged;

        private void Awake()
        {
            sphereCollider = GetComponent<SphereCollider>();
            owner = GetComponentInParent<CharacterManager>();
            currentWeapon = null; // Never trust a value left in the prefab: only Select sets it.
        }

        private void Start()
        {
            if (startingWeapon != null) Equip(startingWeapon);
        }

        #region Inventory
        /// <summary>
        /// Adds a weapon to the owned list. Fails (false) if it is invalid, already owned, the holder is full, or the
        /// owner doesn't have the weapon's element requirements.
        /// </summary>
        public bool AddWeapon(WeaponObject data, bool equip = true)
        {
            if (data == null || data.prefab == null) return false;
            if (IndexOf(data) >= 0 || weapons.Count >= maxWeapons) return false;

            if (owner != null && !owner.MeetsRequirements(data.elementRequirements))
            {
                Debug.Log($"{owner.name} can't equip {data.weaponName}: it needs {data.elementRequirements}, {owner.name} has {owner.ElementStats}.", data);
                return false;
            }

            var instance = Instantiate(data.prefab, transform);
            instance.transform.SetLocalPositionAndRotation(data.holdPosition, Quaternion.Euler(data.holdRotation));

            var weapon = instance.GetComponent<Weapon>();
            if (weapon == null) weapon = AddWeaponComponent(instance, data.weaponType);

            weapon.Initialize(data, owner);
            instance.SetActive(false);
            weapons.Add(weapon);

            if (equip) Select(weapons.Count - 1);
            return true;
        }

        /// <summary>Adds the weapon if needed and makes it the active one.</summary>
        public Weapon Equip(WeaponObject data)
        {
            var index = IndexOf(data);
            if (index < 0 && AddWeapon(data, false)) index = weapons.Count - 1;
            if (index >= 0) Select(index);
            return CurrentWeapon;
        }

        /// <summary>
        /// Removes an owned weapon and destroys it (no pickup is dropped; see DropCurrent for that).
        /// Fails if it isn't owned, or if it's the active weapon and the owner is mid-attack.
        /// </summary>
        public bool RemoveWeapon(WeaponObject data)
        {
            var index = IndexOf(data);
            if (index < 0) return false;

            var weapon = weapons[index];
            var removingActive = index == activeIndex;

            if (removingActive)
            {
                if (!Select(-1)) return false; // mid-attack
            }

            // Indices after the removed one shift down.
            weapons.RemoveAt(index);
            if (!removingActive && activeIndex > index) activeIndex--;

            Destroy(weapon.gameObject);
            return true;
        }

        public bool Owns(WeaponObject data) => IndexOf(data) >= 0;

        public Weapon GetWeapon(WeaponObject data)
        {
            var index = IndexOf(data);
            return index >= 0 ? weapons[index] : null;
        }

        /// <summary>
        /// Adds ammo to an owned ranged weapon (negative amount = refill to full).
        /// Returns false if the weapon isn't owned, isn't ranged, is unlimited, or was already full.
        /// </summary>
        public bool TryAddAmmo(WeaponObject data, int amount = -1)
        {
            if (GetWeapon(data) is not RangedWeapon ranged) return false;
            return ranged.AddAmmo(amount < 0 ? int.MaxValue : amount);
        }

        /// <summary>
        /// Drops the active weapon into the world as its pickup prefab (keeping ranged ammo) and falls back to fists.
        /// Fails mid-attack, with nothing equipped, or if the weapon has no pickup prefab (nothing is destroyed then).
        /// </summary>
        public bool DropCurrent()
        {
            var weapon = CurrentWeapon;
            if (weapon == null) return false;

            var data = weapon.Data;
            if (data.pickupPrefab == null)
            {
                Debug.LogWarning($"{data.weaponName} has no pickup prefab, so it can't be dropped.", data);
                return false;
            }

            var index = activeIndex;
            if (!Select(-1)) return false; // mid-attack

            weapons.RemoveAt(index);

            var origin = owner != null ? owner.transform : transform;
            var position = origin.position + origin.forward * dropDistance + Vector3.up * dropHeight;
            var pickup = Instantiate(data.pickupPrefab, position, Quaternion.identity);
            pickup.Setup(data, weapon is RangedWeapon ranged ? ranged.Ammo : -1);

            Destroy(weapon.gameObject);
            return true;
        }

        public bool EquipNext() => Cycle(1);
        public bool EquipPrevious() => Cycle(-1);

        /// <summary>Holsters the active weapon (fists again). Owned weapons are kept.</summary>
        public bool Unequip() => Select(-1);

        private bool Cycle(int direction)
        {
            if (weapons.Count == 0) return false;

            var index = activeIndex < 0
                ? (direction > 0 ? 0 : weapons.Count - 1)
                : (activeIndex + direction + weapons.Count) % weapons.Count;

            return Select(index);
        }

        /// <summary>Switches to <paramref name="index"/> (-1 = holster). Refused mid-attack.</summary>
        private bool Select(int index)
        {
            if (index == activeIndex) return true;
            if (index < -1 || index >= weapons.Count) return false;
            if (owner != null && owner.IsAttacking) return false;

            var previous = CurrentWeapon;
            if (previous != null)
            {
                previous.DeactivateAttack();
                previous.gameObject.SetActive(false);
            }

            activeIndex = index;
            currentWeapon = index >= 0 ? weapons[index] : null;

            var current = currentWeapon;
            if (current != null) current.gameObject.SetActive(true);

            WeaponChanged?.Invoke(current);
            return true;
        }

        private int IndexOf(WeaponObject data)
        {
            for (var i = 0; i < weapons.Count; i++)
            {
                if (weapons[i].Data == data) return i;
            }
            return -1;
        }

        private static Weapon AddWeaponComponent(GameObject target, WeaponType type) => type switch
        {
            WeaponType.Ranged => target.AddComponent<RangedWeapon>(),
            WeaponType.Special => target.AddComponent<SpecialWeapon>(),
            _ => target.AddComponent<MeleeWeapon>(),
        };
        #endregion

        #region Fists
        public void EnableCollider()
        {
            sphereCollider.enabled = true;
        }

        public void DisableCollider()
        {
            sphereCollider.enabled = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other is SphereCollider)
            {
                Debug.Log("Collider Collision");
                // Bounce Back and Repel Attack?
            }

            var character = other.GetComponentInParent<CharacterManager>();
            if (character != null && character != owner)
            {
                character.TakeDamage(DamageOutput.Calculate(owner, punchDamage, AbilityElement.None));
            }
        }
        #endregion

        #region Animation events
        /// <summary>Damage moment of the equipped weapon: hitbox on (melee), shot (ranged), burst (special).</summary>
        public void EnableWeaponCollider()
        {
            if (CurrentWeapon != null) CurrentWeapon.ActivateAttack();
        }

        public void DisableWeaponCollider()
        {
            if (CurrentWeapon != null) CurrentWeapon.DeactivateAttack();
        }
        #endregion
    }
}
