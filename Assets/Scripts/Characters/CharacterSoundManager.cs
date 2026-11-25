using UnityEngine;

namespace DS
{

    [RequireComponent(typeof(AudioSource))]
    public class CharacterSoundManager : MonoBehaviour
    {
        [SerializeField] protected AudioSource source;

        [SerializeField] protected AudioClip attackSound;
        public AudioClip AttackSound => attackSound;
        [SerializeField] protected AudioClip hitSound;
        public AudioClip HitSound => hitSound;
        [SerializeField] protected AudioClip landingSound;
        public AudioClip LandingSound => landingSound;

        [Header("Footstep Audio")]
        [SerializeField] private AudioSource footstepAudioSource;
        [SerializeField] private AudioClip[] walkFootstepClips;
        [SerializeField] private AudioClip[] sprintFootstepClips;
        [SerializeField] private float stepDistance = 2f;

        protected virtual void Awake()
        {
            source = GetComponent<AudioSource>();
        }

        protected virtual void Start()
        {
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
        }

        // Update is called once per frame
        protected virtual void Update()
        {

        }

        /*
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
        */
        /*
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
        */
        public void PlaySound(AudioClip clip)
        {
            return;
            if (source == null) { Debug.LogError("No AudioSource found", gameObject); }
            if (clip == null) { Debug.LogError("No Clip Detected", gameObject); }

            if (source.isPlaying) { source.Stop(); }

            source.volume = AudioManager.Instance.GameplayVolume;
            source.PlayOneShot(clip);
        }

    }
}