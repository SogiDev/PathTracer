using System;
using System.Collections.Generic;
using UnityEngine;

namespace DS
{

    [RequireComponent(typeof(CharacterLocomotionManager))]
    [RequireComponent(typeof(CharacterAnimationManager))]
    [RequireComponent(typeof(CharacterCombatManager))]
    [RequireComponent(typeof(CharacterSoundManager))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(Animator))]
    public class CharacterManager : MonoBehaviour
    {
        internal CharacterLocomotionManager locomotionManager;
        internal CharacterAnimationManager animationManager;
        internal CharacterCombatManager combatManager;
        internal CharacterSoundManager soundManager;
        internal Animator animator;

        [Header("Stats")]
        [SerializeField] private CharacterStat health = new(100f);
        [SerializeField] private CharacterStat stamina = new(100f, 20f, 1f);
        [SerializeField] private CharacterStat energy = new(100f, 5f, 2f);
        public CharacterStat Health => health;
        public CharacterStat Stamina => stamina;
        public CharacterStat Energy => energy;
        public bool IsDead { get; private set; }
        public event Action Died;

        // States
        [Header("Movement States")]
        public MovementState MovementState { get; private set; }
        public bool IsGrounded { get; private set; } = true;
        public bool IsJumping { get; private set; } = false;

        [Header("Combat States")]
        [SerializeField] private List<AbilityObject> abilities;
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

        protected virtual void FixedUpdate()
        {

        }

        protected virtual void LateUpdate()
        {
            //animator.SetBool(Animator.StringToHash("IsGrounded"), IsGrounded);
            //animator.SetBool(Animator.StringToHash("IsPerformingAction"), IsPerformingAction);
            //animator.SetBool(Animator.StringToHash("IsUsingRootMotion"), IsUsingRootMotion);
        }

        protected virtual void OnDestroy()
        {
            //soundManager.PlaySound(SoundType.Death);
        }

        public void AddAbility(AbilityObject ability)
        {
            if (abilities.Contains(ability))
            {
                Debug.LogWarning("Ability Already Added", gameObject);
                return;
            }
            Debug.Log(ability.name + " was added.", gameObject);
            abilities.Add(ability);
        }
        public void RemoveAbility(AbilityObject ability)
        {
            if (abilities.Contains(ability))
            {
                Debug.Log(ability.name + " was removed.", gameObject);
                abilities.Remove(ability);
                return;
            }
            
        }
        public void TakeDamage(float damage)
        {
            if (IsDead || damage <= 0) return;

            health.Reduce(damage);
            if (!health.IsEmpty) return;

            IsDead = true;
            OnDeath();
            Died?.Invoke();
        }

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