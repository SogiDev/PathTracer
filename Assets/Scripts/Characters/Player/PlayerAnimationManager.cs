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
            animator.SetBool(walkString, !player.IsDead && locomotionManager.MoveDirection.magnitude > 0);
        }
    }
}