using UnityEngine;

namespace DS
{

    public class Ability : MonoBehaviour
    {
        // Character
        [SerializeField] protected CharacterLocomotionManager locomotionManager;

        [SerializeField] internal AbilityObject ability;

        protected virtual void Awake()
        {
            if (locomotionManager == null) locomotionManager = GetComponent<CharacterLocomotionManager>();
            
        }

        protected virtual void Start()
        {
            if (ability == null) Debug.LogError("No Ability Detected for " + gameObject.name, gameObject);
        }

        // Update is called once per frame
        protected virtual void Update()
        {

        }
    }
}