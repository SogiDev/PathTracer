using UnityEngine;
using UnityEngine.AI;

namespace DS
{
    /// <summary>
    /// Animates from the NavMeshAgent's velocity. Root motion stays unused because the base class
    /// handles OnAnimatorMove without applying it, leaving the agent in charge of movement.
    /// </summary>
    public class EnemyAnimationManager : CharacterAnimationManager
    {
        private static readonly int IsWalking = Animator.StringToHash("IsWalking");
        private NavMeshAgent agent;

        protected override void Awake()
        {
            base.Awake();
            agent = GetComponent<NavMeshAgent>();
        }

        protected override void Update()
        {
            if (animator.runtimeAnimatorController == null) return;

            var velocity = agent.velocity;
            velocity.y = 0f;
            animator.SetBool(IsWalking, velocity.sqrMagnitude > 0.01f);
        }
    }
}
