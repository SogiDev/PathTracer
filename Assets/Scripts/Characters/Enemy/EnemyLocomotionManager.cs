using UnityEngine;
using UnityEngine.AI;

namespace DS
{
    /// <summary>
    /// AI movement. The <see cref="NavMeshAgent"/> plans the path and moves and turns the enemy itself.
    /// The CharacterController is never moved from here; it only remains as the enemy's collider.
    /// Speed is set below; acceleration and turn rate are set on the NavMeshAgent.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyLocomotionManager : CharacterLocomotionManager
    {
        [Header("Navigation")]
        [SerializeField] private float walkSpeed = 1.5f;
        [SerializeField] private float runSpeed = 4f;
        [Tooltip("Turn rate when facing a target while standing still. While moving, the agent's Angular Speed is used.")]
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float navMeshSnapDistance = 2f;

        private NavMeshAgent agent;

        public bool HasArrived => agent.isOnNavMesh && !agent.pathPending &&
                                  agent.remainingDistance <= agent.stoppingDistance + 0.05f;

        protected override void Awake()
        {
            base.Awake();
            agent = GetComponent<NavMeshAgent>();
        }

        protected override void Update()
        {
            // No base.Update(): its ground check is for CharacterController movement.
            // An agent stays on the NavMesh surface, so IsGrounded keeps its initial value of true.
            if (!EnsureOnNavMesh()) return;

            agent.isStopped = !character.canMove;
            if (!character.canMove) agent.velocity = Vector3.zero; // Halt at once instead of coasting
            agent.updateRotation = character.canRotate;
        }

        /// <summary>Paths to <paramref name="destination"/>. False if no path could be requested.</summary>
        public bool MoveTo(Vector3 destination, float stoppingDistance, bool run)
        {
            if (!agent.isOnNavMesh) return false;
            agent.speed = run ? runSpeed : walkSpeed;
            agent.stoppingDistance = stoppingDistance;
            return agent.SetDestination(destination);
        }

        /// <summary>A random NavMesh position within <paramref name="radius"/> of <paramref name="center"/>.</summary>
        public bool TryGetRandomPoint(Vector3 center, float radius, out Vector3 point)
        {
            var offset = Random.insideUnitCircle * radius;
            var candidate = center + new Vector3(offset.x, 0f, offset.y);
            bool found = NavMesh.SamplePosition(candidate, out var hit, navMeshSnapDistance, agent.areaMask);

            point = found ? hit.position : center;
            return found;
        }

        public void Stop()
        {
            if (agent.isOnNavMesh) agent.ResetPath();
        }

        public void FaceTowards(Vector3 position)
        {
            var direction = position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.0001f) return;

            var targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Covers enemies spawned slightly above the NavMesh, or pushed off it
        private bool EnsureOnNavMesh()
        {
            if (agent.isOnNavMesh) return true;

            return NavMesh.SamplePosition(transform.position, out var hit, navMeshSnapDistance, agent.areaMask) &&
                   agent.Warp(hit.position);
        }
    }
}
