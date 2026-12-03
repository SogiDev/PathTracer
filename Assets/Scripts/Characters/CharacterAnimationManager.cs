using UnityEngine;

namespace DS {

    [RequireComponent(typeof(Animator))]
    public class CharacterAnimationManager : MonoBehaviour
    {
        private CharacterManager character;
        protected Animator animator;
        

        protected virtual void Awake()
        {
            animator = GetComponent<Animator>();
            character = GetComponent<CharacterManager>();
        }

        protected virtual void Start()
        {
        }

        protected virtual void Update()
        {
            //animator.SetBool(Animator.StringToHash("IsWalking"), moveAmount > 0);
            animator.SetFloat(Animator.StringToHash("InAirTimer"), character.InAirTimer);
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