using UnityEngine;

namespace DS
{
    public class PlayerAnimationManager : CharacterAnimationManager
    {
        private PlayerManager player;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        override protected void Start()
        {
            base.Start();
            player = GetComponent<PlayerManager>();
            animator = GetComponent<Animator>();
        }

        // Update is called once per frame
        override protected void Update()
        {
            base.Update();
            // The body only reads the singleton, so that is what has to be non-null -
            // the old check passed whenever player.inputManager happened to be set.
            if (animator == null || PlayerInputManager.Instance == null)
            {
                return;
            }

            animator.SetBool("IsWalking", !player.IsDead && PlayerInputManager.Instance.moveAmount > 0);
        }
    }
}