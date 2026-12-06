using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DS
{
    [RequireComponent(typeof(AudioManager))]
    public class WorldManager : MonoBehaviour
    {
        public static WorldManager Instance;

        [SerializeField] private GameData gameData;
        public GameData GameData => gameData;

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

        public IEnumerator LoadScenes(int[] sceneIDs, bool loadingScreen = true)
        {
            Debug.Log("Loading Scenes " + string.Join(", ", sceneIDs), gameObject);
            if (loadingScreen) { PlayerUI.Instance.loadingScreen.SetActive(true); }
            List<AsyncOperation> asyncOperations = new();
            // Load All Scenes 
            foreach (int sceneID in sceneIDs)
            {
                AsyncOperation newOperation = SceneManager.LoadSceneAsync(sceneID, LoadSceneMode.Additive);
                asyncOperations.Add(newOperation);
            }

            while (!asyncOperations.TrueForAll(op => op.isDone))
            {
                if (loadingScreen)
                {
                    float totalProgress = 0;
                    foreach (var operation in asyncOperations)
                    {
                        totalProgress += Mathf.Clamp01(operation.progress / 0.9f);
                    }
                    PlayerUI.Instance.loadingBar.value = totalProgress / asyncOperations.Count;
                }
                yield return null;
            }

            Save();
        }

        public IEnumerator LoadScene(int sceneIndex, LoadSceneMode mode)
        {
            PlayerUI.Instance.loadingScreen.SetActive(true);
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneIndex, mode);

            while (!loadOperation.isDone)
            {
                float progressValue = Mathf.Clamp01(loadOperation.progress / 0.9f);
                PlayerUI.Instance.loadingBar.value = progressValue;
                yield return null;
            }

            Save();

        }

        public void OnSceneChanged(Scene oldScene, Scene newScene)
        {
            
        }

        public void Exit()
        {
            // If running in the Unity Editor
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        // If running as a built standalone application
        Application.Quit();
#endif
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

            gameData = data;
            Debug.Log("Game Data Loaded Successfully", gameObject);

            var playerManager = PlayerManager.Instance;
            if (playerManager != null)
            {
                playerManager.playerData = data;
                Debug.Log("Player Data Loaded Successfully", gameObject);
            }

        }

        #endregion

    }
}