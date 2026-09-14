using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DS
{
    public class QuestioningUI : MonoBehaviour
    {
        [Serializable]
        public struct QuestionHolder
        {
            public TextMeshProUGUI textHolder;
            public Button askButton;
            public bool isMimic;
        }

        [Header("Panels")]
        [SerializeField] internal GameObject questioningPanel;
        [SerializeField] internal GameObject npcDialoguePanel;

        [Header("Start Conversation")]
        [SerializeField] private Button startConversationButton;

        [Header("NPC Info")]
        internal NPCData currentNPCData, playerData;
        private int npcSequence; 
        [SerializeField] internal TextMeshProUGUI npcNameText;
        [SerializeField] internal TextMeshProUGUI dialogueText;
        [SerializeField] private RawImage npcImage;

        [Header("Questions")]
        [SerializeField] internal QuestionHolder question1;
        [SerializeField] internal QuestionHolder question2;
        [SerializeField] internal QuestionHolder question3;
        public int questionsLimit = 5;
        internal int questionsAsked;

        [Header("Timing")]
        [SerializeField] private float answerDelay = 1f;

        [Header("NPC Decision")]
        //[SerializeField] internal NPCDecisionUI npcDecisionUI;

        private Coroutine answerCoroutine;


        private void Awake()
        {
            gameObject.SetActive(true);
            if (questioningPanel != null) { questioningPanel.SetActive(false); }
        }

        /// <summary>True when currentNPCData actually has a question list to index into.</summary>
        private bool HasQuestions()
        {
            return currentNPCData != null &&
                   currentNPCData.questions != null &&
                   currentNPCData.questions.Length > 0;
        }

        private bool IsValidQuestion(int index)
        {
            return HasQuestions() &&
                   index >= 0 &&
                   index < currentNPCData.questions.Length;
        }

        /// <summary>
        /// Points one answer button at question <paramref name="index"/>. When the
        /// sequence has run past the end of the list the slot is blanked and switched
        /// off instead of throwing. Returns whether a real question was shown.
        /// </summary>
        private bool FillSlot(QuestionHolder holder, int index, bool showAnswer)
        {
            if (holder.textHolder == null || holder.askButton == null)
            {
                return false;
            }

            if (!IsValidQuestion(index))
            {
                holder.textHolder.text = "";
                holder.askButton.interactable = false;
                return false;
            }

            var entry = currentNPCData.questions[index];
            holder.textHolder.text = showAnswer ? entry.answer : entry.question;
            holder.askButton.interactable = true;

            // Captured now rather than read off the field at click time, so a later
            // npcSequence change cannot repoint a button that is already on screen.
            int previous = npcSequence;
            holder.askButton.onClick.AddListener(() => StartCoroutine(StartDialogue(previous, index)));
            return true;
        }

        private static void BlankSlot(QuestionHolder holder)
        {
            if (holder.textHolder != null) { holder.textHolder.text = ""; }
            if (holder.askButton != null) { holder.askButton.interactable = true; }
        }

        private void OnEnable()
        {
            if (question1.askButton != null) { question1.askButton.onClick.AddListener(() => StartCoroutine(StartDialogue(0, npcSequence + 1))); }
            if (question2.askButton != null) { question2.askButton.onClick.AddListener(() => StartCoroutine(StartDialogue(0, npcSequence + 2))); }
            if (question3.askButton != null) { question3.askButton.onClick.AddListener(() => StartCoroutine(StartDialogue(0, npcSequence + 3))); }

            if (RoundManager.Instance)
            {
                playerData = RoundManager.Instance.commander;
            }
        }

        private void OnDisable()
        {
            RemoveQuestionListener();
        }

        internal void StartConversation(NPCData data)
        {
            Debug.Log("Start Conversation", gameObject);
            currentNPCData = data;
            questionsAsked = 0;
            if (currentNPCData == null) Debug.LogError("No NPC Data", gameObject);
            

            // Enable Conversation UI
            if (startConversationButton != null)
            {
                startConversationButton.gameObject.SetActive(false);
            }
            if (TryGetComponent<DialogueUI>(out var dialogue))
            {
                dialogue.dialogueTimer = dialogue.defaultDialogueTimer * 60;
            }
            // Enable NPC Dialogue Panel
            if (npcDialoguePanel != null) { npcDialoguePanel.SetActive(true); }

            StartCoroutine(StartDialogue(0, 1));

        }
        #region Quesion Panel

        public void ShowQuestion()
        {
            ShowSlots(false);
        }

        public void ShowAnswers()
        {
            ShowSlots(true);
        }

        private void ShowSlots(bool showAnswers)
        {
            if (!HasQuestions())
            {
                EndDialogue();
                return;
            }

            // Show Question Panel
            if (questioningPanel != null) { questioningPanel.SetActive(true); }

            // Set up Questions for each option randomly or 1 guarentee question
            int shown = 0;
            if (FillSlot(question1, npcSequence + 1, showAnswers)) { shown++; }
            if (FillSlot(question2, npcSequence + 2, showAnswers)) { shown++; }
            if (FillSlot(question3, npcSequence + 3, showAnswers)) { shown++; }

            // Sequence ran off the end of this NPC's list - nothing left to ask.
            if (shown == 0) { EndDialogue(); }
        }


        private void RemoveQuestionListener()
        {
            ClearSlot(question1);
            ClearSlot(question2);
            ClearSlot(question3);
        }

        private static void ClearSlot(QuestionHolder holder)
        {
            if (holder.askButton != null)
            {
                holder.askButton.onClick.RemoveAllListeners();
            }
        }

        #endregion

        #region NPC Dialogue Panel

        IEnumerator StartDialogue(int prev_sequence, int npc_sequence)
        {
            RemoveQuestionListener();

            if (!IsValidQuestion(npc_sequence))
            {
                // Ran past the end of this NPC's question list.
                EndDialogue();
                yield break;
            }

            if (npcNameText != null)
            {
                npcNameText.text = currentNPCData.name + ": " + currentNPCData.role;
            }

            AskQuestion(npc_sequence);


            // Reset Questions
            yield return new WaitForSeconds(currentNPCData.questions[npc_sequence].cooldown);
            npcSequence = npc_sequence;
            ShowQuestion();
        }
        private void AskQuestion(int questionIndex)
        {
            if (!IsValidQuestion(questionIndex)) return;


            QuestionData question = currentNPCData.questions[questionIndex];
            string answer = currentNPCData.isMimic ? question.answerMinic : question.answer;
            if (dialogueText != null) { dialogueText.text = answer; }

            if (answerCoroutine != null)
            {
                StopCoroutine(answerCoroutine);
            }
            answerCoroutine = StartCoroutine(ShowAnswerAfterDelay(answer));
            
        }

        private IEnumerator ShowAnswerAfterDelay(string answer)
        {
            yield return new WaitForSeconds(answerDelay);
            if (dialogueText != null) { dialogueText.text = answer; }

            if (npcDialoguePanel != null) { npcDialoguePanel.SetActive(true); }

            answerCoroutine = null;
            questionsAsked++;

            // Check If Questions are Finished

            if (questionsAsked > 0 && currentNPCData != null)
            {
                currentNPCData.isIDCollected = true;
            }

            if (questionsAsked >= questionsLimit) {
                EndDialogue(); 
            }
        }
        #endregion

        #region End 

        internal void EndDialogue()
        {
            if (currentNPCData != null)
            {
                Debug.Log("End Dialogue for " + currentNPCData.name, gameObject);
            }
            // Reset UI Script
            RemoveQuestionListener();
            StopAllCoroutines();
            answerCoroutine = null;
            questionsAsked = 0;
            currentNPCData = null;
            BlankSlot(question1);
            BlankSlot(question2);
            BlankSlot(question3);

            // Disable Panels
            if (questioningPanel != null) { questioningPanel.SetActive(false); }
            if (npcDialoguePanel != null) { npcDialoguePanel.SetActive(false); }

            // Release the NPC this conversation froze.
            if (TryGetComponent<DialogueUI>(out var dialogue))
            {
                dialogue.EndDialogue();
            }
        }
        #endregion
    }
}