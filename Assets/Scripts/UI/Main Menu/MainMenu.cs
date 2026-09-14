using UnityEngine;
using UnityEngine.SceneManagement;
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

            // 1. Initialize sliders with current values (optional but recommended)
            if (masterSlider != null) { masterSlider.value = WorldManager.Instance.MasterVolume; }
            if (musicSlider != null) { musicSlider.value = WorldManager.Instance.MusicVolume; }
            if (sfxSlider != null) { sfxSlider.value = WorldManager.Instance.SFXVolume; }

            // 2. Add listeners that only fire when the slider value changes.
            //    Registered once here - doing it in Update stacked a fresh copy every
            //    frame, because UnityEvent.AddListener does not de-duplicate.
            if (masterSlider != null) { masterSlider.onValueChanged.AddListener(UpdateMasterVolume); }
            if (musicSlider != null) { musicSlider.onValueChanged.AddListener(UpdateMusicVolume); }
            if (sfxSlider != null) { sfxSlider.onValueChanged.AddListener(UpdateSFXVolume); }
        }

        #region Audio Settings
        public void EnableMasterVolume() { PlayerPrefs.SetInt("MasterVolumeEnabled", PlayerPrefs.GetInt("MasterVolumeEnabled") == 1 ? 0 : 1); }
        public void EnableMusicVolume() { PlayerPrefs.SetInt("MusicVolumeEnabled", PlayerPrefs.GetInt("MusicVolumeEnabled") == 1 ? 0 : 1); }
        public void EnableSFXVolume() { PlayerPrefs.SetInt("SFXVolumeEnabled", PlayerPrefs.GetInt("SFXVolumeEnabled") == 1 ? 0 : 1); }

        private void UpdateMasterVolume(float value)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.MasterVolume = value; }
        }

        private void UpdateMusicVolume(float value)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.MusicVolume = value; }
        }

        private void UpdateSFXVolume(float value)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.SFXVolume = value; }
        }

        #endregion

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
            // 3. Clean up listeners when the object is destroyed
            if (masterSlider != null) { masterSlider.onValueChanged.RemoveListener(UpdateMasterVolume); }
            if (musicSlider != null) { musicSlider.onValueChanged.RemoveListener(UpdateMusicVolume); }
            if (sfxSlider != null) { sfxSlider.onValueChanged.RemoveListener(UpdateSFXVolume); }

            //if (playButton != null) { playButton.onClick.RemoveListener(LoadGamePlay); }
            if (exitButton != null) { exitButton.onClick.RemoveListener(Exit); }

        }
    }
}