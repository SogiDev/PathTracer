using UnityEngine;
using UnityEngine.UI;

namespace DS
{
    public enum EnemyState
    {
        Idle,       // Nothing to do
        Patrol,     // Walking between patrol points
        Chase,      // Can see the player and is running at them
        Search,     // Lost sight, heading to where the player was last seen
        Engage,     // Player is within attack range
    }

    [RequireComponent(typeof(EnemyLocomotionManager))]
    [RequireComponent(typeof(EnemyAnimationManager))]
    [RequireComponent(typeof(EnemyCombatManager))]
    [RequireComponent(typeof(Animator))]
    public class EnemyManager : CharacterManager
    {
        private const float WaypointTolerance = 0.2f;
        private const float TargetSearchInterval = 1f;

        [Header("Canvas")]
        [SerializeField] private Slider healthBar;

        [Header("Detection")]
        [SerializeField] private float detectionRange = 12f;
        [SerializeField] private float loseSightRange = 18f;       // Range once the player has been spotted
        [SerializeField, Range(0f, 360f)] private float viewAngle = 120f;
        [SerializeField] private float hearingRange = 3f;          // Noticed this close even from behind
        [SerializeField] private float eyeHeight = 1.6f;
        [SerializeField] private float targetHeight = 1f;          // Point on the player that is looked at
        [SerializeField] private LayerMask sightLayers = ~0;

        [Header("Chase")]
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private float repathInterval = 0.2f;
        [SerializeField] private float searchTimeout = 6f;

        [Header("Patrol")]
        [Tooltip("Visited in order, then repeated. Leave empty to wander instead. Do not parent these to the enemy.")]
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float patrolWaitTime = 2f;
        [Tooltip("With no patrol points, wander this far from the spawn position. 0 = stand still.")]
        [SerializeField] private float wanderRadius = 8f;

        [Header("Death")]
        [SerializeField] private float despawnDelay = 3f;

        public EnemyState State { get; private set; } = EnemyState.Idle;
        public Transform Target { get; private set; }

        private EnemyLocomotionManager navigation;
        private EnemyCombatManager combat;
        private Vector3 lastKnownPosition, homePosition, wanderPoint;
        private bool pathRequested;
        private float repathTimer, stateTimer, waitTimer, targetSearchTimer;
        private int patrolIndex;

        private bool HasPatrol => patrolPoints != null && patrolPoints.Length > 0;
        private EnemyState DefaultState => HasPatrol || wanderRadius > 0f ? EnemyState.Patrol : EnemyState.Idle;
        private bool IsAlerted => State is EnemyState.Chase or EnemyState.Engage or EnemyState.Search;

        // Runs when the component is first added: the model's pivot is at its feet, so lift the capsule to match.
        private void Reset()
        {
            var capsule = GetComponent<CharacterController>();
            capsule.center = new Vector3(0f, 1f, 0f);
            capsule.height = 2f;
        }

        protected override void Awake()
        {
            base.Awake();
            navigation = GetComponent<EnemyLocomotionManager>();
            combat = GetComponent<EnemyCombatManager>();
        }

        protected override void Start()
        {
            base.Start();
            homePosition = transform.position;
            PickWanderPoint();
            SetState(DefaultState);
        }

        protected override void Update()
        {
            base.Update();
            UpdateCanvas();
            if (IsDead) return;


            FindTarget();
            stateTimer += Time.deltaTime;

            if (CanSeeTarget())
            {
                lastKnownPosition = Target.position;
                // Leaving needs a bit more distance than entering, so the state doesn't flicker at the edge
                float range = State == EnemyState.Engage ? attackRange * 1.2f : attackRange;
                bool inRange = Vector3.Distance(transform.position, Target.position) <= range;
                SetState(inRange ? EnemyState.Engage : EnemyState.Chase);
            }
            else if (State is EnemyState.Chase or EnemyState.Engage)
            {
                SetState(EnemyState.Search);
            }

            switch (State)
            {
                case EnemyState.Patrol:
                    Patrol();
                    break;

                case EnemyState.Chase:
                    MoveAndCheckArrival(lastKnownPosition, attackRange * 0.8f, true);
                    break;

                case EnemyState.Search:
                    if (MoveAndCheckArrival(lastKnownPosition, WaypointTolerance, true) || stateTimer >= searchTimeout)
                    {
                        SetState(DefaultState);
                    }
                    break;

                case EnemyState.Engage:
                    if (canRotate) navigation.FaceTowards(Target.position);
                    if (Target.TryGetComponent<CharacterManager>(out var victim))
                    {
                        combat.TryAttack(victim, attackRange * 1.2f);
                    }
                    break;
            }
        }

