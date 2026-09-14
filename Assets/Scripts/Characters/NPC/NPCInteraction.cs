using UnityEngine;

namespace DS
{
    public class NPCInteraction : MonoBehaviour, IInteractable
    {
        // [SerializeField] private QuestioningUI questioningUI;
        public void OnInteract()
        {
            // Enable Dialogue UI
            PlayerUI.Instance.dialogueUI.ShowDialogue(GetComponent<NPCBrain>());
        }
    }
}