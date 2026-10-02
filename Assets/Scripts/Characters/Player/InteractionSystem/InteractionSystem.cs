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
                // Check For Interactable Component
            }
        }
    }
}