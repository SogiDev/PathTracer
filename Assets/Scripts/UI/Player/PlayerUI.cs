using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace DS
{
    public class PlayerUI : MonoBehaviour
    {
        public static PlayerUI Instance { get; private set; }
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private PlayerManager player;
        [SerializeField] private PlayerCamera camera;


        [Header("Menu Screens")]
        [SerializeField] internal GameObject loadingScreen;
        [SerializeField] internal GameObject worldUI, screenUI;
        [SerializeField] internal GameObject winScreen, loseScreen;
        [SerializeField] internal GameObject audioPanel;
        [SerializeField] internal SettingsUI settingsUI;
        internal bool worldPause;
        internal bool screenPause;

        [Header("Loading")]
        [SerializeField] internal Slider loadingBar;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                transform.SetParent(null, true);
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            if (worldUI == null) { Debug.LogError("No World UI Detected", gameObject); }
            if (screenUI == null) { Debug.LogError("No Screen UI Detected", gameObject); }
            

            inputManager = PlayerInputManager.Instance;
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            loadingScreen.SetActive(false);
            settingsUI.gameObject.SetActive(false);
            winScreen.SetActive(false);
            loseScreen.SetActive(false);

            camera = PlayerCamera.Instance;
            player = PlayerManager.Instance;

            SceneManager.activeSceneChanged += OnSceneChanged;
        }

        private void Update()
        {
            if (worldPause)
            {
                UpdateCameraPosition(camera.cameraObject.transform);
            }
        }

        private void UpdateCameraPosition(Transform cameraTransform)
        {

            camera.transform.LookAt(worldUI.transform.position);

            //cameraTransform.rotation = Quaternion.Euler(cameraRotationOffset);
        }
        private void OnDestroy()
        {
            // Matches the subscription in Start. Without it a destroyed duplicate
            // leaves a handler pointing at a dead object.
            SceneManager.activeSceneChanged -= OnSceneChanged;
            if (Instance == this) { Instance = null; }
        }

        private void OnSceneChanged(Scene oldScene, Scene newScene)
        {
             if (loadingScreen != null) { loadingScreen.SetActive(false); }
             if (settingsUI != null) { settingsUI.gameObject.SetActive(false); }
             if (inputManager == null) { inputManager = PlayerInputManager.Instance;  }
             if (winScreen != null) { winScreen.SetActive(false); }
            if (loseScreen != null) { loseScreen.SetActive(false); }
        }

        #region Panels

        public void EnableWorldUI()
        {
            if (inputManager == null) { FindAnyObjectByType<PlayerInputManager>(); }
            if (inputManager == null) { Debug.LogError("No Input Manager Detected", gameObject); }

            if (screenPause) { return; }

            worldUI.SetActive(!worldUI.activeSelf);
            worldPause = worldUI.activeSelf;


            if (worldPause){
                inputManager.ToggleUIMap(true, true);
                inputManager.TogglePlayerMap(true, false);
            }
            else
            {
                inputManager.ToggleUIMap(true, false);
                inputManager.TogglePlayerMap(true, true);
            }
        }
        public void EnableScreenUI()
        {
            if (inputManager == null) { FindAnyObjectByType<PlayerInputManager>(); }
            if (inputManager == null) { Debug.LogError("No Input Manager Detected", gameObject); }
            screenUI.SetActive(!screenUI.activeSelf);
            screenPause = screenUI.activeSelf;

            if (screenPause)
            {
                inputManager.ToggleUIMap(true, true);
                inputManager.TogglePlayerMap(true, false);
            }
            else
            {
                inputManager.ToggleUIMap(true, false);
                inputManager.TogglePlayerMap(true, true);
            }
        }

        #endregion

        public void GoToScene(Scene scene)
        {
            PlayerManager.Instance.gameObject.SetActive(false);
            WorldManager.Instance.LoadScenes(new int[] { scene.buildIndex });
        }

    }
}