using UnityEngine;

namespace DS {

    [RequireComponent(typeof(Animator))]
    public class CharacterAnimationManager : MonoBehaviour
    {
        protected CharacterManager character;
        protected CharacterLocomotionManager locomotionManager;
        protected Animator animator;

        [Header("Strings")]

        protected int walkString = Animator.StringToHash("IsWalking");
        protected int flightString = Animator.StringToHash("IsFlying");
        protected int inAirTimerString = Animator.StringToHash("InAirTimer");
        protected int moveXString = Animator.StringToHash("MoveX");
        protected int moveYString = Animator.StringToHash("MoveY");
        protected int moveZString = Animator.StringToHash("MoveZ");

        protected virtual void Awake()
        {
            animator = GetComponent<Animator>();
            character = GetComponent<CharacterManager>();
            locomotionManager = GetComponent<CharacterLocomotionManager>();
        }

        protected virtual void Start()
        {
        }

        protected virtual void Update()
        {
            //animator.SetBool(Animator.StringToHash("IsWalking"), moveAmount > 0);
            animator.SetFloat(inAirTimerString, character.InAirTimer);
            animator.SetFloat(moveXString, locomotionManager.MoveDirection.x);
            animator.SetFloat(moveYString, locomotionManager.MoveDirection.y);
            animator.SetFloat(moveZString, locomotionManager.MoveDirection.z);
        }


        protected virtual void OnAnimatorIK(int layerIndex)
        {
            if (animator != null)
            {
                animator.SetLookAtWeight(1);
            }
        }

        protected virtual void OnAnimatorMove()
        {
            
        }

        public void SetActiveLayer(string layerName, bool isActive = true)
        {
            int index = animator.GetLayerIndex(layerName);
            float targetWeight = isActive ? 1.0f : 0.0f;
            animator.SetLayerWeight(index, targetWeight);
        }

        internal void PlayTargetAnimation(string targetAnim, bool isInteracting, bool canRotate = false)
        {
            animator.CrossFade(targetAnim, 0.2f);
        }

    }
}