        protected override void OnDeath()
        {
            combat.CancelAttack(); // First, as cancelling hands movement and attacking back
            navigation.Stop();
            base.OnDeath();
            Destroy(gameObject, despawnDelay);
        }

        #region State
        private void SetState(EnemyState next)
        {
            if (State == next) return;

            State = next;
            stateTimer = 0f;
            waitTimer = 0f;
            repathTimer = 0f;
            pathRequested = false;
            navigation.Stop();
        }

        // Walks the patrol points, or random points around the spawn position when there are none
        private void Patrol()
        {
            Transform point = null;
            if (HasPatrol)
            {
                patrolIndex %= patrolPoints.Length;
                point = patrolPoints[patrolIndex];
            }

            bool skip = HasPatrol && point == null; // Empty slot in the list
            var destination = point != null ? point.position : wanderPoint;
            if (!skip && !MoveAndCheckArrival(destination, WaypointTolerance, false)) return;

            waitTimer += Time.deltaTime;
            if (waitTimer < patrolWaitTime) return;

            if (HasPatrol) patrolIndex++;
            else PickWanderPoint();

            waitTimer = 0f;
            repathTimer = 0f;
            pathRequested = false;
        }

        private void PickWanderPoint()
        {
            if (!navigation.TryGetRandomPoint(homePosition, wanderRadius, out wanderPoint))
            {
                wanderPoint = homePosition;
            }
        }

        private bool MoveAndCheckArrival(Vector3 destination, float stoppingDistance, bool run)
        {
            repathTimer -= Time.deltaTime;
            if (repathTimer <= 0f)
            {
                repathTimer = repathInterval;
                pathRequested = navigation.MoveTo(destination, stoppingDistance, run);
                return false; // Give the agent a frame to work out the new path
            }

            return pathRequested && navigation.HasArrived;
        }
        #endregion
        #region Detection

        private void FindTarget()
        {
            if (Target != null) return;

            targetSearchTimer -= Time.deltaTime;
            if (targetSearchTimer > 0f) return;
            targetSearchTimer = TargetSearchInterval;

            var player = FindAnyObjectByType<PlayerManager>();
            if (player != null) Target = player.transform;
        }

        private bool CanSeeTarget()
        {
            if (Target == null) return false;
            if (Target.TryGetComponent<CharacterManager>(out var character) && character.IsDead) return false;

            var toTarget = Target.position - transform.position;
            float distance = toTarget.magnitude;
            if (distance > (IsAlerted ? loseSightRange : detectionRange)) return false;

            // The view cone only matters before the player has been noticed
            if (!IsAlerted && distance > hearingRange)
            {
                toTarget.y = 0f;
                if (Vector3.Angle(transform.forward, toTarget) > viewAngle * 0.5f) return false;
            }

            var eyes = transform.position + Vector3.up * eyeHeight;
            var aimPoint = Target.position + Vector3.up * targetHeight;
            var ray = aimPoint - eyes;
            var hits = Physics.RaycastAll(eyes, ray.normalized, ray.magnitude, sightLayers, QueryTriggerInteraction.Ignore);

            // Only the nearest thing matters, skipping our own colliders (a swinging hand can cross the view)
            Transform nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (var hit in hits)
            {
                if (hit.collider.transform.IsChildOf(transform) || hit.distance >= nearestDistance) continue;
                nearest = hit.collider.transform;
                nearestDistance = hit.distance;
            }

            return nearest == null || nearest.IsChildOf(Target);
        }

        #endregion

        private void UpdateCanvas()
        {
            if (healthBar == null) return;
            healthBar.value = Health.Current / Health.Max;
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            if (patrolPoints == null) return;

            Gizmos.color = Color.green;
            foreach (var point in patrolPoints)
            {
                if (point != null) Gizmos.DrawWireSphere(point.position, 0.3f);
            }
        }

    }
}
