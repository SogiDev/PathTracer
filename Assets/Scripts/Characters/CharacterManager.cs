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
        public bool isSprinting, isCrouching, isJumping, isGrounded;
        // Animation
        public bool isUsingRootMotion, isPerformingAction;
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

        }

        protected virtual void LateUpdate()
        {

        }
    }
}