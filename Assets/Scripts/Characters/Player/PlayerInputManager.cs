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
        public Camera camera;
        private PlayerControls playerControls;
        // Non-player listeners (e.g. VFX preview scenes) that need input while no PlayerManager exists
        private int inputRequests;


        [Header("Mouse Aim")]
        [Tooltip("Layers the cursor can point at (used to place abilities). The player is always skipped.")]
        [SerializeField] private LayerMask mouseAimLayers = Physics.DefaultRaycastLayers;
        [Tooltip("How far from the camera the cursor can point.")]
        [SerializeField] private float mouseAimDistance = 200f;
        public Vector2 MouseScreenPosition { get; private set; }
        public Vector3 MousePosition { get; private set; }
        /// <summary>Why the last GetMouseWorldPosition returned what it did (temporary diagnostic).</summary>
        public string LastAimDebug { get; private set; }

        public GameObject mouseObject;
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
        public bool attackPressed, interactPressed;
        public bool previousWeaponInput, nextWeaponInput, dropInput;
        public bool ability1Input, ability2Input, ability3Input, ability4Input;

        [Header("Player UI Input")]
        public bool pauseInput;
        public bool worldPauseInput, screenPauseInput;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                transform.SetParent(null, true);
                transform.position = Vector3.zero;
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

            mouseObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mouseObject.transform.SetParent(transform);
            // The marker must never be hit by its own aim ray, or the point drifts toward the camera each frame.
            var markerCollider = mouseObject.GetComponent<Collider>();
            if (markerCollider != null) Destroy(markerCollider);

            SetInputEnabled(ShouldReceiveInput);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.activeSceneChanged -= OnSceneChanged;
                Instance = null;
            }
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
        private void OnSceneChanged(Scene oldScene, Scene newScene)
        {
            player = FindAnyObjectByType<PlayerManager>();
            if (player != null)
            {
                player.inputManager = this;
                player.GetComponent<PlayerLocomotionManager>().inputManager = this;
            }

            SetInputEnabled(ShouldReceiveInput);
        }
        
        #region Global Input Handling
        private bool ShouldReceiveInput => player != null || inputRequests > 0;

        /// <summary>
        /// Keeps the controls enabled even when the scene has no PlayerManager.
        /// Pair every call with <see cref="ReleaseInput"/>.
        /// </summary>
        public void RequestInput()
        {
            inputRequests++;
            SetInputEnabled(true);
        }

        public void ReleaseInput()
        {
            inputRequests = Mathf.Max(0, inputRequests - 1);
            SetInputEnabled(ShouldReceiveInput);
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

        #endregion

        #region Input Mapping
        private void OnEnable()
        {
            if (playerControls == null)
            {
                playerControls = new PlayerControls();
                TogglePlayerMap(true, true);
            }

            playerControls.Enable();
        }

        internal void TogglePlayerMap(bool set, bool value = true)
        {
            if (set)
            {
                if (value) { playerControls.Player.Enable(); }
                else { playerControls.Player.Disable(); return; }
            }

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
            playerControls.Player.Ability1.performed += context => ability1Input = true;
            playerControls.Player.Ability2.performed += context => ability2Input = true;
            playerControls.Player.Ability3.performed += context => ability3Input = true;
            playerControls.Player.Ability4.performed += context => ability4Input = true;

            // UI Inputs
            playerControls.Player.Pause1.performed += context => worldPauseInput = true;
            playerControls.Player.Pause2.performed += context => screenPauseInput = true;
        }
        internal void EnableFlightMap()
        {
            // playerControls.Flight.Enable();
        }

        internal void ToggleUIMap(bool set, bool value = true)
        {
            if (set)
            {
                if (value) { playerControls.UI.Enable(); }
                else { playerControls.UI.Disable(); return; }
            }
        }
        private void OnDisable()
        {
            playerControls?.Disable();
        }
        #endregion
        public void HandleAllInputs()
        {
            if (player == null)
            {
                player = FindAnyObjectByType<PlayerManager>();
            }

            if (Mouse.current != null) MouseScreenPosition = Mouse.current.position.ReadValue();

            HandleMovementInput();
            HandleCameraInput();
            HandlePauseInput();
            HandleJumpInput();
            HandleDashInput();
            HandleInteractInput();
            HandleWeaponSwitchInput();
            HandleFlightInput();
            HandleDropInput();
            HandleAbilityInput();

            MousePosition = GetMouseWorldPosition();

            if (player == null)
            {
                return;
            }

            player.isFiring = attackInput;
            player.isInteracting = interactInput;
        }
        private void HandleCameraInput()
        {
            cameraVerticalInput = cameraInput.y;
            cameraHorizontalInput = cameraInput.x;
        }
        public Vector3 GetMouseWorldPosition()
        {
            // Find a camera to cast from.
            if (camera == null && PlayerCamera.Instance != null) { camera = PlayerCamera.Instance.cameraObject; }
            if (camera == null) { camera = Camera.main; }
            if (camera == null)
            {
                Debug.LogWarning("No Player Camera", gameObject);
                return MousePosition;
            }

            // Read the pointer fresh (abilities call this between input updates). A locked cursor (first person)
            // reports a stale position, so aim through the middle of the screen instead.
            var screenPoint = Cursor.lockState == CursorLockMode.Locked
                ? new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)
                : Mouse.current != null ? Mouse.current.position.ReadValue() : MouseScreenPosition;
            MouseScreenPosition = screenPoint;

            // The world point is where the camera's ray through the cursor meets the world,
            Ray cameraRay = camera.ScreenPointToRay(screenPoint);
            var feet = player != null ? player.transform.position : camera.transform.position;

            Vector3 point = Vector3.zero;
            if (Physics.Raycast(cameraRay, out var hitInfo, mouseAimDistance, mouseAimLayers, QueryTriggerInteraction.Ignore))
            {
                point = hitInfo.point;
                MousePosition = point;
            }
            else
            {
                // Pointing at nothing: use where the ray crosses the ground plane at the player's feet,
                // otherwise the farthest point along the ray flattened onto that plane.
                var ground = new Plane(Vector3.up, feet);
                if (ground.Raycast(cameraRay, out var distance) && distance <= mouseAimDistance)
                {
                    point = cameraRay.GetPoint(distance);
                }
                else
                {
                    point = cameraRay.GetPoint(mouseAimDistance);
                    point.y = feet.y;
                }
            }

            if (mouseObject != null)
            {
                mouseObject.transform.position = point;
            }

            return point;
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
                combat.WeaponHolder.DropCurrent();
            }
        }

        private void HandleAbilityInput()
        {
            if (player == null)
            {
                ability1Input = ability2Input = ability3Input = ability4Input = false;
                return;
            }

            if (ability1Input) {
                ability1Input = false;
                player.combatManager.UseAbility(0);
            }
            else if (ability2Input) { 
                ability2Input = false;
                player.combatManager.UseAbility(1);
            }
            else if (ability3Input) { 
                ability3Input = false;
                player.combatManager.UseAbility(2);
            }
            else if (ability4Input) { 
                ability4Input = false;
                player.combatManager.UseAbility(3);
            }
        }

        #endregion

        #region UI Input Handlers

        private void HandlePauseInput()
        {
            if (PlayerUI.Instance == null) { Debug.LogWarning("No PlayerUI Detected for Input", gameObject); return; }
            var ui = PlayerUI.Instance;

            if (worldPauseInput)
            {
                worldPauseInput = false;
                ui.ToggleWorldUI();
            }

            if (screenPauseInput)
            {
                screenPauseInput = false;
                ui.ToggleScreenUI();
            }
        }
        #endregion
    }
}