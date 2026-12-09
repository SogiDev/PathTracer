using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DS
{

    public class DoorController : MonoBehaviour, IInteractable
    {
        [Header("Door Settings")]
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float openSpeed = 3f;
        [SerializeField] private Vector3 rotationAxis = Vector3.up;

        private bool isOpen = false;
        private Quaternion closedRotation, openRotation;
        private Coroutine animationCoroutine;

        [Header("Scene Settings")]
        [SerializeField] private bool loadScene = false;
        [SerializeField] private int sceneIndex = -1;

        private void Awake()
        {
            closedRotation = transform.localRotation;
            openRotation = closedRotation * Quaternion.AngleAxis(openAngle, rotationAxis);
        }


        public void OnInteract(CharacterManager character)
        {
            ToggleDoor();
        }

        public void ToggleDoor()
        {
            if (animationCoroutine != null)
            {
                StopCoroutine(animationCoroutine);
            }

            isOpen = !isOpen;
            Quaternion targetRotation = isOpen ? openRotation : closedRotation;
            animationCoroutine = StartCoroutine(RotateDoor(targetRotation));

            if (loadScene)
            {
                SceneManager.LoadScene(sceneIndex, LoadSceneMode.Additive);
            }

        }

        private IEnumerator RotateDoor(Quaternion targetRotation)
        {
            while (Quaternion.Angle(transform.localRotation, targetRotation) > 0.01f)
            {
                transform.localRotation = Quaternion.Slerp(
                    transform.localRotation,
                    targetRotation,
                    Time.deltaTime * openSpeed
                    );
                yield return null;
            }

            transform.localRotation = targetRotation;
            animationCoroutine = null;
        }


    }
}