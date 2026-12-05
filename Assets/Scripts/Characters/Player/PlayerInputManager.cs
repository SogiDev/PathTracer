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
        // Non-player listeners (e.g. VFX preview scenes) that need input while no PlayerManager exists
        private int inputRequests;

        [Header("Mouse Aim")]
        [Tooltip("Layers the cursor can point at (used to place abilities). The player is always skipped.")]
        [SerializeField] private LayerMask mouseAimLayers = Physics.DefaultRaycastLayers;
        [Tooltip("How far from the camera the cursor can point.")]
        [SerializeField] private float mouseAimDistance = 200f;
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
        public bool attackPressed, interactPressed;
        public bool previousWeaponInput, nextWeaponInput, dropInput;
        public bool ability1Input, ability2Input, ability3Input, ability4Input;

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

        #region Input Mapping
        private void OnEnable()
        {
            if (playerControls == null)
            {
                playerControls = new PlayerControls();
                EnablePlayerMap();
            }

            playerControls.Enable();
        }

        internal void EnablePlayerMap()
        {
            playerControls.Player.Enable();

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
            playerControls.Player.Pause.performed += context => pauseInput = true;
        }
        internal void EnableFlightMap()
        {
            // playerControls.Flight.Enable();
        }

        internal void EnableUIMap()
        {
            playerControls.UI.Enable();
        }
        private void OnDisable()
        {
            playerControls?.Disable();
        }
        #endregion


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
        public void HandleAllInputs()
        {
            if (player == null)
            {
                player = FindAnyObjectByType<PlayerManager>();
            }

            if (Mouse.current != null) MousePosition = Mouse.current.position.ReadValue();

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

        /// <summary>
        /// What the cursor is pointing at: the first collider the ray from the camera through the cursor hits.
        /// The player and triggers are skipped. False when it points at nothing (e.g. the sky).
        /// </summary>
        public bool TryGetMouseHit(out RaycastHit hit)
        {
            hit = default;
            if (!TryGetMouseRay(out var ray)) return false;

            var found = false;
            foreach (var candidate in Physics.RaycastAll(ray, mouseAimDistance, mouseAimLayers, QueryTriggerInteraction.Ignore))
            {
                if (found && candidate.distance >= hit.distance) continue;
                if (player != null && candidate.transform.IsChildOf(player.transform)) continue;

                hit = candidate;
                found = true;
            }
            return found;
        }

        /// <summary>
        /// The point in the world under the cursor. When the cursor points at nothing it is where the cursor ray
        /// crosses the ground plane at the player's feet (or the farthest point along it, flattened onto that plane).
        /// </summary>
        public Vector3 GetMouseWorldPosition()
        {
            if (TryGetMouseHit(out var hit)) return hit.point;

            var feet = player != null ? player.transform.position : Vector3.zero;
            if (!TryGetMouseRay(out var ray)) return feet;

            var ground = new Plane(Vector3.up, feet);
            if (ground.Raycast(ray, out var distance) && distance <= mouseAimDistance) return ray.GetPoint(distance);

            var farthest = ray.GetPoint(mouseAimDistance);
            farthest.y = feet.y;
            return farthest;
        }

        // ScreenToWorldPoint(mouse) can't be used for this: the mouse position's z is 0, which is a distance of 0
        // from the camera, so it always returns a point at the camera itself (behind and above the player).
        // A ray from the camera through the cursor gives the right direction wherever the camera has orbited to.
        private bool TryGetMouseRay(out Ray ray)
        {
            var cam = PlayerCamera.Instance != null ? PlayerCamera.Instance.cameraObject : null;
            if (cam == null) cam = Camera.main;
            if (cam == null)
            {
                Debug.LogWarning("No Player Camera", gameObject);
                ray = default;
                return false;
            }

            ray = cam.ScreenPointToRay(MousePosition);
            return true;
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

            if (pauseInput)
            {
                pauseInput = false;
            }
        }
        #endregion
    }
}