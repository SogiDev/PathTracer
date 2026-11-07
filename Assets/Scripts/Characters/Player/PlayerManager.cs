using UnityEngine;

namespace DS
{

    [RequireComponent (typeof(PlayerLocomotionManager))]
    [RequireComponent (typeof(PlayerAnimationManager))]
    [RequireComponent (typeof(PlayerCombatManager))]
    [RequireComponent (typeof(Animator))]
    [RequireComponent(typeof(InteractionSystem))]
    public class PlayerManager : CharacterManager
    {
        public static PlayerManager Instance {  get; private set; }
        public GameData playerData;
        internal PlayerLocomotionManager LocomotionManager { get; private set; }
        internal PlayerAnimationManager AnimationManager { get; private set; }
        internal PlayerCombatManager CombatManager { get; private set; }
        internal InteractionSystem InteractionSystem { get; private set; }

        [SerializeField] internal PlayerInputManager inputManager;
        [SerializeField] internal PlayerCamera camera;

        public bool isFiring;
        public bool isInteracting;
        public bool canInteract;

        

        protected override void Awake()
        {
            base.Awake();

            InteractionSystem = GetComponent<InteractionSystem>();
            LocomotionManager = GetComponent<PlayerLocomotionManager>();
            AnimationManager = GetComponent<PlayerAnimationManager>();
            CombatManager = GetComponent<PlayerCombatManager>();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Start()
        {
            if (PlayerInputManager.Instance != null)
            {
                PlayerInputManager.Instance.player = this;
                inputManager = PlayerInputManager.Instance;
            }

            if (PlayerCamera.Instance != null)
            {
                PlayerCamera.Instance.player = this;
                camera = PlayerCamera.Instance;
            }

            if (GameObject.FindWithTag("Spawnpoint"))
            {
                LocomotionManager.Teleport(GameObject.FindWithTag("Spawnpoint").transform.position);
            }


            base.Start();
            inputManager = PlayerInputManager.Instance;
        }
        

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();

            inputManager.HandleAllInputs();
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();
            camera.HandleAllCameraActions();
        }

    }
}