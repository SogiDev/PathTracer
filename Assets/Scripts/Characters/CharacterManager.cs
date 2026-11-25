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

        // States
        [Header("Movement States")]
        public MovementState MovementState { get; private set; }
        public bool IsGrounded { get; private set; } = true;
        public bool IsJumping { get; private set; } = false;

        [Header("Combat States")]
        public bool IsAttacking { get; set; } = false;
        public bool canAttack = true;

        // Animation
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
        }
        protected virtual void Start()
        {
            
        }

        // Update is called once per frame
        protected virtual void Update()
        {
            IsGrounded = locomotionManager.IsGrounded;
            MovementState = locomotionManager.movementState;
        }

        protected virtual void FixedUpdate()
        {

        }

        protected virtual void LateUpdate()
        {
            //animator.SetBool(Animator.StringToHash("IsGrounded"), IsGrounded);
            //animator.SetBool(Animator.StringToHash("IsJumping"), IsJumping);
            //animator.SetBool(Animator.StringToHash("IsPerformingAction"), IsPerformingAction);
            //animator.SetBool(Animator.StringToHash("IsUsingRootMotion"), IsUsingRootMotion);
            //animator.SetBool(Animator.StringToHash("CanMove"), canMove);
        }

        protected virtual void OnDestroy()
        {
            //soundManager.PlaySound(SoundType.Death);
        }


        public void TakeDamage(float damage)
        {
            if (damage <= 0) return;
            // health -= mathf.abs(damage);
        }

    }
}