using UnityEngine;
using UnityEngine.UI;

namespace DS
{
    public class SettingsUI : MonoBehaviour
    {

        [SerializeField] private Slider masterSlider, musicSlider, sfxSlider;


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

            // 2. Add listeners that only fire when the slider value changes
            if (masterSlider != null) { masterSlider.onValueChanged.AddListener(UpdateMasterVolume); }
            if (musicSlider != null) { musicSlider.onValueChanged.AddListener(UpdateMusicVolume); }
            if (sfxSlider != null) { sfxSlider.onValueChanged.AddListener(UpdateSFXVolume); }
        }

        /// <summary>
        /// Pushes master volume onto loose AudioSources in the scene. Driven by the
        /// slider callbacks rather than Update, which used to run this whole scan every
        /// frame. Sources carrying an AudibleObject are skipped - WorldManager mixes
        /// those per audio type, and overwriting them here undid that.
        /// </summary>
        private void ApplyVolumeToLooseSources()
        {
            if (WorldManager.Instance == null) { return; }

            float master = WorldManager.Instance.MasterVolume;

            foreach (var audio in FindObjectsByType<AudioSource>())
            {
                // Skip the sources WorldManager already mixes: AudibleObjects get a
                // per-type volume, and the AudioManager's own source is the music bus.
                if (audio == null ||
                    audio.GetComponent<AudibleObject>() != null ||
                    audio.GetComponent<AudioManager>() != null)
                {
                    continue;
                }

                audio.volume = master;
            }
        }
        #region Audio Settings
        public void EnableMasterVolume() { PlayerPrefs.SetInt("MasterVolumeEnabled", PlayerPrefs.GetInt("MasterVolumeEnabled") == 1 ? 0 : 1); }
        public void EnableMusicVolume() { PlayerPrefs.SetInt("MusicVolumeEnabled", PlayerPrefs.GetInt("MusicVolumeEnabled") == 1 ? 0 : 1); }
        public void EnableSFXVolume() { PlayerPrefs.SetInt("SFXVolumeEnabled", PlayerPrefs.GetInt("SFXVolumeEnabled") == 1 ? 0 : 1); }

        private void UpdateMasterVolume(float value)
        {
            if (WorldManager.Instance == null) { return; }
            WorldManager.Instance.MasterVolume = value;
            ApplyVolumeToLooseSources();
        }

        private void UpdateMusicVolume(float value)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.MusicVolume = value; }
        }

        private void UpdateSFXVolume(float value)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.SFXVolume = value; }
        }

        private void OnDestroy()
        {
            // 3. Clean up listeners when the object is destroyed
            if (masterSlider != null) { masterSlider.onValueChanged.RemoveListener(UpdateMasterVolume); }
            if (musicSlider != null) { musicSlider.onValueChanged.RemoveListener(UpdateMusicVolume); }
            if (sfxSlider != null) { sfxSlider.onValueChanged.RemoveListener(UpdateSFXVolume); }
        }

        #endregion
    }
}