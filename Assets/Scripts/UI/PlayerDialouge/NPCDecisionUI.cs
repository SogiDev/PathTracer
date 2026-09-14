using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DS
{

    public class NPCDecisionUI : MonoBehaviour
    {
        [Header("Decision Panel")]
        [SerializeField] private GameObject decisionPanel;

        [Header("NPC Name")]
        [SerializeField] private TextMeshProUGUI decisionText;

        [Header("Detect NPC")]
        [SerializeField] private Button detectNpcButton;

        [Header("Decision Buttons")]
        [SerializeField] private Button realButton;
        [SerializeField] private Button mimicButton;

        [Header("Result Panels")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;

        [Header("UI References")]
        [SerializeField] private QuestioningUI questioningUI;

        private NPCData currentNPC;

        private void Awake()
        {
            decisionPanel.SetActive(false);
            winPanel.SetActive(false);
            losePanel.SetActive(false);

            //detectNpcButton.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            //detectNpcButton.onClick.AddListener(ShowDecisionPanel);
            realButton.onClick.AddListener(OnRealSelected);
            mimicButton.onClick.AddListener(OnMimicSelected);
        }

        private void OnDisable()
        {
            //detectNpcButton.onClick.RemoveListener(ShowDecisionPanel);
            realButton.onClick.RemoveListener(OnRealSelected);
            mimicButton.onClick.RemoveListener(OnMimicSelected);
        }

        public void SetNPC(NPCData npcData)
        {
            currentNPC = npcData;
        }


        public void ShowDetectNPCButton()
        {
            if (currentNPC == null)
                return;
            //detectNpcButton.gameObject.SetActive(true);
        }

        public void HideDetectNPCButton()
        {
            //detectNpcButton.gameObject.SetActive(false);
        }

        private void ShowDecisionPanel()
        {
            if (currentNPC == null)
            {
                Debug.LogWarning(
                    "NPCDecisionUI: No NPC data assigned."
                );

                return;
            }

            //questioningUI.HideQuestioning();

            detectNpcButton.gameObject.SetActive(false);

            decisionPanel.SetActive(true);

            decisionText.text = $"Is {currentNPC.npcName} the real NPC?";




        }

        private void OnRealSelected()
        {
            CheckDecision(false);
        }

        private void OnMimicSelected()
        {
            CheckDecision(true);
        }

        private void CheckDecision(bool playerSelectedMimic)
        {
            if (currentNPC == null)
                return;

            bool correct =
                playerSelectedMimic == currentNPC.isMimic;

            decisionPanel.SetActive(false);

            if (correct)
            {
                winPanel.SetActive(true);
            }
            else
            {
                losePanel.SetActive(true);
            }
        }
    }
}