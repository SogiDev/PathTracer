using UnityEngine;

namespace DS
{
    public enum MovementState
    {
        Idle,
        Walking,
        Running,
        Sprinting,
        Crouching,
        Jumping,
        Falling,
        Dashing,
        Flying
    }

    [RequireComponent(typeof(CharacterController))]
    public class CharacterLocomotionManager : MonoBehaviour
    {
        protected CharacterManager character;
        protected CharacterController controller;
        protected CharacterAnimationManager animationManager;
        private Animator animator;
        public MovementState movementState { get; private set; } = MovementState.Idle;

        [Header("Ground Check")]
        [SerializeField] private float groundCheckRadius = 0.1f;
        [SerializeField] protected float groundStickVelocity = -2f; // Small downward push so the controller stays glued to slopes
        [SerializeField] protected float groundOffset = 1f;
        [SerializeField] internal LayerMask groundLayer; // World Utility Manager

        [Header("Gravity")]
        [SerializeField] protected float gravity = -20f;           // m/s^2 (sign is ignored, always pulls down)
        [SerializeField] protected float terminalVelocity = 50f;   // Max fall speed in m/s
        [SerializeField] protected float fallStartYVelocity = -5f; // Vertical speed at which a walk-off becomes a fall

        [Header("Jump")]
        [SerializeField] protected float jumpHeight = 1.5f; // Metres reached at the apex of a jump
        [SerializeField] protected float jumpForwardSpeed = 5f; // Speed of Jumping Forward
        [SerializeField] protected float fallForwardSpeed = 5f; // Speed of Falling Forward

        [Header("Dash")]
        [SerializeField] protected float dashDistance = 6f;  // Metres covered by one dash
        [SerializeField] protected float dashDuration = 0.25f;
        [SerializeField] protected float dashCooldown = 1f;
        [SerializeField] protected float dashStaminaCost = 25f;

        [Header("Runtime (read only)")]
        public Vector3 MoveDirection { get; protected set; } = Vector3.zero;
        [SerializeField] protected float verticalVelocity;
        protected Vector3 dashVelocity;
        protected float dashTimer;
        protected float dashCooldownTimer;

        [Header("States")]
        public bool IsGrounded { get; private set; }
        public bool IsDashing => dashTimer > 0f;

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
            controller = GetComponent<CharacterController>();
            animationManager = GetComponent<CharacterAnimationManager>();
            animator = GetComponent<Animator>();
            IsGrounded = true;
        }

        protected virtual void Start()
        {

        }

        protected virtual void Update()
        {
            DetectGround();
        }

        private void DetectGround()
        {
            // controller.isGrounded is only valid after Move() and can flicker, so combine it with a probe.
            Vector3 activePosition = transform.position - new Vector3(0, groundOffset, 0);
            bool probe = Physics.SphereCast(new Ray(activePosition, -transform.up), groundCheckRadius, groundCheckRadius * 2, groundLayer);
            IsGrounded = controller.isGrounded || probe;
            if (IsGrounded)
            {
                character.InAirTimer = 0f;
                movementState = MovementState.Idle;
                var flight = character.abilityManager.GetAbility<FlightAbility>();
                if (flight != null)
                {
                    character.abilityManager.RemoveAbility(flight.ability); // Landing ends flight
                }
            }
            else
            {
                character.InAirTimer += Time.deltaTime;
            }
        }

        #region Calculations (pure, no component state)

        public static float CalculateJumpVelocity(float height, float gravity)
        {
            return Mathf.Sqrt(2f * Mathf.Max(0f, height) * Mathf.Abs(gravity));
        }

        public static float CalculateVerticalVelocity(float current, bool grounded, float gravity, float stickVelocity, float terminalVelocity, float deltaTime)
        {
            if (grounded && current <= 0f) return stickVelocity;
            return Mathf.Max(current - Mathf.Abs(gravity) * deltaTime, -Mathf.Abs(terminalVelocity));
        }

