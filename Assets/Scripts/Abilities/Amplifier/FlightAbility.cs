using UnityEngine;

namespace DS {
    /// <summary>
    /// Ability applied to the character: it flies for as long as this component is on it.
    /// Added by CharacterLocomotionManager.EnableFlight and removed on landing, both through the character's CharacterAbilityManager.
    /// </summary>
    public class FlightAbility : Ability
    {
        public float flySpeed = 15f; // Speed at which the character flies

        [SerializeField] private CharacterLocomotionManager locomotionManager;
        [SerializeField] private CharacterAnimationManager animationManager;
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private Transform cameraTransform;

        protected override void Awake()
        {
            if (locomotionManager == null) { locomotionManager = GetComponent<CharacterLocomotionManager>(); }
            if (animationManager == null) { animationManager = GetComponent<CharacterAnimationManager>(); }
            base.Awake(); // The FlightAbility asset is found by AbilityManager
        }

        protected override void Start()
        {
            base.Start();
            if (inputManager == null) inputManager = PlayerInputManager.Instance;
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }
        protected override void Update()
        {
            locomotionManager.ApplyForce(CameraToForward(), flySpeed);
        }

        Vector3 CameraToForward()
        {
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;
            Vector3 moveDirection = Vector3.zero;

            if (inputManager.verticalInput > 0) { moveDirection += cameraForward; }
            if (inputManager.verticalInput < 0) { moveDirection -= cameraForward; }
            if (inputManager.horizontalInput > 0) { moveDirection += cameraRight; }
            if (inputManager.horizontalInput < 0) { moveDirection -= cameraRight; }

            return moveDirection;

        }

        protected override void OnEnable()
        {
            base.OnEnable();
            IsActive = true;
            locomotionManager.EnableFlight();
            animationManager.SetActiveLayer("Flight Layer", true);
            animationManager.SetActiveLayer("Base Layer", false);
            if (TryGetComponent<Animator>(out var animator)) { animator.SetBool(Animator.StringToHash("IsFlying"), true); }
            character.canMove = false;
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            IsActive = false;
            // Null when the whole character is being unloaded
            if (locomotionManager != null) locomotionManager.DisableFlight();
            if (animationManager != null)
            {
                animationManager.SetActiveLayer("Flight Layer", false);
                animationManager.SetActiveLayer("Base Layer", true);
            }
            if (TryGetComponent<Animator>(out var animator)) { animator.SetBool(Animator.StringToHash("IsFlying"), false); } 
            if (character != null) character.canMove = true;
        }

    }
}