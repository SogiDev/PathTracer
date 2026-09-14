using UnityEngine;


namespace DS
{
    public class MenuCameraOrbit : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform orbitCamera;
        [SerializeField] private Transform lookTarget;

        [Header("Orbit")]
        [SerializeField, Min(1f)] private float orbitDuration = 30f;
        [SerializeField] private bool clockwise = true;

        private float angle;
        public bool rotateAround = true;

        private void Awake()
        {
            angle = transform.localEulerAngles.y;
            orbitCamera = GetComponentInChildren<Camera>().transform;
        }

        private void LateUpdate()
        {
            float direction = clockwise ? 1f : -1f;
            float degreesPerSecond = 360f / orbitDuration;

            angle = Mathf.Repeat(
                angle + degreesPerSecond * direction * Time.unscaledDeltaTime,
                360f
            );

            //transform.localRotation = Quaternion.Euler(0f, angle, 0f);

            if (rotateAround) { transform.RotateAround(lookTarget.position, Vector3.up, degreesPerSecond * direction * Time.unscaledDeltaTime); }

            if (orbitCamera != null && lookTarget != null)
            {
                orbitCamera.LookAt(lookTarget.position, Vector3.up);
            }
        }
    }
}