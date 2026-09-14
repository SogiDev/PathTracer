using UnityEngine;

namespace DS
{
    [RequireComponent(typeof(AudioSource))]
    public class AudibleObject : MonoBehaviour
    {

        public enum AudioType
        {
            NONE = 0,
            MUSIC,
            SFX,
        }

        internal AudioSource source;

        public AudioType type;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            if (source.clip == null) { Debug.LogWarning("No Audio Clip", gameObject); }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (source.isPlaying) { return; }
                source.Play();    
            }
        }
        private void OnCollisionEnter(Collision other)
        {
            if (other.collider.CompareTag("Player"))
            {
                if (source.isPlaying) { return; }
                source.Play();    
            }
        }

    }
}