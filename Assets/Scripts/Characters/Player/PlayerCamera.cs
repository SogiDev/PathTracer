using UnityEngine;

namespace DS {
    public enum CameraPerspective
    {
        ThirdPerson,
        FirstPerson
    }

    public class PlayerCamera : MonoBehaviour
    {
        public static PlayerCamera Instance { get; private set; }

        public PlayerManager player;
        public Camera cameraObject;

        [SerializeField] private Transform cameraPivotTransform;
        public bool CanMove {get; private set;} = true;

        [Header("Perspective")]
        [SerializeField] private CameraPerspective perspective = CameraPerspective.ThirdPerson;
        [Tooltip("Renderers to hide while in first person (e.g. the player's body meshes). Auto-filled from the player's renderers on Awake if left empty.")]
        [SerializeField] private Renderer[] hideInFirstPerson;

        public CameraPerspective Perspective => perspective;

        [Header("Follow Settings")]
        [SerializeField] private float cameraSmoothSpeed = 8f;
        [SerializeField] private Vector3 cameraTargetOffset = new Vector3(0f, 1.5f, 0f);
        [SerializeField] private float cameraDistance = 5f;
        [SerializeField] private float minimumCameraDistance = 0.5f;

        [Header("Orbit Settings")]
        [SerializeField] private float leftRightLookAngle;
        [SerializeField] private float upDownLookAngle = 15f;
        [SerializeField] private float minimumPivot = -30f;
        [SerializeField] private float maximumPivot = 60f;
        [SerializeField] private float leftRightRotationSpeed = 10f;
        [SerializeField] private float upDownRotationSpeed = 10f;

        [Header("Collision Settings")]
        [SerializeField] private float cameraCollisionRadius = 0.2f;
        [SerializeField] private LayerMask cameraLayer = ~0;
        [SerializeField] private float collisionSmoothSpeed = 20f;

        private float currentCameraDistance;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject.transform.root);
            }
            else
            {
                Destroy(gameObject);
            }

            transform.SetParent(null);

            player = PlayerManager.Instance;
            currentCameraDistance = Mathf.Clamp(cameraDistance, minimumCameraDistance, cameraDistance);
            SetCameraLocalPosition(currentCameraDistance);

            if ((hideInFirstPerson == null || hideInFirstPerson.Length == 0) && player != null)
            {
                hideInFirstPerson = player.GetComponentsInChildren<Renderer>(true);
            }

            ApplyPerspective();
        }

        /// <summary>
        /// Updates the follow, orbit, and (third-person only) collision behavior for the active player.
        /// </summary>
        public void HandleAllCameraActions()
        {
            if (player == null || cameraObject == null || cameraPivotTransform == null)
            {
                return;
            }

            if (!canMove) return;

            //HandleFollowTarget();
            transform.position = player.transform.position + cameraTargetOffset;
            HandleRotation();

            if (perspective == CameraPerspective.ThirdPerson)
            {
                HandleCollisions();
            }
            else
            {
                currentCameraDistance = 0f;
                SetCameraLocalPosition(0f);
            }
        }

        public void TogglePerspective()
        {
            SetPerspective(perspective == CameraPerspective.ThirdPerson
                ? CameraPerspective.FirstPerson
                : CameraPerspective.ThirdPerson);
            if (perspective == CameraPerspective.FirstPerson)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        public void ToggleCameraMovement(bool set = false, bool value = true)
        {
            if (set)
            {
                CanMove = value;
            }
            else
            {
                CanMove = !CanMove;
            }


        }
        public void SetPerspective(CameraPerspective newPerspective)
        {
            perspective = newPerspective;
            ApplyPerspective();
        }

        private void ApplyPerspective()
        {
            bool showBody = perspective == CameraPerspective.ThirdPerson;
            if (hideInFirstPerson == null)
            {
                return;
            }

            foreach (var bodyRenderer in hideInFirstPerson)
            {
                if (bodyRenderer != null)
                {
                    bodyRenderer.enabled = showBody;
                }
            }
        }

        private void HandleFollowTarget()
        {
            var targetPosition = player.transform.position + cameraTargetOffset;
            var followBlend = 1f - Mathf.Exp(-cameraSmoothSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, targetPosition, followBlend);
        }

        private void HandleRotation()
        {
            if (PlayerInputManager.Instance == null)
            {
                return;
            }

            leftRightLookAngle += PlayerInputManager.Instance.cameraHorizontalInput * leftRightRotationSpeed * Time.deltaTime;
            upDownLookAngle -= PlayerInputManager.Instance.cameraVerticalInput * upDownRotationSpeed * Time.deltaTime;
            upDownLookAngle = Mathf.Clamp(upDownLookAngle, minimumPivot, maximumPivot);

            transform.rotation = Quaternion.Euler(0f, leftRightLookAngle, 0f);
            cameraPivotTransform.localRotation = Quaternion.Euler(upDownLookAngle, 0f, 0f);
        }

        private void HandleCollisions()
        {
            var desiredCameraDistance = cameraDistance;
            var castDirection = -cameraPivotTransform.forward;
            var collisionHits = Physics.SphereCastAll(
                cameraPivotTransform.position,
                cameraCollisionRadius,
                castDirection,
                cameraDistance,
                cameraLayer,
                QueryTriggerInteraction.Ignore);

            foreach (var collisionHit in collisionHits)
            {
                if (collisionHit.collider == null || IsPlayerCollider(collisionHit.collider))
                {
                    continue;
                }

                desiredCameraDistance = Mathf.Min(
                    desiredCameraDistance,
                    Mathf.Max(minimumCameraDistance, collisionHit.distance - cameraCollisionRadius));
            }

            desiredCameraDistance = Mathf.Clamp(desiredCameraDistance, minimumCameraDistance, cameraDistance);
            var collisionBlend = 1f - Mathf.Exp(-collisionSmoothSpeed * Time.deltaTime);
            currentCameraDistance = Mathf.Lerp(currentCameraDistance, desiredCameraDistance, collisionBlend);
            SetCameraLocalPosition(currentCameraDistance);
        }

        private bool IsPlayerCollider(Collider hitCollider)
        {
            if (player == null)
            {
                return false;
            }

            var hitTransform = hitCollider.transform;
            return hitTransform == player.transform || hitTransform.IsChildOf(player.transform);
        }

        private void SetCameraLocalPosition(float distance)
        {
            if (cameraObject == null)
            {
                return;
            }

            cameraObject.transform.localPosition = new Vector3(0f, 0f, -distance);
        }
    }
}