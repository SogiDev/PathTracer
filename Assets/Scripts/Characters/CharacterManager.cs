using System;
using UnityEngine;

namespace DS
{

    [RequireComponent(typeof(CharacterLocomotionManager))]
    [RequireComponent(typeof(CharacterAnimationManager))]
    [RequireComponent(typeof(CharacterCombatManager))]
    [RequireComponent(typeof(CharacterAbilityManager))]
    [RequireComponent(typeof(CharacterSoundManager))]
    [RequireComponent(typeof(CharacterController))]
    public class CharacterManager : MonoBehaviour
    {
        internal CharacterLocomotionManager locomotionManager;
        internal CharacterAnimationManager animationManager;
        internal CharacterCombatManager combatManager;
        internal CharacterAbilityManager abilityManager;
        internal CharacterSoundManager soundManager;
        internal Animator animator;

        [Header("Stats")]
        [SerializeField] private CharacterStat health = new(100f);
        [SerializeField] private CharacterStat stamina = new(100f, 20f, 1f);
        [SerializeField] private CharacterStat energy = new(100f, 5f, 2f);
        public CharacterStat Health => health;
        public CharacterStat Stamina => stamina;
        public CharacterStat Energy => energy;

        [Header("Damage Stats")]
        [Tooltip("Damage every hit starts from. The weapon's, ability's or fists' own damage is added to it (see DamageOutput.Calculate).")]
        [SerializeField, Min(0f)] private float baseDamage = 5f;
        [Tooltip("Points in each element. Each point raises the damage this character does in that element, " +
                 "and weapons and abilities need a number of points to be equipped or activated.")]
        [SerializeField] private ElementStats elementStats = new();
        [Tooltip("Damage multiplier each element point adds: at 0.05, 10 Fire points make Fire damage 1.5x.")]
        [SerializeField, Min(0f)] private float multiplierPerPoint = 0.05f;
        public float BaseDamage => baseDamage;
        public ElementStats ElementStats => elementStats;

        public bool IsDead { get; private set; }
        public event Action Died;

        // States
        [Header("Movement States")]
        public MovementState MovementState { get; private set; }
        public bool IsGrounded { get; private set; } = true;
        public bool IsJumping { get; private set; } = false;
        public float InAirTimer = 0;

        [Header("Combat States")]
        public bool IsAttacking { get; set; } = false;
        public bool IsDashing { get; private set; }
        public bool IsHoldingWeapon { get; private set; }
        public bool canAttack = true;

        [Header("Animation States")]
        public bool IsUsingRootMotion { get; private set; }
        public bool IsPerformingAction { get; private set; }
        public bool canMove = true, canRotate = true;

        // Start is called once before the first execution of Update after the MonoBehaviour is created

        protected virtual void Awake()
        {
            locomotionManager = GetComponent<CharacterLocomotionManager>();
            animationManager = GetComponent<CharacterAnimationManager>();
            combatManager = GetComponent<CharacterCombatManager>();
            soundManager = GetComponent<CharacterSoundManager>();
            animator = GetComponent<Animator>();

            // RequireComponent only adds it to characters made after it was added, so older ones get it here
            abilityManager = GetComponent<CharacterAbilityManager>();
            if (abilityManager == null) abilityManager = gameObject.AddComponent<CharacterAbilityManager>();

            health.Refill();
            stamina.Refill();
            energy.Refill();
        }
        protected virtual void Start()
        {

        }

        // Update is called once per frame
        protected virtual void Update()
        {
            IsGrounded = locomotionManager.IsGrounded;
            IsDashing = locomotionManager.IsDashing;
            MovementState = locomotionManager.movementState;
            IsHoldingWeapon = combatManager.WeaponHolder != null;

            if (!IsDead)
            {
                health.Tick(Time.deltaTime);
                stamina.Tick(Time.deltaTime);
                energy.Tick(Time.deltaTime);
            }
        }

        protected virtual void LateUpdate()
        {

        }

        #region Element Stats
        /// <summary>The damage multiplier for one element: 1, plus Multiplier Per Point for each point in it.</summary>
        public float GetElementMultiplier(AbilityElement element) => 1f + elementStats[element] * multiplierPerPoint;

        /// <summary>True when the character has at least the required points in every element.</summary>
        public bool MeetsRequirements(ElementStats requirements)
        {
            foreach (var element in ElementStats.Elements)
            {
                if (elementStats[element] < requirements[element]) return false;
            }
            return true;
        }
        #endregion

        #region Remove Stats
        /// <summary>Takes the total of every element in <paramref name="damage"/> from Health.</summary>
        public void TakeDamage(DamageOutput damage) => TakeHealth(damage.Total);

        /// <summary>Takes health directly, with no elements (health costs). Kills the character at zero.</summary>
        public void TakeHealth(float amount)
        {
            if (IsDead || amount <= 0) return;

            health.Reduce(amount);
            if (!health.IsEmpty) return;

            IsDead = true;
            OnDeath();
            Died?.Invoke();
        }
        public void TakeStamina(float damage)
        {
            if (IsDead || damage <= 0) return;

            stamina.Reduce(damage);
        }
        public void TakeEnergy(float damage)
        {
            if (IsDead || damage <= 0) return;

            energy.Reduce(damage);
        }

        #endregion
        
        /// <summary>Stops the character acting. Override to add what else happens on death.</summary>
        protected virtual void OnDeath()
        {
            canMove = false;
            canRotate = false;
            canAttack = false;
            IsPerformingAction = true; // Also blocks jump, dash, sprint, crouch and flight
        }

    }
}