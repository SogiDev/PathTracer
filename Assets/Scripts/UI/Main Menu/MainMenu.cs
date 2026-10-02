using UnityEngine;
using UnityEngine.UI;

namespace DS {
    public class MainMenu : MonoBehaviour
    {

        [SerializeField] private Button pressStart, playButton, exitButton;

        [SerializeField] private Slider masterSlider, musicSlider, sfxSlider;

        private void Awake()
        {
            // Load Buttons
            //if (playButton != null) { playButton.onClick.AddListener(LoadGamePlay); }
            if (exitButton != null) { exitButton.onClick.AddListener(Exit); }
        }

        private void Start()
        {
            if (WorldManager.Instance == null)
            {
                Debug.LogError("No WorldManager - volume sliders disabled", gameObject);
                return;
            }
        }

        public void LoadGamePlay(int sceneID)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.LoadLevel(sceneID); }
        }
        public void LoadGamePlay(string levelName)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.LoadLevel(levelName); }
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

        private void OnDestroy()
        {
            //if (playButton != null) { playButton.onClick.RemoveListener(LoadGamePlay); }
            if (exitButton != null) { exitButton.onClick.RemoveListener(Exit); }

        }
    }
}