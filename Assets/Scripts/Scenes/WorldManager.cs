using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DS
{
    [RequireComponent(typeof(AudioManager))]
    public class WorldManager : MonoBehaviour
    {
        public static WorldManager Instance;

        [SerializeField] private GameObject player;
        private RoundManager roundManager;
        private AudioManager audioManager;

        [Tooltip("Referenced NPC Information")]
        [SerializeField] private NPCData[] defaultNPCData;

        public int timeLeft = 60;// Seconds
        

        // World Time Limit Before Catastrope
        // Cooldown timer on NPcs for responces to consume time and knowledge (Gameplay)
        // Deeper into the dialogue takes more time
        // Rewards for pre runs

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            //if (player == null && SceneManager.GetActiveScene().buildIndex != 0) { Debug.LogError("No Player Prefab Set", gameObject); }
            masterVolume = PlayerPrefs.GetFloat("MasterVolume");
            musicVolume = PlayerPrefs.GetFloat("MusicVolume");
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume");
            audioManager = GetComponent<AudioManager>();

        }

        public void Start()
        {
            Load();
            RefreshAudioSources();
        }

        private void OnEnable()
        {
            SceneManager.activeSceneChanged += OnSceneChanged;
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= OnSceneChanged;
        }

        private void Update()
        {
            if (saveGame) { Save(); }
            if (loadGame) { Load(); }

            if (player != null)
            {
                transform.position = player.transform.position;
            }

        }

        /// <summary>
        /// Re-applies the mixed volumes to every AudibleObject in the scene. Called on
        /// load and whenever a volume actually changes - this used to run twice per
        /// frame from Update, as two separate scene-wide searches.
        /// </summary>
        public void RefreshAudioSources()
        {
            UpdateAudioSources(FindObjectsByType<AudibleObject>());
        }

        #region Update Settings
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
                    RefreshAudioSources();
                }
            }
        }
        private float musicVolume;
        public float MusicVolume
        {
            get => musicVolume;
            set
            {
                if (musicVolume != value)
                {
                    musicVolume = value;
                    PlayerPrefs.SetFloat("MusicVolume", musicVolume);
                    PlayerPrefs.Save();
                    RefreshAudioSources();
                }
            }
        }
        private float sfxVolume;
        public float SFXVolume
        {
            get => sfxVolume;
            set
            {
                if (sfxVolume != value)
                {
                    sfxVolume = value;
                    PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
                    PlayerPrefs.Save();
                    RefreshAudioSources();
                }
            }
        }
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

            if (audioManager != null &&
                audioManager.TryGetComponent<AudioSource>(out var managerSource))
            {
                managerSource.volume = musicVolume * masterVolume;
            }

        }

        #endregion

        #region Scene Management

        public void LoadLevel(int sceneID, bool loadWorld = false)
        {
            PlayerUI.Instance.loadingScreen.SetActive(true);
            audioManager.StopTrack();
            StartCoroutine(LoadLevelAsync(sceneID, loadWorld));
        }
        public void LoadLevel(string levelName, bool loadWorld = false)
        {
            PlayerUI.Instance.loadingScreen.SetActive(true);
            audioManager.StopTrack();
            StartCoroutine(LoadLevelAsync(levelName, loadWorld));
        }

        private IEnumerator LoadLevelAsync(int levelToLoad, bool loadWorld )
        {
            var activeScene = SceneManager.GetActiveScene();


            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(levelToLoad, LoadSceneMode.Single);
            var loadedScene = SceneManager.GetSceneByBuildIndex(levelToLoad);
            if (player)
            {
                SceneManager.MoveGameObjectToScene(player, loadedScene);
            }

            // Apply To All Scenes
            if (loadWorld)
            {
                AsyncOperation loadWorldScene = SceneManager.LoadSceneAsync("DiningRoom_Environment_Work", LoadSceneMode.Additive);
            }

            while (!loadOperation.isDone)
            {
                float progressValue = Mathf.Clamp01(loadOperation.progress / 0.9f);
                PlayerUI.Instance.loadingBar.value = progressValue;
                yield return null;
            }

            if (player != null)
            {
                Save();
            }

        }
        private IEnumerator LoadLevelAsync(string levelName, bool loadWorld)
        {
            var activeScene = SceneManager.GetActiveScene();


            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(levelName, LoadSceneMode.Single);
            var loadedScene = SceneManager.GetSceneByName(levelName);
            if (player)
            {
                SceneManager.MoveGameObjectToScene(player, loadedScene);
            }

            // Apply To All Scenes
            if (loadWorld)
            {
                Debug.LogWarning("Load World File By Name");
                //AsyncOperation loadWorldScene = SceneManager.LoadSceneAsync("DiningRoom_Environment_Work", LoadSceneMode.Additive);
            }

            while (!loadOperation.isDone)
            {
                float progressValue = Mathf.Clamp01(loadOperation.progress / 0.9f);
                PlayerUI.Instance.loadingBar.value = progressValue;
                yield return null;
            }

            if (player != null)
            {
                Save();
            }

        }

        public void OnSceneChanged(Scene oldScene, Scene newScene)
        {
            if (roundManager == null)
            {
                roundManager = FindAnyObjectByType<RoundManager>();
            }

            // The previous scene's AudibleObjects are gone - mix the new ones.
            RefreshAudioSources();
        }

        #endregion

        #region Gameplay

        // Start Timer before Game Enabled

        public void StartGameplay() { StartCoroutine(RunGameplay()); }
        public IEnumerator RunGameplay()
        {
            yield return new WaitForSeconds(timeLeft / 2);

            audioManager.PlayTrack(1); // Alarm Track

            yield return new WaitForSeconds(timeLeft / 2);

            LoadLevel(2, true);
        }

        #endregion

        #region Save System
        public bool saveGame = false;
        public bool loadGame = false;
        public void Save()
        {
            if (saveGame) { saveGame = false; }
            PlayerPrefs.Save();

            var playerManager = ResolvePlayerManager();
            if (playerManager == null || playerManager.playerData == null)
            {
                Debug.LogWarning("No Player Data found.", gameObject);
                return;
            }

            SaveManager.SaveGame(playerManager.playerData);
        }

        /// <summary>
        /// The serialized player reference goes stale across scene loads, so fall back
        /// to the singleton instead of dereferencing whichever one is missing.
        /// </summary>
        private PlayerManager ResolvePlayerManager()
        {
            if (player != null && player.TryGetComponent<PlayerManager>(out var fromReference))
            {
                return fromReference;
            }

            return PlayerManager.Instance;
        }

        public void Load()
        {
            if (loadGame) { loadGame = false; }
            GameData data = SaveManager.LoadGame();
            if (data == null) { return; }

            var playerManager = ResolvePlayerManager();
            if (playerManager == null) { return; }

            playerManager.playerData = data;
            Debug.Log("Game Loaded Successfully", gameObject);
        }

        #endregion

    }
}