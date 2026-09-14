using DS;
using TMPro;
using UnityEngine;

namespace DS
{
    [RequireComponent(typeof(QuestioningUI))]
    [RequireComponent(typeof(NPCDecisionUI))]
    public class DialogueUI : MonoBehaviour
    {
        [Header("Player Dialogue")]
        [SerializeField] internal QuestioningUI questioningUI;
        [SerializeField] internal NPCDecisionUI decisionUI;

        [Header("NPC Dialogue")]
        [SerializeField] internal NPCBrain currentNPC;
        // [SerializeField] private TextMeshProUGUI npcNameText;
        [SerializeField] private TextMeshProUGUI dialogueText;

        [Tooltip("Set In Minutes")]
        internal float dialogueTimer = 2;
        public float defaultDialogueTimer { get; private set; } = 2;
        private bool dialogueActive = false;

        // The NPC we froze for the current conversation. Kept separate from
        // currentNPC, which InteractionSystem rewrites every time the player merely
        // looks at someone.
        private NPCBrain heldNPC;

        private void Start()
        {
            questioningUI = GetComponent<QuestioningUI>();
            decisionUI = GetComponent<NPCDecisionUI>();
        }

        private void Update()
        {
            if (!dialogueActive)
                return;

            // in seconds
            dialogueTimer -= Time.deltaTime;

        }

        public void ShowDialogue(NPCData npc)
        {
            dialogueActive = true;
            gameObject.SetActive(true);
            questioningUI.gameObject.SetActive(true);
        }
        public void ShowDialogue(NPCBrain npc)
        {
            gameObject.SetActive(true);

            if (heldNPC != null && heldNPC != npc)
            {
                heldNPC.canMove = true;
            }

            currentNPC = npc;
            heldNPC = npc;
            dialogueActive = true;

            // Stop the NPC wandering off mid-conversation. EndDialogue puts it back.
            npc.canMove = false;

            questioningUI.gameObject.SetActive(true);
            questioningUI.StartConversation(npc.identity);
        }

        /// <summary>
        /// Closes the conversation and hands the NPC back to its own brain. Without
        /// this the NPC stays frozen for the rest of the session.
        /// </summary>
        public void EndDialogue()
        {
            dialogueActive = false;

            if (heldNPC != null)
            {
                heldNPC.canMove = true;
                heldNPC = null;
            }
        }

        private void OnDisable()
        {
            // The panel gets switched off by scene changes and PlayerUI without
            // EndDialogue ever running - don't strand the NPC.
            EndDialogue();
        }
    }
}