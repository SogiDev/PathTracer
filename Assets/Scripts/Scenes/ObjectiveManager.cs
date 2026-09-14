using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace DS
{
    public class ObjectiveManager : MonoBehaviour
    {
        public static ObjectiveManager Instance { get; private set; }

        [Tooltip("Default NPC Data")]
        [SerializeField] internal NPCData commander;
        [SerializeField] internal NPCData[] crewData;
        private int mimic; // Crew Data Index

        [Header("Player UI")]
        [SerializeField] private PlayerUI playerUI;
        [SerializeField] private DialogueUI dialogueUI;
        [SerializeField] private QuestioningUI questioningUI;

        [Header("Round Data")]
        public int currentRound = 0;
        public int roundLimit = 5;
        public int questionsPerRound = 5;
        public int mimicLimit = 3;
        public int destructionLimit = 3;

        [Tooltip("Seconds the player gets to finish a round")]
        [SerializeField] private int roundTimerSeconds = 30;

        private int questionsAsked = 0;
        private bool gameEnded = false;

        // One holder per on-screen answer button.
        private const int AnswerSlots = 3;
        private readonly QuestioningUI.QuestionHolder[] questionHolders = new QuestioningUI.QuestionHolder[AnswerSlots];

        // The exact delegate each button was given last rebuild, so it can be removed
        // again. Without this every SetupQuestions() leaks a closure onto the UnityEvent
        // and one click replays every callback ever registered.
        private readonly UnityAction[] answerCallbacks = new UnityAction[AnswerSlots];

        private Coroutine roundTimerRoutine;
        private Coroutine flashRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            // PlayerUI is DontDestroyOnLoad, so its buttons outlive this scene. A stale
            // listener would keep this whole object graph alive across loads.
            ClearAnswerListeners();
            if (Instance == this) { Instance = null; }
        }

        private void Start()
        {
            // Enable Player UI
            playerUI = FindAnyObjectByType<PlayerUI>();
            if (playerUI == null)
            {
                Debug.LogError("No PlayerUI in scene - ObjectiveManager disabled", gameObject);
                enabled = false;
                return;
            }
            if (playerUI.dialogueUI == null)
            {
                Debug.LogError("PlayerUI has no DialogueUI - ObjectiveManager disabled", gameObject);
                enabled = false;
                return;
            }
            playerUI.dialogueUI.gameObject.SetActive(true);

            // Disable Player Movement
            if (PlayerManager.Instance != null) { PlayerManager.Instance.canMove = false; }
            if (PlayerCamera.Instance != null) { PlayerCamera.Instance.SetPerspective(CameraPerspective.FirstPerson); }

            if (WorldManager.Instance != null &&
                WorldManager.Instance.TryGetComponent<AudioManager>(out var audioManager))
            {
                audioManager.PlayTrack(2);
            }

            // Assign Dialogue UIs
            dialogueUI = playerUI.dialogueUI;
            dialogueUI.gameObject.SetActive(true);
            questioningUI = dialogueUI.GetComponent<QuestioningUI>();
            if (questioningUI == null)
            {
                Debug.LogError("DialogueUI has no QuestioningUI - ObjectiveManager disabled", gameObject);
                enabled = false;
                return;
            }
            questioningUI.enabled = false;
            questioningUI.gameObject.SetActive(true);

            // Assign Referenced Questions
            questionHolders[0] = questioningUI.question1;
            questionHolders[1] = questioningUI.question2;
            questionHolders[2] = questioningUI.question3;

            // Cap Dialogue Timer For Sequence
            dialogueUI.dialogueTimer = 1200;

            if (!HasValidData()) { enabled = false; return; }

            // Run Game
            StartRound();
        }

        #region Round Prep
        private bool HasValidData()
        {
            if (commander == null || commander.questions == null || commander.questions.Length == 0)
            {
                Debug.LogError("Commander NPCData is missing or has no questions", gameObject);
                return false;
            }
            // Answer slots map to crewData[1..3]; index 0 is the timeout penalty entry.
            if (crewData == null || crewData.Length < AnswerSlots)
            {
                int count = crewData == null ? 0 : crewData.Length;
                Debug.LogError("crewData needs at least " + (AnswerSlots) + " entries, found " + count, gameObject);
                return false;
            }
            for (int i = 0; i < crewData.Length; i++)
            {
                if (crewData[i] == null)
                {
                    Debug.LogError("crewData[" + i + "] is unassigned", gameObject);
                    return false;
                }
            }
            return true;
        }

        private void StartRound()
        {
            if (gameEnded) { return; }

            if (currentRound >= roundLimit)
            {
                EndGame(true);
                return; // was missing: execution used to fall through and set up another round
            }

            currentRound++;
            questionsAsked = 0;

            // Select Random Crewmate
            mimic = Random.Range(1, crewData.Length);

            // Enable Commander Dialogue
            EnableDialogue();

            // Start Round Timer
            RestartRoundTimer();

            // Ask the first question. Each answer (or the timer) drives the next one via
            // AssignObjective. This replaces the blocking while-loop that froze the frame.
            SetupQuestions();
        }

        private void EndRound()
        {
            StopRoundTimer();
            ClearAnswerListeners();
            if (questioningUI.questioningPanel != null)
            {
                questioningUI.questioningPanel.SetActive(false);
            }
            StartRound();
        }

        private void EnableDialogue()
        {
            // Enable NPC Dialogue Panel
            questioningUI.npcDialoguePanel.SetActive(true);

            // Reset Questions
            questioningUI.currentNPCData = commander;
            questioningUI.questionsAsked = 0;

            // Set Dialogue Details
            if (questioningUI.npcNameText != null)
            {
                questioningUI.npcNameText.text = commander.npcName + ": " + commander.role;
            }
        }

        private void SetupQuestions()
        {
            if (gameEnded) { return; }

            // Show Question Panel
            questioningUI.questioningPanel.SetActive(true);

            mimic = Random.Range(0, crewData.Length);
            var qI = Random.Range(0, commander.questions.Length);
            var cQ = commander.questions[qI];

            if (questioningUI.dialogueText != null) { questioningUI.dialogueText.text = cQ.question; }

            for (int slot = 0; slot < AnswerSlots; slot++)
            {
                SetCrewMateAnswer(slot, cQ, crewData[slot], slot == mimic);
            }
        }

        private void SetCrewMateAnswer(int slot, QuestionData question, NPCData crew, bool isMimic = false)
        {
            var holder = questionHolders[slot];
            if (holder.askButton == null || holder.textHolder == null)
            {
                Debug.LogError("QuestionHolder " + slot + " is not wired up on QuestioningUI", gameObject);
                return;
            }

            var lines = crew.questions;
            if (lines == null || lines.Length == 0)
            {
                Debug.LogError(crew.npcName + " has no QuestionData", gameObject);
                holder.textHolder.text = string.Empty;
                return;
            }

            int answerIndex = lines.Length > 1 ? Random.Range(1, lines.Length) : 0;
            holder.textHolder.text = isMimic ? lines[answerIndex].answerMinic : lines[answerIndex].answer;

            // Drop the delegate this slot registered last time before adding the new one.
            // RemoveAllListeners() is deliberately not used - QuestioningUI.OnEnable puts
            // its own listeners on these same buttons and those must survive.
            if (answerCallbacks[slot] != null)
            {
                holder.askButton.onClick.RemoveListener(answerCallbacks[slot]);
            }

            answerCallbacks[slot] = () => AssignObjective(question, crew, isMimic);
            holder.askButton.onClick.AddListener(answerCallbacks[slot]);
        }

        private void ClearAnswerListeners()
        {
            for (int slot = 0; slot < AnswerSlots; slot++)
            {
                if (answerCallbacks[slot] == null) { continue; }
                var button = questionHolders[slot].askButton;
                if (button != null) { button.onClick.RemoveListener(answerCallbacks[slot]); }
                answerCallbacks[slot] = null;
            }
        }

        private void AssignObjective(QuestionData question, NPCData crew, bool isMimic)
        {
            if (gameEnded) { return; }

            if (isMimic)
            {
                mimicLimit--;
                RestartFlash();
            }

            if (crew.identity != question.assignedNPC)
            {
                destructionLimit--;
            }

            questionsAsked++;

            if (mimicLimit < 0)
            {
                EndGame(false);
                return;
            }

            if (questionsAsked < questionsPerRound)
            {
                SetupQuestions();
            }
            else
            {
                EndRound();
            }
        }

        #endregion

        #region EndGame
        private void RestartRoundTimer()
        {
            StopRoundTimer();
            roundTimerRoutine = StartCoroutine(RoundTimer(roundTimerSeconds));
        }

        private void StopRoundTimer()
        {
            if (roundTimerRoutine != null)
            {
                StopCoroutine(roundTimerRoutine);
                roundTimerRoutine = null;
            }
        }

        private IEnumerator RoundTimer(int timer)
        {
            yield return new WaitForSeconds(timer);
            roundTimerRoutine = null;
            if (gameEnded) { yield break; }
            AssignObjective(commander.questions[0], crewData[0], true);
        }

        private void EndGame(bool won)
        {
            // Single-shot latch: the win/lose coroutine can only ever be started once.
            if (gameEnded) { return; }
            gameEnded = true;

            StopRoundTimer();
            ClearAnswerListeners();
            StartCoroutine(won ? Win() : Lose());
        }

        private void RestartFlash()
        {
            if (flashRoutine != null) { StopCoroutine(flashRoutine); }
            flashRoutine = StartCoroutine(FlashScreen());
        }

        private readonly WaitForSeconds winTime = new WaitForSeconds(5);
        private readonly WaitForSeconds flashTime = new WaitForSeconds(0.5f);

        private IEnumerator Win()
        {
            Debug.Log("Win", gameObject);
            playerUI.winScreen.SetActive(true);
            dialogueUI.gameObject.SetActive(false);
            yield return winTime;
            WorldManager.Instance.LoadLevel(3, false);
        }
        private IEnumerator Lose()
        {
            Debug.Log("Lose", gameObject);
            playerUI.loseScreen.SetActive(true);
            dialogueUI.gameObject.SetActive(false);
            yield return winTime;
            WorldManager.Instance.LoadLevel(1, false);
        }
        private IEnumerator FlashScreen()
        {
            playerUI.loseScreen.SetActive(true);
            yield return flashTime;
            if (!gameEnded) { playerUI.loseScreen.SetActive(false); }
            flashRoutine = null;
        }
        #endregion
    }
}
