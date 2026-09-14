using UnityEngine;

namespace DS
{

    [RequireComponent(typeof(CharacterLocomotionManager))]
    [RequireComponent(typeof(CharacterAnimationManager))]
    [RequireComponent(typeof(CharacterCombatManager))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(Animator))]
    public class CharacterManager : MonoBehaviour
    {

        internal CharacterLocomotionManager locomotionManager;
        internal CharacterAnimationManager animationManager;
        internal CharacterCombatManager combatManager;

        internal CharacterController characterController;
        internal Animator animator;

        // States
        public bool isSprinting, isCrouching, isJumping, isGrounded;
        // Animation
        public bool isUsingRootMotion, isPerformingAction;
        public bool canMove = true, canRotate = true;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public virtual void Start()
        {
            locomotionManager = GetComponent<CharacterLocomotionManager>();
            animationManager = GetComponent<CharacterAnimationManager>();
            combatManager = GetComponent<CharacterCombatManager>();
            characterController = GetComponent<CharacterController>();
            animator = GetComponent<Animator>();
        }

        // Update is called once per frame
        public virtual void Update()
        {

        }

        public virtual void LateUpdate()
        {

        }
    }
}