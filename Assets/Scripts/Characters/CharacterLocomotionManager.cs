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
        Falling
    }

    [RequireComponent(typeof(CharacterController))]
    public class CharacterLocomotionManager : MonoBehaviour
    {

        private CharacterManager character;
        private CharacterController characterController;
        public MovementState movementState { get; private set; } = MovementState.Idle;
        [SerializeField] protected float mass = 1.0f;

        [Header("Ground Check")]
        [SerializeField] private float groundCheckRadius = 0.1f;
        [SerializeField] protected float groundedYVelocity = -20f; // FORCE CHARACTER IS STICKING TO GROUND
        [SerializeField] protected float groundOffset = 0.1f;
        [SerializeField] internal LayerMask groundLayer; // World Utility Manager
        
        [Header("Jump Check")]
        [SerializeField] protected Vector3 yVelocity; // FORCE OF CUSTOM GRAVITY
        [SerializeField] protected float fallStartYVelocity = -5f; // FORCE TO BEGIN FALLING
        [SerializeField] protected float jumpForwardSpeed = 5f; // Speed of Jumping Forward
        [SerializeField] protected float fallForwardSpeed = 5f; // Speed of Falling Forward
        [SerializeField] protected float jumpHeight = 1.5f; // Height of Jump

        protected bool fallingVelocitySet = false;
        protected float inAirTimer = 0;

        [Header("States")]
        public bool IsGrounded { get; private set; }


        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
            characterController = GetComponent<CharacterController>();
            IsGrounded = true;
        }

        protected virtual void Start()
        {

        }

        protected virtual void Update()
        {
            HandleGroundCheck();
            HandleFreeFall();
        }

        protected void HandleGroundCheck()
        {

            // Landing

            // Check if Ground is approaching
            if (Physics.SphereCast(transform.position, groundCheckRadius, -transform.up, out var hit, 3f))
            {
                if (IsGrounded) return;
                if (movementState == MovementState.Jumping) return;

                // Slow Down Player To load Correctly
                yVelocity.y = Physics.gravity.y * Time.deltaTime;
            }

            //IsGrounded = Physics.CheckSphere(character.transform.position, groundCheckRadius,  groundLayer);
            IsGrounded = Physics.CheckSphere(character.transform.position - new Vector3(0, -2f, 0), groundCheckRadius, groundLayer);
        }
        
        
        protected void HandleSprinting()
        {
            if (character.IsPerformingAction)
            {
                movementState = MovementState.Sprinting;
            }
        }
        protected void HandleCrouch()
        {
            if (movementState == MovementState.Crouching)
            {
                // Handle Crouch Logic
            }
        }
        internal void PerformJump()
        {
            // Check if already jumping
            if (movementState == MovementState.Jumping) return;
            if (!IsGrounded) return;
            movementState = MovementState.Jumping;

            // Play Jump Animation

            // Calculate Jump Velocity
            Vector3 jumpDirection = transform.forward;
            switch (movementState)
            {
                case MovementState.Sprinting:
                    jumpDirection *= 1;
                    break;
                case MovementState.Running:
                    jumpDirection *= 0.5f;
                    break;
                default:
                    jumpDirection *= 0.25f;
                    break;
            }

            yVelocity.y = Mathf.Sqrt(2 * 9.81f * 1.5f); // Jump Height of 1.5 meters

            // Apply Jump Forward Speed
            character.characterController.Move(jumpDirection * (jumpForwardSpeed * Time.deltaTime));
        }
        protected void HandleFreeFall()
        {
            if (IsGrounded)
            {
                if (yVelocity.y < 0)
                {
                    inAirTimer = 0;
                    fallingVelocitySet = false;
                    yVelocity.y = 0;
                }
            }
            else
            {
                if (movementState == MovementState.Falling && !fallingVelocitySet)
                {
                    fallingVelocitySet = true;
                    yVelocity.y = fallStartYVelocity;
                }
                inAirTimer += Time.deltaTime;
                character.animator.SetFloat(Animator.StringToHash("InAirTimer"), inAirTimer);
                yVelocity.y += Physics.gravity.y * Time.deltaTime;
            }
            character.characterController.Move(yVelocity * Time.deltaTime);
        }
        protected void HandleFreeFallMovement()
        {
            if (IsGrounded) return;

            var moveDirection = (character.transform.forward * yVelocity.z) +
                                (character.transform.right * yVelocity.x);
            moveDirection.y = 0;
            
            characterController.Move(fallForwardSpeed * Time.deltaTime * moveDirection);
        }

        // Reference :EP40
        public void EnableCanRotate()
        {
            character.canRotate = true;
        }

        public void DisableCanRotate()
        {
            character.canRotate = false;
        }



    }
}