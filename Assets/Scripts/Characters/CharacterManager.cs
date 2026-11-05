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

        internal CharacterController characterController;
        internal Animator animator;

        // States
        [Header("States")]
        public MovementState MovementState { get; private set; }
        public bool IsGrounded { get; private set; }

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
            characterController = GetComponent<CharacterController>();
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
            
        }

        protected virtual void OnDestroy()
        {
            //soundManager.PlaySound(SoundType.Death);
        }

    }
}