using UnityEngine;

namespace DS
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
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
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        #region Audio Values
        // Master Volume
        private float masterVolume;
        public float MasterVolume
        {
            get => masterVolume;
            set
            {
                if (masterVolume != value)
                {
                    masterVolume = value;
                    PlayerPrefs.SetFloat("MasterVolume", masterVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsMasterVolumeEnabled => PlayerPrefs.GetInt("MasterVolumeEnabled", 1) == 1;

        // Music Volume
        private float musicVolume;
        public float MusicVolume
        {
            get => musicVolume * masterVolume;
            set
            {
                if (musicVolume != value)
                {
                    musicVolume = value;
                    PlayerPrefs.SetFloat("MusicVolume", musicVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsMusicVolumeEnabled => PlayerPrefs.GetInt("MusicVolumeEnabled", 1) == 1;

        // SFX Volume
        private float sfxVolume;
        public float SFXVolume
        {
            get => sfxVolume * masterVolume;
            set
            {
                if (sfxVolume != value)
                {
                    sfxVolume = value;
                    PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsSFXVolumeEnabled => PlayerPrefs.GetInt("SFXVolumeEnabled", 1) == 1;

        // UI SFX Volume 
        private float uiSFXVolume;
        public float UISFXVolume
        {
            get => uiSFXVolume * masterVolume;
            set
            {
                if (uiSFXVolume != value)
                {
                    uiSFXVolume = value;
                    PlayerPrefs.SetFloat("UISFXVolume", uiSFXVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsUISFXVolumeEnabled => PlayerPrefs.GetInt("UISFXVolumeEnabled", 1) == 1;

        // Gameplay Volume
        private float gameplayVolume;
        public float GameplayVolume
        {
            get => gameplayVolume * masterVolume;
            set
            {
                if (gameplayVolume != value)
                {
                    gameplayVolume = value;
                    PlayerPrefs.SetFloat("GameplayVolume", gameplayVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsGameplayVolumeEnabled => PlayerPrefs.GetInt("GameplayVolumeEnabled", 1) == 1;

        // Menu Volume
        private float menuVolume;
        public float MenuVolume
        {
            get => menuVolume * masterVolume;
            set
            {
                if (menuVolume != value)
                {
                    menuVolume = value;
                    PlayerPrefs.SetFloat("MenuVolume", menuVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsMenuVolumeEnabled => PlayerPrefs.GetInt("MenuVolumeEnabled", 1) == 1;

        // Ambience Volume
        private float ambienceVolume;
        public float AmbienceVolume
        {
            get => ambienceVolume * masterVolume;
            set
            {
                if (ambienceVolume != value)
                {
                    ambienceVolume = value;
                    PlayerPrefs.SetFloat("AmbienceVolume", ambienceVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsAmbienceVolumeEnabled => PlayerPrefs.GetInt("AmbienceVolumeEnabled", 1) == 1;

        // Movie Volume
        private float movieVolume;
        public float MovieVolume
        {
            get => movieVolume * masterVolume;
            set
            {
                if (movieVolume != value)
                {
                    movieVolume = value;
                    PlayerPrefs.SetFloat("MovieVolume", movieVolume);
                    PlayerPrefs.Save();
                }
            }
        }
        public bool IsMovieVolumeEnabled => PlayerPrefs.GetInt("MovieVolumeEnabled", 1) == 1;
#endregion

        #region Enable/Disable Volume
        public void EnableMasterVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("MasterVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        public void EnableMusicVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("MusicVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        public void EnableSFXVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("SFXVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        public void EnableUISFXVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("UISFXVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        public void EnableGameplayVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("GameplayVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        public void EnableMenuVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("MenuVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        public void EnableAmbienceVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("AmbienceVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        public void EnableMovieVolume(bool volume)
        {
            int isActive = volume == true ? 1 : 0;
            PlayerPrefs.SetInt("MovieVolumeEnabled", isActive);
            PlayerPrefs.Save();
        }
        
        
        #endregion

        #region Update Audio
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

        public void UpdateAudioSources(AudibleObject[] sources)
        {
            // Update World Objects
            if (sources != null)
            {
                foreach (var device in sources)
                {
                    if (device == null || device.source == null) { continue; }

                    float volume = 1;
                    if (device.type == AudibleObject.AudioType.MUSIC)
                    {
                        volume *= musicVolume;
                    }
                    else if (device.type == AudibleObject.AudioType.SFX)
                    {
                        volume *= sfxVolume;
                    }
                    volume *= masterVolume;

                    device.source.volume = volume;
                }
            }

            audioSource.volume = masterVolume * musicVolume;

        }
        #endregion
    }
}
