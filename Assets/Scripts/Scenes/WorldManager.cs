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

        public void LoadLevel(Scene scene)
        {
            Debug.Log("Loading: " + scene.name);
            StartCoroutine(LoadSceneSingle(scene));
        }
        public void LoadLevel(Scene activeScene, Scene[] loadedScenes)
        {
            foreach (Scene scene in loadedScenes)
            {
                Debug.Log("Loading: " + scene.name);
            }
            StartCoroutine(LoadSceneAdditive(activeScene, loadedScenes));
        }

        private IEnumerator LoadSceneSingle(Scene scene)
        {
            PlayerUI.Instance.loadingScreen.SetActive(true);
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(scene.buildIndex);

            while (!loadOperation.isDone)
            {
                float progressValue = Mathf.Clamp01(loadOperation.progress / 0.9f);
                PlayerUI.Instance.loadingBar.value = progressValue;
                yield return null;
            }

        }

        private IEnumerator LoadSceneAdditive(Scene activeScene, Scene[] loadingScenes, bool loadingScreen = false)
        {
            if (loadingScreen) { PlayerUI.Instance.loadingScreen.SetActive(true); }

            List<AsyncOperation> asyncOperations = new();

            // Load All Scenes 
            
            /* If New Scene has Extras then loads
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(activeScene.buildIndex, LoadSceneMode.Single);
            asyncOperations.Add(activeScene.buildIndex, loadOperation);
            */
            
            foreach (var scene in loadingScenes)
            {
                AsyncOperation newOperation = SceneManager.LoadSceneAsync(scene.buildIndex, LoadSceneMode.Additive);
                asyncOperations.Add(newOperation);
            }


            if (loadingScreen)
            {
                float totalProgress = 0;
                Debug.LogWarning("Errors Will Occur Here. \nAsync Operations for Progress Bar Math is Not Complete.", gameObject);
                foreach (var operation in asyncOperations)
                {
                    while (!operation.isDone)
                    {
                        totalProgress += Mathf.Clamp01(operation.progress / 0.9f);
                    }
                }
                
                PlayerUI.Instance.loadingBar.value = totalProgress;
                yield return null;
            }
        }

        private AsyncOperation AdditiveLoadScene(Scene scene)
        {
            return SceneManager.LoadSceneAsync(scene.buildIndex, LoadSceneMode.Additive);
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