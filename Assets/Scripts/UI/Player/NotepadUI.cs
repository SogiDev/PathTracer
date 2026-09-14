using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DS {
    public class NotepadUI : MonoBehaviour
    {

        [Header("Notepad")]
        private int currentNPCIndex;
        private NPCData[] crewData = new NPCData[3];


        // Load UI Objects
        [SerializeField] private TMP_Text notepadTitle;
        [SerializeField] private RawImage notepadImage;
        [SerializeField] private TMP_Text idName, idAge, idOccupation;

        [SerializeField] private TMP_InputField notepadInput;
        [SerializeField] private Button selectLeftButton, selectRightButton;

        private void Start()
        {

            if (RoundManager.Instance != null)
            {
                crewData = RoundManager.Instance.crewData;
            }
            else
            {
                var objectives = FindAnyObjectByType<ObjectiveManager>();
                if (objectives != null) { crewData = objectives.crewData; }
            }

            // Either source can hand back null or an empty array.
            if (crewData == null) { crewData = new NPCData[0]; }

            if (crewData.Length > 0)
            {
                LoadCharacter(crewData[0]);
            }

        }

        private void OnEnable()
        {
            selectLeftButton.onClick.AddListener(PreviousCharacter);
            selectRightButton.onClick.AddListener(NextCharacter);
            notepadInput.onValueChanged.AddListener(OnTextChanged);
            notepadInput.onSubmit.AddListener(OnTextSubmit);
        }

        private void OnDisable()
        {
            // OnDisable also runs during teardown, where these can already be gone.
            if (selectLeftButton != null) { selectLeftButton.onClick.RemoveAllListeners(); }
            if (selectRightButton != null) { selectRightButton.onClick.RemoveAllListeners(); }
            if (notepadInput != null)
            {
                notepadInput.onValueChanged.RemoveAllListeners();
                notepadInput.onSubmit.RemoveAllListeners();
            }
        }

        /// <summary>
        /// Clamps to a real index, or -1 when there is no crew to page through.
        /// Mathf.Clamp(x, 0, -1) returns -1, so an empty list used to index at -1.
        /// </summary>
        private int ClampIndex(int index)
        {
            if (crewData == null || crewData.Length == 0) { return -1; }
            return Mathf.Clamp(index, 0, crewData.Length - 1);
        }

        private void Update()
        {
            currentNPCIndex = ClampIndex(currentNPCIndex);
            notepadTitle.text = $"Notepad Page [{currentNPCIndex}]";
        }

        // Sort through list of details
        public void NextCharacter() {
            currentNPCIndex = ClampIndex(currentNPCIndex + 1);
            ShowCurrentCharacter();
        }
        public void PreviousCharacter() {
            currentNPCIndex = ClampIndex(currentNPCIndex - 1);
            ShowCurrentCharacter();
        }

        private void ShowCurrentCharacter()
        {
            if (currentNPCIndex < 0) { return; }
            LoadCharacter(crewData[currentNPCIndex]);
        }

        private void LoadCharacter(NPCData npc)
        {
            if (npc == null)
            {
                Debug.LogWarning("Notepad page has no NPCData assigned", gameObject);
                return;
            }

            idName.text = npc.npcName;
            idAge.text = npc.age.ToString();
            idOccupation.text = npc.role;
            notepadInput.text = npc.notes;
        }

        public void SaveNotes()
        {
            WorldManager.Instance.Save();
        }

        private void OnTextChanged(string text)
        {
            if (currentNPCIndex < 0) { return; }

            var crew = crewData[currentNPCIndex];
            if (crew == null) { return; }

            crew.notes = notepadInput.text;
        }
        private void OnTextSubmit(string text)
        {
            if (WorldManager.Instance != null) { WorldManager.Instance.Save(); }
        }
    }
}