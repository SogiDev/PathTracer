using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DS
{
    [RequireComponent(typeof(AudioManager))]
    public class WorldManager : MonoBehaviour
    {
        public static WorldManager Instance;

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

        }

        public void Start()
        {
            Load();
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

        }

        #region Scene Management

        public void LoadLevel(int sceneID, bool loadWorld = false)
        {
            PlayerUI.Instance.loadingScreen.SetActive(true);
            StartCoroutine(LoadLevelAsync(sceneID, loadWorld));
        }
        public void LoadLevel(string levelName, bool loadWorld = false)
        {
            PlayerUI.Instance.loadingScreen.SetActive(true);
            StartCoroutine(LoadLevelAsync(levelName, loadWorld));
        }

        private IEnumerator LoadLevelAsync(int levelToLoad, bool loadWorld )
        {
            var activeScene = SceneManager.GetActiveScene();


            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(levelToLoad, LoadSceneMode.Single);
            var loadedScene = SceneManager.GetSceneByBuildIndex(levelToLoad);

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

            Save();

        }
        private IEnumerator LoadLevelAsync(string levelName, bool loadWorld)
        {
            var activeScene = SceneManager.GetActiveScene();


            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(levelName, LoadSceneMode.Single);
            var loadedScene = SceneManager.GetSceneByName(levelName);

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

        }

        public void OnSceneChanged(Scene oldScene, Scene newScene)
        {
            
        }

        #endregion

        #region Gameplay

        // Start Timer before Game Enabled

        #endregion

        #region Save System
        public bool saveGame = false;
        public bool loadGame = false;
        public void Save()
        {
            if (saveGame) { saveGame = false; }
            PlayerPrefs.Save();

            var playerManager = PlayerManager.Instance;
            if (playerManager == null || playerManager.playerData == null)
            {
                Debug.LogWarning("No Player Data found.", gameObject);
                return;
            }

            SaveManager.SaveGame(playerManager.playerData);
        }

        public void Load()
        {
            if (loadGame) { loadGame = false; }
            GameData data = SaveManager.LoadGame();
            if (data == null) { return; }

            Debug.Log("Game Loaded Successfully", gameObject);
        }

        #endregion

    }
}