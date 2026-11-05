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

        protected virtual void Awake()
        {
            source = GetComponent<AudioSource>();
        }

        protected virtual void Start()
        {

        }

        // Update is called once per frame
        protected virtual void Update()
        {

        }

        public void PlaySound(AudioClip clip)
        {
            if (source == null) { Debug.LogError("No AudioSource found", gameObject); }
            if (clip == null) { Debug.LogError("No Clip Detected", gameObject); }

            if (source.isPlaying) { source.Stop(); }

            source.volume = AudioManager.Instance.GameplayVolume;
            source.PlayOneShot(clip);
        }

    }
}