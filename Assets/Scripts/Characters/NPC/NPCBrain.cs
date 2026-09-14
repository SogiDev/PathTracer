using UnityEngine;
using UnityEngine.AI;

namespace DS
{
    public enum NPCState
    {
        Idle,
        Wander,
        Alert
    }

    [RequireComponent(typeof(NPCInteraction))]
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Animator))]
    [DisallowMultipleComponent]
    public class NPCBrain : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] internal NPCData identity;
        [SerializeField] internal NPCInteraction interaction;
        [SerializeField] internal Animator animator;

        [SerializeField] internal bool isMimic = false;


        [Header("Post")]
        [SerializeField] private Transform station;

        [Header("Wander")]
        [SerializeField] private float wanderRadius = 4f;
        [SerializeField] private float idleMinTime = 1f;
        [SerializeField] private float idleMaxTime = 3f;

        [Header("NavMesh")]
        [SerializeField] private float navMeshSearchDistance = 5f;
        internal bool canMove = true;

        [Header("Alert")]
        [SerializeField] private float alertDuration = 3f;

        public NPCState State { get; private set; } = NPCState.Idle;

        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        private NavMeshAgent agent;

        private Vector3 homePosition;
        private float stateTimer;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            if (identity == null)
            {
                Debug.LogError(
                    $"{gameObject.name}: NPCBrain requires an NPCData asset. " +
                    $"Please assign one in the inspector."
                );
            }
        }

        private void Start()
        {

            if (!PlaceOnNavMesh())
            {
                Debug.LogError(
                    $"{gameObject.name}: Could not find NavMesh nearby. " +
                    $"Make sure your floor has a baked NavMesh."
                );

                enabled = false;
                return;
            }

            SetHomePosition();

            EnterIdle();
        }

        private void Update()
        {
            if (agent == null || !agent.isOnNavMesh)
                return;

            if (canMove)
            {
                if (agent.isStopped)
                {
                    agent.isStopped = false;
                }

                switch (State)
                {
                    case NPCState.Idle:
                        animator.SetBool(IsWalkingHash, false);
                        TickIdle();
                        break;

                    case NPCState.Wander:
                        animator.SetBool(IsWalkingHash, true);
                        TickWander();
                        break;

                    case NPCState.Alert:
                        animator.SetBool(IsWalkingHash, true);
                        TickAlert();
                        break;
                }
            }
            else if (!agent.isStopped)
            {
                // Hold position while something else owns this NPC (dialogue, cutscene)
                // rather than letting the agent keep walking its last path.
                agent.isStopped = true;
                animator.SetBool(IsWalkingHash, false);
            }

            // The agent owns transform.position while updatePosition is true - never
            // write to the transform from here or the agent gets dragged back.
            //animator.SetFloat(SpeedHash, agent.velocity.magnitude);
        }

        private bool PlaceOnNavMesh()
        {
            if (agent.isOnNavMesh)
            {
                return true;
            }

            if (NavMesh.SamplePosition(
                transform.position,
                out NavMeshHit hit,
                navMeshSearchDistance,
                NavMesh.AllAreas))
            {
                return agent.Warp(hit.position);
            }

            return false;
        }

        private void SetHomePosition()
        {
            Vector3 requestedHome =
                station != null
                    ? station.position
                    : transform.position;

            if (NavMesh.SamplePosition(
                requestedHome,
                out NavMeshHit hit,
                navMeshSearchDistance,
                NavMesh.AllAreas))
            {
                homePosition = hit.position;
            }
            else
            {
                homePosition = transform.position;

            }

        }

        private void EnterIdle()
        {
            State = NPCState.Idle;

            if (agent.isOnNavMesh)
            {
                agent.ResetPath();
            }

            stateTimer = Random.Range(
                idleMinTime,
                idleMaxTime
            );
        }

        private void TickIdle()
        {
            stateTimer -= Time.deltaTime;

            if (stateTimer <= 0f)
            {
                EnterWander();
            }
        }

        private void EnterWander()
        {
            for (int attempt = 0; attempt < 10; attempt++)
            {
                Vector2 randomCircle =
                    Random.insideUnitCircle * wanderRadius;

                Vector3 randomPoint =
                    homePosition +
                    new Vector3(
                        randomCircle.x,
                        0f,
                        randomCircle.y
                    );

                if (NavMesh.SamplePosition(
                    randomPoint,
                    out NavMeshHit hit,
                    wanderRadius,
                    NavMesh.AllAreas))
                {
                    State = NPCState.Wander;

                    bool destinationSet =
                        agent.SetDestination(hit.position);

                    if (destinationSet)
                    {

                        return;
                    }
                }
            }
            EnterIdle();
        }

        private void TickWander()
        {
            if (agent.pathPending)
                return;

            if (agent.pathStatus == NavMeshPathStatus.PathInvalid)
            {
                EnterIdle();
                return;
            }

            if (!agent.hasPath)
            {
                EnterIdle();
                return;
            }

            if (agent.remainingDistance <=
                agent.stoppingDistance + 0.1f)
            {
                EnterIdle();
            }
        }

        private void TickAlert()
        {
            stateTimer -= Time.deltaTime;

            if (stateTimer <= 0f)
            {
                EnterIdle();
            }
        }

        public void TriggerAlert(float duration = -1f)
        {
            if (!agent.isOnNavMesh)
                return;

            State = NPCState.Alert;

            agent.ResetPath();

            stateTimer =
                duration > 0f
                    ? duration
                    : alertDuration;
        }

        public void SetStation(Transform newStation)
        {
            station = newStation;

            if (Application.isPlaying)
            {
                SetHomePosition();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center;

            if (Application.isPlaying)
            {
                center = homePosition;
            }
            else
            {
                center =
                    station != null
                        ? station.position
                        : transform.position;
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(center, wanderRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(center, 0.25f);
        }
    }
}