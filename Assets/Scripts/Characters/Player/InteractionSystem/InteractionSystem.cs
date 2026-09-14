using UnityEngine;

namespace DS
{
    public class InteractionSystem : MonoBehaviour
    {
        [Header("Vision")]
        [SerializeField] private Transform HeadViewPoint;
        [SerializeField] private float interactionDistance = 3f;

        [Header("Interaction")]
        [SerializeField] private LayerMask interactionLayer;

        [SerializeField] private float checkInterval = 0.05f;

        private float checkTimer;

        private void Update()
        {
            checkTimer -= Time.deltaTime;

            if (checkTimer <= 0f)
            {
                checkTimer = checkInterval;
                CheckForInteractable();
            }
        }

        private void CheckForInteractable()
        {
            // -------- Head View----
            Vector3 rayOrigin = HeadViewPoint.position;
            Vector3 rayDirection = HeadViewPoint.forward;

            Debug.DrawRay(rayOrigin, rayDirection * interactionDistance, Color.red);
            if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, interactionDistance, interactionLayer))
            {
                var npc = hit.collider;

                // Check For Interactable Object
                if (hit.collider.TryGetComponent<NPCBrain>(out var brain) )
                {
                    PlayerUI.Instance.dialogueUI.currentNPC = brain;
                    
                    if (PlayerInputManager.Instance.interactInput)
                    {
                        // ShowDialogue owns freezing/releasing the NPC.
                        PlayerUI.Instance.dialogueUI.ShowDialogue(brain);
                    }
                    else
                    {
                        //PlayerUI.Instance.dialogueUI.HideDialogue();
                    }
                }
            }
        }
    }
}