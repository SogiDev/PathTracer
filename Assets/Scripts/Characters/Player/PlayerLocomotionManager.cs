using UnityEngine;
namespace DS
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotionManager : CharacterLocomotionManager
    {

        private PlayerManager player;
        [SerializeField] internal PlayerInputManager inputManager;


        [Header("Movement Settings")]
        public Vector3 playerVelocity; // Movement
        public float crouchSpeed = 0.5f, walkSpeed = 1.0f, runSpeed = 5f, sprintSpeed = 7f;
        public float rotationSpeed = 15f, speedChangeRate = 5f;
        [Tooltip("Stamina spent per second while sprinting.")]
        public float sprintStaminaCost = 15f;
        [Tooltip("After running out, stamina needed before sprinting works again.")]
        public float sprintRestartStamina = 20f;
        private bool sprintExhausted;
        [HideInInspector] public float verticalMovement, horizontalMovement, moveAmount;


        [Header("Crouch")]
        private Vector3 defaultCenter; // Center is Half Height
        private float defaultHeight = 2;
        private Vector3 defaultCameraPos;

        [Header("Interaction Flags")]
        [SerializeField] private Transform targetObject;
        public LayerMask interactLayer;
        public float interactRange = 1.5f;

        protected override void Awake()
        {
            base.Awake();
            player = GetComponent<PlayerManager>();

            // Remember the standing capsule so crouching can shrink and restore it
            defaultCenter = new Vector3 (0, 1, 0);
            defaultHeight = 2;

            if (inputManager == null)
            {
                inputManager = PlayerInputManager.Instance;
            }

            gameObject.transform.SetParent(null, false);

        }

        protected override void Start()
        {
            if (PlayerCamera.Instance != null)
            {
                targetObject = PlayerCamera.Instance.transform;
            }

            if (targetObject != null)
            {
                defaultCameraPos = targetObject.localPosition;
            }

            if (inputManager == null)
            {
                inputManager = FindAnyObjectByType<PlayerInputManager>();
            }
            base.Start();
        }

        // CharacterController is kinematic, so it is driven from Update (not FixedUpdate)
        protected override void Update()
        {
            base.Update(); // Ground detection

            GetMovementInput();
            HandleSprintInput(); // After ground detection, which resets the movement state
            HandleInteract();
            HandleCrouchCapsule();

            if (player.canMove) { GroundMovement(); }
            else { playerVelocity = Vector3.zero; }
            if (player.canRotate) { HandleRotation(); }

            // Gravity, jump and dash are layered on top of the horizontal velocity here
            ApplyMovement(playerVelocity);
        }

        #region Movement

        private void GetMovementInput()
        {
            verticalMovement = PlayerInputManager.Instance.verticalInput;
            horizontalMovement = PlayerInputManager.Instance.horizontalInput;
            moveAmount = PlayerInputManager.Instance.moveAmount;
            // Clamp Movement For Animations

        }

        // Sprints while the button is held, draining stamina
        private void HandleSprintInput()
        {
            var stamina = player.Stamina;

            // Without this gap, holding sprint on an empty bar would stutter on every point regained
            if (stamina.IsEmpty) sprintExhausted = true;
            else if (stamina.Current >= sprintRestartStamina) sprintExhausted = false;

            bool wantsSprint = inputManager.sprintInput && moveAmount > 0f && player.canMove && IsGrounded && !IsDashing;
            if (!wantsSprint || sprintExhausted) return;

            HandleSprinting();
            if (movementState == MovementState.Sprinting)
            {
                stamina.Reduce(sprintStaminaCost * Time.deltaTime);
            }
        }

        private void HandleCrouchCapsule()
        {
            if (movementState == MovementState.Crouching)
            {
                // Halve the capsule, keeping its feet where they were
                controller.height = defaultHeight / 2;
                controller.center = new Vector3(defaultCenter.x, defaultCenter.y - defaultHeight / 4, defaultCenter.z);

                // Camera
                if (targetObject != null)
                {
                    targetObject.localPosition = new Vector3(0, defaultCameraPos.y / 2, 0);
                }
                //animatorManager.PlayTargetAnimation("Crouch Idle", false);
            }
            else
            {
                // Capsule Adjustments
                controller.center = defaultCenter;
                controller.height = defaultHeight;

                // Camera
                if (targetObject != null)
                {
                    targetObject.localPosition = defaultCameraPos;
                }
            }
        }

        private void GroundMovement()
        {
            // Handle Movement
            var moveDirection = (player.camera.transform.forward * inputManager.verticalInput) +
                                (player.camera.transform.right * inputManager.horizontalInput);
            /*
            var moveDirection = (player.camera.transform.forward) +
                                (player.camera.transform.right);
            */
            moveDirection.Normalize();
            moveDirection.y = 0;

            // Speed Calculation
            var speed = 
                movementState == MovementState.Sprinting ? sprintSpeed
                : moveAmount > 0.5f ? runSpeed
                : movementState == MovementState.Crouching ? crouchSpeed
                : walkSpeed;

            speed = Mathf.Lerp(playerVelocity.magnitude, speed * moveAmount, Time.deltaTime * speedChangeRate);


            playerVelocity = speed * moveDirection; // Horizontal only; ApplyMovement adds gravity/jump/dash
        }

        private void HandleRotation()
        {
            if (!player.canRotate) return;

            var targetDirection = (PlayerCamera.Instance.cameraObject.transform.forward * inputManager.verticalInput) +
                                  (PlayerCamera.Instance.cameraObject.transform.right * inputManager.horizontalInput);
            targetDirection.Normalize();
            targetDirection.y = 0;

            if (targetDirection == Vector3.zero)
            {
                targetDirection = transform.forward;
            }

            var targetRotation = Quaternion.LookRotation(targetDirection);
            var playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            transform.rotation = playerRotation;
        }

        public void PerformJump()
        {
            HandleJump();
        }

        /// <summary>Dashes along the current move input, or forward when standing still.</summary>
        public void PerformDash()
        {
            var direction = playerVelocity.sqrMagnitude > 0.0001f ? playerVelocity : transform.forward;
            HandleDash(direction);
        }

        #endregion

        #region Interact

        private void HandleInteract()
        {
            Ray r = new(transform.position, transform.forward);
            player.canInteract = Physics.Raycast(r, out var hitInfo, interactRange);
            if (player.isInteracting)
            {
                if (!player.canInteract) return;

                var obj = hitInfo.collider.gameObject;

                // Interact With Object
            }
        }

        #endregion

    }
}