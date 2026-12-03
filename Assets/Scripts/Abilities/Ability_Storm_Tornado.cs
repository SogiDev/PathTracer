using UnityEngine;

namespace DS
{
    /// <summary>
    /// Activated ability: spawns the storm where the cursor points.
    /// Runs the AbilityObject named Ability_Storm_Tornado (matched by name in AbilityManager).
    /// </summary>
    public class Ability_Storm_Tornado : Ability
    {
        private PlayerInputManager inputManager;

        protected override void Start()
        {
            base.Start();
            inputManager = PlayerInputManager.Instance;
        }

        protected override void OnActivate()
        {
            if (ability.prefab == null)
            {
                Debug.LogWarning(ability.name + " has no prefab to spawn", ability);
                return;
            }

            GameObject abilityObject = Instantiate(ability.prefab, GetTargetPosition() + positionOffset, rotationOffset);
            Destroy(abilityObject, ability.abilityDuration);
        }

        /// <summary>The ground under the cursor. Pointing at a character puts the storm at that character's feet.</summary>
        private Vector3 GetTargetPosition()
        {
            if (inputManager == null) inputManager = PlayerInputManager.Instance;
            if (inputManager == null) return transform.position;

            if (inputManager.TryGetMouseHit(out var hit))
            {
                var target = hit.collider.GetComponentInParent<CharacterManager>();
                return target != null ? target.transform.position : hit.point;
            }

            // Cursor is on the sky: fall back to the ground plane under it
            return inputManager.GetMouseWorldPosition();
        }
    }
}
