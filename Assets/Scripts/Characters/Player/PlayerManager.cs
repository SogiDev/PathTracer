using UnityEngine;

namespace DS
{

    [RequireComponent (typeof(PlayerLocomotionManager))]
    [RequireComponent (typeof(PlayerAnimationManager))]
    [RequireComponent (typeof(PlayerCombatManager))]
    [RequireComponent (typeof(CharacterController))]
    [RequireComponent (typeof(Animator))]
    [RequireComponent(typeof(InteractionSystem))]
    public class PlayerManager : CharacterManager
    {
        public static PlayerManager Instance {  get; private set; }
        public GameData playerData;
        new internal PlayerLocomotionManager locomotionManager { get; private set; }
        new internal PlayerAnimationManager animationManager { get; private set; }
        new internal PlayerCombatManager combatManager { get; private set; }
        internal InteractionSystem interactionSystem { get; private set; }

        [SerializeField] internal PlayerInputManager inputManager;
        [SerializeField] internal PlayerCamera camera;

        public bool isFiring;
        public bool isInteracting;
        public bool canInteract;

        [Header("Footstep Audio")]
        [SerializeField] private AudioSource footstepAudioSource;
        [SerializeField] private AudioClip[] walkFootstepClips;
        [SerializeField] private AudioClip[] sprintFootstepClips;
        [SerializeField] private float stepDistance = 2f;

        protected override void Awake()
        {
            base.Awake();

            interactionSystem = GetComponent<InteractionSystem>();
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
                transform.position = GameObject.FindWithTag("Spawnpoint").transform.position;
            }


            base.Start();
            inputManager = PlayerInputManager.Instance;

            if (footstepAudioSource == null)
            {
                footstepAudioSource = GetComponent<AudioSource>();
                if (footstepAudioSource == null)
                {
                    footstepAudioSource = gameObject.AddComponent<AudioSource>();
                    footstepAudioSource.playOnAwake = false;
                    footstepAudioSource.spatialBlend = 1f;
                }
            }

            lastFootstepPosition = transform.position;
            inputManager = PlayerInputManager.Instance;
        }
        [SerializeField] private float minMoveAmountForFootsteps = 0.1f;

        private Vector3 lastFootstepPosition;
        private float distanceSinceLastFootstep;
        [SerializeField] private float footstepVolume = 1f;
        [SerializeField] private float sprintStepDistance = 1.4f;

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();

            inputManager.HandleAllInputs();

            HandleFootsteps();
        }

        private void HandleFootsteps()
        {
            if (!IsGrounded || inputManager.moveAmount < minMoveAmountForFootsteps)
            {
                distanceSinceLastFootstep = 0f;
                lastFootstepPosition = transform.position;
                return;
            }

            distanceSinceLastFootstep += Vector3.Distance(transform.position, lastFootstepPosition);
            lastFootstepPosition = transform.position;

            float requiredDistance = MovementState == MovementState.Sprinting ? sprintStepDistance : stepDistance;
            if (distanceSinceLastFootstep < requiredDistance)
            {
                return;
            }

            distanceSinceLastFootstep = 0f;
            PlayFootstep();
        }

        private void PlayFootstep()
        {
            if (footstepAudioSource == null)
            {
                return;
            }

            AudioClip[] clips = MovementState == MovementState.Sprinting ? sprintFootstepClips : walkFootstepClips;
            if (clips == null || clips.Length == 0)
            {
                clips = walkFootstepClips;
            }
            if (clips == null || clips.Length == 0)
            {
                return;
            }

            AudioClip clip = clips[Random.Range(0, clips.Length)];
            footstepAudioSource.pitch = Random.Range(0.9f, 1.1f);
            footstepAudioSource.PlayOneShot(clip, footstepVolume);
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();
            camera.HandleAllCameraActions();

            //animator.SetBool("IsInteracting", isInteracting);
            //isUsingRootMotion = animator.GetBool("IsUsingRootMotion");
            //isJumping = animator.GetBool("IsJumping");
        }

    }
}