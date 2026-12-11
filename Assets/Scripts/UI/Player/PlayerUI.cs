using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Scripting.LifecycleManagement;

namespace DS
{
    public partial class PlayerUI : MonoBehaviour
    {
        [AutoStaticsCleanup]
        public static PlayerUI Instance { get; private set; }
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private PlayerManager player;
        [SerializeField] private PlayerCamera camera;
        [SerializeField] private Vector3 cameraOffset;

        [Header("Menu Screens")]
        [SerializeField] internal GameObject loadingScreen;
        [SerializeField] internal GameObject worldUI, screenUI;

        // Add To Settings
        [SerializeField] private Vector3 worldScreenOffset, worldScreenRotation;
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
                UpdateUIPosition();
            }
        }
        private void UpdateUIPosition()
        {
            if (player == null) { Debug.LogWarning("No Player Detected", gameObject); return; }

            // Get Player Directions
            Vector3 playerForward = player.transform.position + player.transform.forward;
            Vector3 playerRight = player.transform.position + player.transform.right;


            // Position UI Based On Offset
            worldUI.transform.SetPositionAndRotation(playerRight + worldScreenOffset, Quaternion.Euler(worldScreenRotation));

            // Posisiton camera based on WorldUI

            var pos = worldUI.transform.position;
            var forward = (worldUI.transform.forward * 2);
            Vector3 cameraToWorldOffet = new Vector3(
                forward.x + cameraOffset.x,
                forward.y + cameraOffset.y,
                forward.z + cameraOffset.z
            );

            camera.cameraObject.transform.position = pos + forward;
/*
            camera.cameraObject.transform.position = 
                cameraOffset + 
                worldUI.transform.position - 
                (worldUI.transform.forward * 2);
*/
            camera.cameraObject.transform.LookAt(worldUI.transform.position);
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

            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(worldUI.transform.position, 0.1f);
        }

    }
}