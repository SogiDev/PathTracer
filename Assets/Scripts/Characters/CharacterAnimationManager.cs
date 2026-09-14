using UnityEngine;
using UnityEngine.AI;

namespace DS {

    public class CharacterAnimationManager : MonoBehaviour
    {
        private NavMeshAgent agent;
        internal Animator animator;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        virtual protected void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();
        }

        // Update is called once per frame
        virtual protected void Update()
        {
            if (agent != null && agent.isStopped == false)
            {
                var moveAmount = agent.velocity.magnitude;
                animator.SetBool("IsWalking", moveAmount > 0);
            }
        }
    }
}