using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

namespace DS
{
    public class PlayerUI : MonoBehaviour
    {
        public static PlayerUI Instance { get; private set; }
        public PlayerManager player { get; private set; }
        [SerializeField] private PlayerInputManager inputManager;

        [Header("Menu Screens")]
        [SerializeField] internal GameObject loadingScreen;
        [SerializeField] internal GameObject winScreen, loseScreen;

        [SerializeField] internal GameObject audioPanel;
        [SerializeField] internal SettingsUI settingsUI;
        [SerializeField] internal DialogueUI dialogueUI;
        [SerializeField] internal NotepadUI notepadUI;

        [Header("Loading")]
        [SerializeField] internal Slider loadingBar;


        void Awake()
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
            inputManager = PlayerInputManager.Instance;
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            loadingScreen.SetActive(false);
            settingsUI.gameObject.SetActive(false);
            notepadUI.gameObject.SetActive(false);
            dialogueUI.gameObject.SetActive(true);
            winScreen.SetActive(false);
            loseScreen.SetActive(false);
            SceneManager.activeSceneChanged += OnSceneChanged;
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
             if (notepadUI != null) { notepadUI.gameObject.SetActive(false); }
             if (dialogueUI != null && dialogueUI.questioningUI != null) { dialogueUI.questioningUI.gameObject.SetActive(false); }
             if (dialogueUI != null && dialogueUI.decisionUI != null) { dialogueUI.decisionUI.gameObject.SetActive(false); }
             if (inputManager == null) { inputManager = PlayerInputManager.Instance;  }
             if (winScreen != null) { winScreen.SetActive(false); }
            if (loseScreen != null) { loseScreen.SetActive(false); }
        }

        #region Panels

        public void EnableSettingsUI()
        {
            settingsUI.gameObject.SetActive(!settingsUI.gameObject.activeSelf);
        }

        public void EnableNotepadUI()
        {
            //notepadUI.gameObject.SetActive(!notepadUI.gameObject.activeSelf);
            notepadUI.gameObject.SetActive(true);
        }
        public void EnableDialogueUI()
        {
            dialogueUI.gameObject.SetActive(!notepadUI.gameObject.activeSelf);
        }


        #endregion

        public void GoToMainMenu()
        {
            PlayerManager.Instance.gameObject.SetActive(false);
            WorldManager.Instance.LoadLevel(0, false);
        }
        public void GoToGamePlay()
        {
            WorldManager.Instance.LoadLevel(1, true);
        }
        public void GoToCredits()
        {
            WorldManager.Instance.LoadLevel(3, false);
        }

    }
}