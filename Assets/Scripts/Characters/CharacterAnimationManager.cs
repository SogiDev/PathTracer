using UnityEngine;
using UnityEngine.AI;

namespace DS {

    public class CharacterAnimationManager : MonoBehaviour
    {
        private NavMeshAgent agent;
        internal Animator animator;

        protected virtual void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();
        }

        protected virtual void Update()
        {
            if (agent != null)
            {
                UpdateAgent();
            }
        }


        protected virtual void OnAnimatorIK(int layerIndex)
        {
            if (animator != null)
            {
                animator.SetLookAtWeight(1);
                if (agent != null) { animator.SetLookAtPosition(agent.steeringTarget); }
            }
        }

        protected virtual void OnAnimatorMove()
        {
            if (agent != null && agent.isStopped == false)
            {
                agent.velocity = animator.deltaPosition / Time.deltaTime;
            }
        }

        private void UpdateAgent()
        {
            if (agent.isStopped == false)
            {
                var moveAmount = agent.velocity.magnitude;
                animator.SetBool(Animator.StringToHash("IsWalking"), moveAmount > 0);
            }
            animator.SetFloat(Animator.StringToHash("MoveSpeed"), agent.velocity.magnitude);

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