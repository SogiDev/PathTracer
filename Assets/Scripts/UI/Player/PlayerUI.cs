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
        [SerializeField] private Vector3 cameraOffset;

        [Header("Menu Screens")]
        [SerializeField] internal GameObject loadingScreen;
        [SerializeField] internal GameObject worldUI, screenUI;
        [SerializeField] private Vector3 worldScreenPosition, worldScreenOffset;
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
                transform.position = Vector3.zero;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            if (worldUI == null) { Debug.LogError("No World UI Detected", gameObject); }
            if (screenUI == null) { Debug.LogError("No Screen UI Detected", gameObject); }

        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            loadingScreen.SetActive(false);
            settingsUI.gameObject.SetActive(false);
            winScreen.SetActive(false);
            loseScreen.SetActive(false);


            if (inputManager == null) { inputManager = PlayerInputManager.Instance; }
            if (camera == null) { camera = PlayerCamera.Instance; }
            if (player == null ) { player = PlayerManager.Instance; }

            SceneManager.activeSceneChanged += OnSceneChanged;
        }

        private void Update()
        {
            if (worldPause)
            {
                UpdateCameraPosition(camera.cameraObject.transform, cameraOffset);
            }
        }
        private void UpdateCameraPosition(Transform cameraTransform, Vector3 offset)
        {
            if (player == null) { Debug.LogWarning("No Player Detected", gameObject); return; }

            worldScreenPosition = player.transform.position + worldScreenOffset;

            worldUI.transform.position = worldScreenPosition;

            cameraTransform.position = player.transform.forward + offset;

            camera.cameraObject.transform.LookAt(worldScreenPosition);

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

        public void ToggleWorldUI()
        {
            if (inputManager == null) { return; }
            if (screenPause) { return; }

            worldUI.SetActive(!worldUI.activeSelf);
            worldPause = worldUI.activeSelf;

            if (worldUI.activeSelf)
            {
                camera.ToggleCameraMovement(true, false);
                inputManager.ToggleUIMap(true, true);
                inputManager.TogglePlayerMap(true, false);
            }
            else
            {
                camera.ToggleCameraMovement(true, true);
                inputManager.ToggleUIMap(true, false);
                inputManager.TogglePlayerMap(true, true);
            }
        }
        public void ToggleScreenUI()
        {
            if (inputManager == null) { return; }

            screenUI.SetActive(!screenUI.activeSelf);
            screenPause = screenUI.activeSelf;

            if (screenUI.activeSelf)
            {
                camera.ToggleCameraMovement(true, false);
                inputManager.ToggleUIMap(true, true);
                inputManager.TogglePlayerMap(true, false);
            }
            else
            {
                camera.ToggleCameraMovement(true, true);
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

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(worldScreenPosition, 0.1f);

            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(worldUI.transform.position, 0.1f);
        }

    }
}