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
        public Vector3 MousePosition { get; private set; }

        [Header("Camera Movement Input")]
        public Vector2 cameraInput { get; private set; }
        public float cameraVerticalInput, cameraHorizontalInput;

        [Header("Player Movement Values")]
        public Vector2 movementInput {get; private set; }
        public float verticalInput, horizontalInput, moveAmount;
        public bool sprintInput, jumpInput, dashInput, flightInput, crouchInput;

        [Header("Player Action Input")]

        public bool attackInput;
        public bool interactInput;
        public bool reloadInput;
        // One-shot presses, consumed by their handlers (interactInput above stays "held" for locomotion)
        public bool attackPressed, interactPressed, previousWeaponInput, nextWeaponInput, dropInput;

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
                Debug.LogWarning("No Player Found", gameObject);
                player = FindAnyObjectByType<PlayerManager>();
            }
            if (playerUI == null)
            {
                Debug.LogWarning("No PlayerUI Found", gameObject);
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

                // Movement Inputs
                playerControls.Player.Jump.performed += context => jumpInput = true;
                playerControls.Player.Dash.performed += context => dashInput = true;
                playerControls.Player.Sprint.performed += context => sprintInput = true;
                playerControls.Player.Sprint.canceled += context => sprintInput = false;
                playerControls.Player.Crouch.performed += context => crouchInput = true;
                playerControls.Player.Crouch.canceled += context => crouchInput = false;
                playerControls.Player.Flight.performed += context => flightInput = true;
                playerControls.Player.Flight.canceled += context => flightInput = false;


                // Action Inputs
                playerControls.Player.Attack.performed += context => { attackInput = true; attackPressed = true; };
                playerControls.Player.Attack.canceled += context => attackInput = false;
                playerControls.Player.Interact.performed += context => { interactInput = true; interactPressed = true; };
                playerControls.Player.Interact.canceled += context => interactInput = false;
                playerControls.Player.Previous.performed += context => previousWeaponInput = true;
                playerControls.Player.Next.performed += context => nextWeaponInput = true;
                playerControls.Player.Drop.performed += context => dropInput = true;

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

            MousePosition = Mouse.current.position.ReadValue();

            HandleMovementInput();
            HandleCameraInput();
            HandlePauseInput();
            HandleJumpInput();
            HandleDashInput();
            HandleInteractInput();
            HandleWeaponSwitchInput();
            HandleFlightInput();
            HandleDropInput();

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


        private void HandleCameraInput()
        {
            cameraVerticalInput = cameraInput.y;
            cameraHorizontalInput = cameraInput.x;
        }
        
        #region Movement Input Handlers
        private void HandleMovementInput()
        {
            verticalInput = movementInput.y;
            horizontalInput = movementInput.x;
            moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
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

        private void HandleFlightInput()
        {
            if (flightInput)
            {
                flightInput = false;
                if (player == null) { player = FindAnyObjectByType<PlayerManager>(); }
                if (player != null)
                {
                    if (player.MovementState != MovementState.Flying)
                    {
                        player.LocomotionManager.EnableFlight();
                    }
                    else
                    {
                        player.LocomotionManager.DisableFlight();
                    }
                }
            }
        }
        #endregion

        #region Action Input Handlers
        private void HandleInteractInput()
        {
            if (interactPressed)
            {
                interactPressed = false;
                //playerUI.dialogueUI.GetComponent<QuestioningUI>().StartConversation();
                if (player != null) { player.InteractionSystem.TryInteract(); }
            }
        }

        private void HandleWeaponSwitchInput()
        {
            var previous = previousWeaponInput;
            var next = nextWeaponInput;
            previousWeaponInput = false;
            nextWeaponInput = false;

            if (player == null) return;

            var holder = player.CombatManager.WeaponHolder;
            if (holder == null) return;

            if (previous) { holder.EquipPrevious(); }
            else if (next) { holder.EquipNext(); }
        }

        private void HandleDropInput()
        {
            if (!dropInput) return;
            if (player == null) return;

            if (player.IsHoldingWeapon)
            {
                var combat = player.GetComponent<CharacterCombatManager>();
                //
            }
        }

        #endregion

        private void HandlePauseInput()
        {

            if (pauseInput)
            {
                pauseInput = false;
            }
        }
    }
}