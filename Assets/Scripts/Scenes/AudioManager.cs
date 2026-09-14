using UnityEngine;


namespace DS
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        [Tooltip("Audio list for music track")]
        [SerializeField] private AudioClip[] musicTrack;

    
        [Tooltip("Sound effects used by UI and gameplay")]
        [SerializeField] private AudioClip[] sfxClips;
        [SerializeField] private AudioSource audioSource;

        // Resolved in Awake, not Start: ObjectiveManager and WorldManager call
        // PlayTrack/StopTrack from their own Start, and Start order between objects
        // is not guaranteed.
        private void Awake()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        public void PlayTrack(int track)
        {
            if (audioSource == null) { return; }

            if (musicTrack == null || track < 0 || track >= musicTrack.Length)
            {
                Debug.LogWarning($"No music track at index {track}", gameObject);
                return;
            }

            var clip = musicTrack[track];
            if (clip == null)
            {
                Debug.LogWarning($"Music track {track} has no clip assigned", gameObject);
                return;
            }

            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }

            Debug.Log("Play " + clip.name, gameObject);

            audioSource.clip = clip;
            audioSource.Play();
        }

        public void StopTrack()
        {
            if (audioSource != null) { audioSource.Stop(); }
        }

        public void PlaySFX(int sfx)
        {
            if (audioSource == null || sfxClips == null) { return; }

            if (sfx < 0 || sfx >= sfxClips.Length || sfxClips[sfx] == null)
            {
                return;
            }

            Debug.Log("Play SFX: " + sfxClips[sfx].name, gameObject);

            audioSource.PlayOneShot(sfxClips[sfx]);
        }

    }
}
