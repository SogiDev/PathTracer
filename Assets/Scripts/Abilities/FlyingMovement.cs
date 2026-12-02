using UnityEngine;

namespace DS {
    public class FlyingMovement : Ability
    {
        private const string AbilityPath = "Ability/FlightAbility";
        public float flySpeed = 15f; // Speed at which the character flies
        
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private Transform cameraTransform;

        protected override void Awake()
        {
            base.Awake();
            if (ability == null) ability = Resources.Load<AbilityObject>(AbilityPath);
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
            locomotionManager.EnableFlight();
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            locomotionManager.DisableFlight();
        }

    }
}