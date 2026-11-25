using UnityEngine;
using DS;
public class JumpPad : MonoBehaviour
{
    [SerializeField] private float jumpForce = 1000f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<CharacterLocomotionManager>(out var player))
        {
            player.ForceJump(jumpForce);
        }
    }
}
