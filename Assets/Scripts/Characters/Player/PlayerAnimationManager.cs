using UnityEngine;

namespace DS
{
    public class PlayerAnimationManager : CharacterAnimationManager
    {
        private PlayerManager player;
        private PlayerInputManager inputManager;

        protected override void Awake()
        {
            base.Awake();
            flightLayerIndex = animator.GetLayerIndex(flightLayerName);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        override protected void Start()
        {
            base.Start();
            player = GetComponent<PlayerManager>();
            animator = GetComponent<Animator>();
            if (inputManager == null)
            {
                inputManager = PlayerInputManager.Instance;
            }
        }

        // Update is called once per frame
        override protected void Update()
        {
            base.Update();
            animator.SetBool(walkString, !player.IsDead && locomotionManager.MoveDirection.magnitude > 0);
            animator.SetFloat(moveXString, inputManager.horizontalInput);
            animator.SetFloat(moveZString, inputManager.verticalInput);
        }
    }
}