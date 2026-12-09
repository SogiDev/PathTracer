using System.Collections;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// Base for the component that runs an ability. You don't add these by hand: put the AbilityObject in the
    /// ability list of the character's CharacterAbilityManager (or call its AddAbility) and it adds the script
    /// the asset uses (see AbilityManager).
    /// Activated abilities override OnActivate (see Ability_Storm_Tornado); abilities applied to the character
    /// do their work while the component exists (see FlightAbility).
    /// </summary>
    public class Ability : MonoBehaviour
    {
        [SerializeField] protected CharacterManager character;
        [SerializeField] internal AbilityObject ability;
        // The character's ability list this component belongs to
        private CharacterAbilityManager owner;
        public bool IsActive { get; protected set; } = false;

        [Header("Audio")]
        [SerializeField] private AudioClip activateSound;
        [SerializeField] private AudioClip deactivateSound;

        [Header("Details")]
        [SerializeField] protected Vector3 positionOffset = Vector3.zero;
        [SerializeField] protected Quaternion rotationOffset = Quaternion.identity;
        [SerializeField] protected bool canDamage = true;

        protected virtual void Awake()
        {
            if (character == null) character = GetComponent<CharacterManager>();

            // AddComponent runs Awake before the character can hand over the asset, so look it up by script name.
            if (ability == null) ability = AbilityManager.GetAbility(GetType());

            // Registered now, before OnEnable, so the character already knows about this component while it starts up.
            if (owner == null) owner = GetComponent<CharacterAbilityManager>();
            if (owner != null) owner.RegisterAbility(this);

            if (TryGetComponent<Collider>(out var collider))
            {
                collider.isTrigger = true;
            }
        }

        protected virtual void Start()
        {
            if (ability == null)
            {
                Debug.LogError($"No AbilityObject in Resources/{AbilityManager.ResourceFolder} uses {GetType().Name} (for {gameObject.name}): drag it into an asset's Ability Function, or name the asset {GetType().Name}.", gameObject);
            }
        }

        // Update is called once per frame
        protected virtual void Update()
        {

        }

        /// <summary>Called by the character's CharacterAbilityManager right after it adds this component.</summary>
        internal void Initialize(CharacterAbilityManager abilities, AbilityObject data)
        {
            owner = abilities;
            ability = data;
        }
        internal bool Activate()
        {
            if (ability == null || !isActiveAndEnabled) return false;

            if (IsActive) {
                Debug.Log(ability.name + " is active", gameObject);
                return false;
            }

            if (!character.MeetsRequirements(ability.elementRequirements))
            {
                Debug.Log($"{character.name} can't activate {ability.abilityName}: it needs {ability.elementRequirements}, {character.name} has {character.ElementStats}.", gameObject);
                return false;
            }

            IsActive = true;
            ActivateCooldown();
            DeductCost();
            OnActivate();
            return true;
        }

        /// <summary>What the ability does when used. Only runs once Activate has checked the cooldown and element requirements.</summary>
        protected virtual void OnActivate()
        {

        }

        /// <summary>The ability's damage: the character's base damage and element stats with the ability's damage and element.</summary>
        protected DamageOutput GetDamage() => DamageOutput.Calculate(character, ability.baseDamage, ability.abilityElement);

        protected void ActivateCooldown()
        {
            StartCoroutine(Timer(ability.abilityCooldown));
        }

        protected void DeductCost()
        {
            switch (ability.abilityCostType)
            {
                case AbilityCostType.Health:
                    character.TakeHealth(ability.abilityCost);
                    break;
                case AbilityCostType.Energy:
                    character.TakeEnergy(ability.abilityCost);
                    break;
                case AbilityCostType.Stamina:
                    character.TakeStamina(ability.abilityCost);
                    break;
            }
        }

        protected virtual void Deactivate()
        {
            Debug.Log(ability.name + " was deactivated", gameObject);
            IsActive = false;
        }

        private IEnumerator Timer(int timer)
        {
            yield return new WaitForSeconds(timer);
            IsActive = false;
        }

        protected virtual void OnEnable()
        {

        }

        protected virtual void OnDisable()
        {

        }

        protected virtual void OnDestroy()
        {
            // Covers Destroy(ability) called directly instead of CharacterAbilityManager.RemoveAbility
            if (owner != null) owner.UnregisterAbility(this);
        }
    }
}
