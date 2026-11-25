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
        private CharacterManager character;

        /// <summary>The interactable currently under the crosshair, or null.</summary>
        public IInteractable CurrentInteractable { get; private set; }

        private void Awake()
        {
            character = GetComponent<CharacterManager>();
        }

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
            if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, interactionDistance, interactionLayer, QueryTriggerInteraction.Collide))
            {
                CurrentInteractable = hit.collider.GetComponentInParent<IInteractable>();
            }
            else
            {
                CurrentInteractable = null;
            }
        }

        /// <summary>Interacts with whatever is under the crosshair. Returns false if there is nothing.</summary>
        public bool TryInteract()
        {
            // An interactable destroyed since the last check (e.g. a picked-up weapon) is a stale reference.
            if (CurrentInteractable is Object destroyed && destroyed == null) CurrentInteractable = null;
            if (CurrentInteractable == null) return false;

            CurrentInteractable.OnInteract(character);
            return true;
        }
    }
}
