using UnityEngine;

namespace DS {

    [RequireComponent(typeof(Animator))]
    public class CharacterAnimationManager : MonoBehaviour
    {
        protected CharacterManager character;
        protected CharacterLocomotionManager locomotionManager;
        protected Animator animator;

        [Header("Strings")]

        protected int walkString = Animator.StringToHash("IsWalking");
        protected int flightString = Animator.StringToHash("IsFlying");
        protected int inAirTimerString = Animator.StringToHash("InAirTimer");
        protected int moveXString = Animator.StringToHash("MoveX");
        protected int moveYString = Animator.StringToHash("MoveY");
        protected int moveZString = Animator.StringToHash("MoveZ");


        [Header("Flight")]
        [SerializeField] protected string flightLayerName = "Flight Layer";
        [SerializeField] protected float flightBlendTime = 0.1f;
        public bool IsFlying { get; set; } = false;
        protected int flightLayerIndex = -1; // Assigned On Start
        protected float flightLayerWeight = 0.0f; // Assigned On Start

        protected virtual void Awake()
        {
            animator = GetComponent<Animator>();
            character = GetComponent<CharacterManager>();
            locomotionManager = GetComponent<CharacterLocomotionManager>();
        }

        protected virtual void Start()
        {
        }

        protected virtual void Update()
        {
            //animator.SetBool(Animator.StringToHash("IsWalking"), moveAmount > 0);
            animator.SetFloat(inAirTimerString, character.InAirTimer);
            animator.SetFloat(moveXString, locomotionManager.MoveDirection.x);
            animator.SetFloat(moveYString, locomotionManager.MoveDirection.y);
            animator.SetFloat(moveZString, locomotionManager.MoveDirection.z);

            ApplyFlightState();
        }


        protected virtual void OnAnimatorIK(int layerIndex)
        {
            if (animator != null)
            {
                animator.SetLookAtWeight(1);
            }
        }

        protected virtual void OnAnimatorMove()
        {
            
        }

        public void SetActiveLayer(string layerName, bool isActive = true)
        {
            int index = animator.GetLayerIndex(layerName);
            if (index <= 0) { Debug.LogWarning($"Layer {layerName} not found in animator."); return; }
            float targetWeight = isActive ? 1.0f : 0.0f;
            animator.SetLayerWeight(index, targetWeight);
        }

        internal void PlayTargetAnimation(string targetAnim, bool isInteracting, bool canRotate = false)
        {
            animator.CrossFade(targetAnim, 0.2f);
        }

        internal void ApplyFlightState()
        {
            float target = IsFlying ? 1.0f : 0.0f;
            flightLayerWeight = Mathf.MoveTowards(flightLayerWeight, target, Time.deltaTime / 0.2f);
            animator.SetBool(flightString, IsFlying);
            if (flightLayerIndex > 0) { animator.SetLayerWeight(flightLayerIndex, flightLayerWeight); }

        }

    }
}