        public static Vector3 CalculateDashVelocity(Vector3 direction, float distance, float duration)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f || duration <= 0f) return Vector3.zero;
            return direction.normalized * (distance / duration);
        }

        #endregion

        #region Movement State Helpers
        protected void ApplyMovement(Vector3 horizontalVelocity)
        {
            float dt = Time.deltaTime;

            TickDash(dt);

            if (movementState != MovementState.Flying)
            {
                verticalVelocity = CalculateVerticalVelocity(verticalVelocity, IsGrounded, gravity, groundStickVelocity, terminalVelocity, dt);
            }
            UpdateAirState();

            Vector3 motion = IsDashing ? dashVelocity : horizontalVelocity;
            motion.y = verticalVelocity;

            controller.Move(motion * dt);
        }

        private void TickDash(float dt)
        {
            if (dashCooldownTimer > 0f) dashCooldownTimer -= dt;
            if (dashTimer <= 0f) return;

            dashTimer -= dt;
            if (dashTimer <= 0f)
            {
                dashTimer = 0f;
                dashVelocity = Vector3.zero;
                movementState = IsGrounded ? MovementState.Idle : MovementState.Falling;
            }
        }

        private void UpdateAirState()
        {
            if (IsDashing) return;

            if (IsGrounded)
            {
                // Landed (vertical velocity is back to the stick value, so we are not rising)
                if (verticalVelocity <= 0f && (movementState == MovementState.Jumping || movementState == MovementState.Falling))
                {
                    movementState = MovementState.Idle;
                    animator.SetTrigger("Landed");
                }
                return;
            }

            character.InAirTimer += Time.deltaTime;
            if (movementState == MovementState.Jumping)
            {
                if (verticalVelocity <= 0f) movementState = MovementState.Falling;
            }
            else if (verticalVelocity < fallStartYVelocity)
            {
                movementState = MovementState.Falling;
            }
        }

        /// <summary>Teleports safely: a CharacterController overrides transform.position unless it is disabled first.</summary>
        public void Teleport(Vector3 position)
        {
            controller.enabled = false;
            transform.position = position;
            controller.enabled = true;
            verticalVelocity = 0f;
        }

        #endregion

        #region Handle Movement
        protected void HandleSprinting()
        {
            if (character.IsPerformingAction) return;

            movementState = MovementState.Sprinting;
        }
        protected void HandleCrouch()
        {
            if (character.IsPerformingAction) return;

            movementState = MovementState.Crouching;
        }

        protected void HandleJump()
        {
            if (character.IsPerformingAction) return;
            if (IsDashing) return;

            if (!character.IsGrounded)
            {
                animationManager.PlayTargetAnimation("Jump_Double", false, true);
            }

            animationManager.PlayTargetAnimation("Jump", false, true);
            
            ForceJump(CalculateJumpVelocity(jumpHeight, gravity));
        }

        public void ForceJump(float velocity)
        {
            if (movementState == MovementState.Jumping) return;
            if (!IsGrounded) return;

            // Play Jump Animation

            verticalVelocity = velocity;
            movementState = MovementState.Jumping;
        }

        /// <summary>Starts a dash along <paramref name="direction"/> (character forward when zero).</summary>
        protected void HandleDash(Vector3 direction)
        {
            if (character.IsPerformingAction) return;
            if (IsDashing || dashCooldownTimer > 0f) return;
            if (!IsGrounded) return;

            if (direction.sqrMagnitude < 0.0001f) direction = transform.forward;

            // Play Dash Animation

            dashVelocity = CalculateDashVelocity(direction, dashDistance, dashDuration);
            if (dashVelocity == Vector3.zero) return;

            // Paid last, so a dash that can't happen costs nothing
            if (!character.Stamina.TrySpend(dashStaminaCost))
            {
                dashVelocity = Vector3.zero;
                return;
            }

            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
            movementState = MovementState.Dashing;
        }
        #endregion

        #region Flight

        internal virtual void EnableFlight()
        {
            if (character.IsPerformingAction) return;
            if (IsDashing) return;

            if (character.abilityManager.GetAbility<FlightAbility>() == null)
            {
                return; // No FlightAbility asset in Resources/Ability
            }

            // Flight is an ability applied to the character: it flies while the FlightAbility component is on it.
            // FlightAbility.OnEnable calls back in here; by then it is registered, so it isn't added twice.
            /*
            var abilities = character.abilityManager;
            if (abilities.GetAbility<FlightAbility>() == null && abilities.AddAbility<FlightAbility>() == null)
            {
                return; // No FlightAbility asset in Resources/Ability
            }
            */

            movementState = MovementState.Flying;
            gravity = 0;
            verticalVelocity = 0;
        }
        internal virtual void DisableFlight()
        {
            if (character.IsPerformingAction) return;
            if (IsDashing) return;

            movementState = MovementState.Idle;
            gravity = Physics.gravity.y;
            verticalVelocity = 0;
        }

        internal void ApplyForce(Vector3 direction, float force)
        {
            if (character.IsPerformingAction) return;
            if (IsDashing) return;

            controller.Move(direction * (force * Time.deltaTime));
        }

        #endregion

        public void EnableCanRotate()
        {
            character.canRotate = true;
        }

        public void DisableCanRotate()
        {
            character.canRotate = false;
        }

        private void OnDrawGizmosSelected()
        {
            // Ground Detection Zone
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + new Vector3(0, -groundOffset, 0), groundCheckRadius);

            // Jump Height Distance
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, jumpHeight, 0));
        }

    }
}
