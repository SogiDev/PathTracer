using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DS
{
    public class PlayerInputManager : MonoBehaviour
    {
        public static PlayerInputManager Instance { get; private set; }

        public PlayerManager player;
        public PlayerUI playerUI;
        private PlayerControls playerControls;
        private bool isUIOpen;

        [Header("Camera Movement Input")]
        [SerializeField] private Vector2 cameraInput;
        public float cameraVerticalInput, cameraHorizontalInput;

        [Header("Player Movement Values")]
        [SerializeField] private Vector2 movementInput;
        public float verticalInput, horizontalInput, moveAmount;

        [Header("Player Action Input")]
        public bool sprintInput;
        public bool jumpInput, 
            attackInput, 
            crouchInput, 
            interactInput, 
            reloadInput, 
            dashInput;

        [Header("Player UI Input")]
        public bool pauseInput;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                transform.SetParent(null, true);
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            SceneManager.activeSceneChanged += OnSceneChanged;

            if (player == null)
            {
                player = FindAnyObjectByType<PlayerManager>();
            }
            if (playerUI == null)
            {
                playerUI = FindAnyObjectByType<PlayerUI>();
            }

            SetInputEnabled(player != null);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.activeSceneChanged -= OnSceneChanged;
                Instance = null;
            }
        }

        private void OnSceneChanged(Scene oldScene, Scene newScene)
        {
            player = FindAnyObjectByType<PlayerManager>();
            if (player != null)
            {
                player.inputManager = this;
                player.GetComponent<PlayerLocomotionManager>().inputManager = this;
            }

            SetInputEnabled(player != null);
        }

        private void OnEnable()
        {
            if (playerControls == null)
            {
                playerControls = new PlayerControls();

                playerControls.Player.Move.performed += context => movementInput = context.ReadValue<Vector2>();
                playerControls.Player.Move.canceled += context => movementInput = Vector2.zero;
                playerControls.Player.Look.performed += context => cameraInput = context.ReadValue<Vector2>();
                playerControls.Player.Look.canceled += context => cameraInput = Vector2.zero;
                playerControls.Player.Jump.performed += context => jumpInput = true;
                playerControls.Player.Dash.performed += context => dashInput = true;

                playerControls.Player.Sprint.performed += context => sprintInput = true;
                playerControls.Player.Sprint.canceled += context => sprintInput = false;
                playerControls.Player.Attack.performed += context => attackInput = true;
                playerControls.Player.Attack.canceled += context => attackInput = false;
                playerControls.Player.Crouch.performed += context => crouchInput = true;
                playerControls.Player.Crouch.canceled += context => crouchInput = false;
                playerControls.Player.Interact.performed += context => interactInput = true;
                playerControls.Player.Interact.canceled += context => interactInput = false;

                // UI Inputs
                playerControls.Player.Pause.performed += context => pauseInput = true;

            }

            playerControls.Enable();
        }

        private void OnDisable()
        {
            playerControls?.Disable();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!enabled || playerControls == null)
            {
                return;
            }

            if (hasFocus)
            {
                playerControls.Enable();
            }
            else
            {
                playerControls.Disable();
            }
        }

        /// <summary>
        /// Copies the current input state into the player and locomotion systems.
        /// </summary>
        public void HandleAllInputs()
        {
            if (player == null)
            {
                player = FindAnyObjectByType<PlayerManager>();
            }

            HandleMovementInput();
            HandleCameraInput();
            HandlePauseInput();
            HandleJumpInput();
            HandleDashInput();
            HandleInteractInput();

            if (player == null)
            {
                return;
            }

            player.isFiring = attackInput;
            player.isInteracting = interactInput;
        }

        private void SetInputEnabled(bool shouldEnable)
        {
            if (shouldEnable)
            {
                enabled = true;
                playerControls?.Enable();
            }
            else
            {
                playerControls?.Disable();
            }
        }

        private void HandleMovementInput()
        {
            verticalInput = movementInput.y;
            horizontalInput = movementInput.x;
            moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
        }

        private void HandleCameraInput()
        {
            cameraVerticalInput = cameraInput.y;
            cameraHorizontalInput = cameraInput.x;
        }

        private void HandleJumpInput()
        {
            if (jumpInput)
            {
                jumpInput = false;
                if (player == null) { player = FindAnyObjectByType<PlayerManager>(); }
                player.LocomotionManager.PerformJump();
            }
        }

        private void HandleDashInput()
        {
            if (dashInput)
            {
                dashInput = false;
                if (player == null) { player = FindAnyObjectByType<PlayerManager>(); }
                if (player != null) { player.LocomotionManager.PerformDash(); }
            }
        }

        private void HandlePauseInput()
        {

            if (pauseInput)
            {
                pauseInput = false;
            }
        }

        private void HandleInteractInput()
        {
            if (interactInput)
            {
                //playerUI.dialogueUI.GetComponent<QuestioningUI>().StartConversation();
            }
        }
    }
}