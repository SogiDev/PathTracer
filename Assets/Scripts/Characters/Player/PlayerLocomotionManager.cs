using UnityEngine;
namespace DS
{
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerLocomotionManager : CharacterLocomotionManager
    {

        private PlayerManager player;
        [SerializeField] internal PlayerInputManager inputManager;
        private CapsuleCollider capsuleCollider;
        private CharacterController characterController;


        [Header("Movement Settings")]
        public Vector3 playerVelocity; // Movement
        public float crouchSpeed = 0.5f, walkSpeed = 1.0f, runSpeed = 5f, sprintSpeed = 7f;
        public float rotationSpeed = 15f, speedChangeRate = 5f;
        public float sprintStaminaCost = 1;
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
            capsuleCollider = GetComponent<CapsuleCollider>();
            characterController = GetComponent<CharacterController>();

            if (inputManager == null)
            {
                inputManager = PlayerInputManager.Instance;
            }

            // Collider
            defaultCenter = characterController.center;
            defaultHeight = characterController.height;

            gameObject.transform.SetParent(null, false);

        }

        protected override void Start()
        {
            if (PlayerCamera.Instance != null)
            {
                targetObject = PlayerCamera.Instance.transform;
            }

            // Captured here rather than in Awake: Start is what settles which transform
            // targetObject actually points at, so Awake was either reading a null field
            // or caching the offset of a transform it was about to replace.
            if (targetObject != null)
            {
                defaultCameraPos = targetObject.localPosition;
            }
            else
            {
                Debug.LogError(
                    "No camera transform available - crouch camera offset disabled",
                    gameObject);
            }

            if (inputManager == null)
            {
                inputManager = FindAnyObjectByType<PlayerInputManager>();
            }
            base.Start();
        }

        protected override void Update()
        {
            base.Update();

            GetMovementInput();
            HandleInteract();

            if (player.canMove) { GroundMovement(); }
            if (player.canRotate) { HandleRotation(); }

            HandleFreeFallMovement();
        }

        #region Movement

        private void GetMovementInput()
        {
            verticalMovement = PlayerInputManager.Instance.verticalInput;
            horizontalMovement = PlayerInputManager.Instance.horizontalInput;
            moveAmount = PlayerInputManager.Instance.moveAmount;
            // Clamp Movement For Animations

        }

        private void GroundMovement()
        {
            // Handle Hiding Spot
            

            if (movementState == MovementState.Crouching)
            {

                // Controller Adjustments
                characterController.center = new Vector3(0, defaultCenter.y / 2, 0);
                characterController.height = defaultHeight / 2;

                // Capsule adjustments
                capsuleCollider.center = new Vector3(0, defaultCenter.y / 2, 0);
                capsuleCollider.height = defaultHeight / 2;

                // Camera
                if (targetObject != null)
                {
                    targetObject.localPosition = new Vector3(0, defaultCameraPos.y / 2, 0);
                }
                //animatorManager.PlayTargetAnimation("Crouch Idle", false);
            }
            else
            {
                // Controller Adjustments
                characterController.center = defaultCenter;
                characterController.height = defaultHeight;
                // Capsule Adjustments
                capsuleCollider.center = defaultCenter;
                capsuleCollider.height = defaultCenter.y * 2;
                // Camera
                if (targetObject != null)
                {
                    targetObject.localPosition = defaultCameraPos;
                }
            }

            // Handle Movement
            var moveDirection = (player.camera.transform.forward * inputManager.verticalInput) +
                                (player.camera.transform.right * inputManager.horizontalInput);
            // moveDirection = cameraObject.transform.TransformDirection(moveDirection);
            moveDirection.Normalize();
            moveDirection.y = 0;

            // Speed Calculation
            var speed = 
                movementState == MovementState.Sprinting ? sprintSpeed
                : moveAmount > 0.5f ? runSpeed
                : movementState == MovementState.Crouching ? crouchSpeed
                : walkSpeed;

            speed = Mathf.Lerp(playerVelocity.magnitude, speed * moveAmount, Time.deltaTime * speedChangeRate);


            playerVelocity = speed * Time.deltaTime * moveDirection;
            characterController.Move(playerVelocity);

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

        #endregion

        #region Interact

        private void HandleInteract()
        {
            var heightOffset = characterController.center * 1.8f;
            Ray r = new(transform.position + heightOffset, transform.forward);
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