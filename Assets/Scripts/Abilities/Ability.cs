using UnityEngine;

namespace DS
{

    public class Ability : MonoBehaviour
    {
        // When an Ability is on the Character it controls how it's moved when activated
        [SerializeField] protected CharacterManager character;
        [SerializeField] protected CharacterLocomotionManager locomotionManager;

        [SerializeField] internal AbilityObject ability;
        [SerializeField] protected bool IsActive = false;

        protected virtual void Awake()
        {
            if (character == null) character = GetComponent<CharacterManager>();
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

        protected virtual void OnEnable()
        {
            character.AddAbility(ability);
        }
        protected virtual void OnDisable()
        {
            character.RemoveAbility(ability);
        }
        protected virtual void OnDestroy()
        {
            character.RemoveAbility(ability);
        }
    }
}