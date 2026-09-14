using UnityEngine;
using UnityEngine.SceneManagement;

namespace DS
{

    public class RoundManager : MonoBehaviour
    {
        public static RoundManager Instance;

        public NPCData commander;
        [Tooltip("Active NPCs in Environment")]
        [SerializeField] private NPCBrain[] crew;

        [Tooltip("Reference Data for Active NPCs")]
        [SerializeField] internal NPCData[] crewData;
        
        private NPCBrain mimic;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            // Copy WorldNPC data to Round Manager
            var worldNPCs = FindObjectsByType<NPCBrain>();
            crew = new NPCBrain[worldNPCs.Length];
            for (int i = 0; i < worldNPCs.Length; i++)
            {
                crew[i] = worldNPCs[i];
            }
        }

        private void Start()
        {
            StartCoroutine(WorldManager.Instance.RunGameplay());
            PlayerCamera.Instance.SetPerspective(CameraPerspective.ThirdPerson);
            // Assign Mimic
            if (crew != null && crew.Length > 0)
            {
                mimic = crew[Random.Range(0, crew.Length)];
                mimic.isMimic = true;
            }
            else
            {
                Debug.LogError("No NPCBrain found in the scene - no mimic assigned", gameObject);
            }

            if (commander == null) { Debug.LogError("Missing Commander Dialgue", gameObject); }

            if (PlayerUI.Instance == null || PlayerUI.Instance.dialogueUI == null)
            {
                Debug.LogError("No PlayerUI/DialogueUI in the scene - commander data not handed over", gameObject);
                return;
            }

            if (PlayerUI.Instance.dialogueUI.TryGetComponent<QuestioningUI>(out var questioning))
            {
                questioning.playerData = commander;
            }
        }
    }
}