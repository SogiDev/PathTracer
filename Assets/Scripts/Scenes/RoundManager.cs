using UnityEngine;

namespace DS
{

    public class RoundManager : MonoBehaviour
    {
        public static RoundManager Instance;


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        private void Start()
        {
            PlayerCamera.Instance.SetPerspective(CameraPerspective.ThirdPerson);
            
        }
    }
}