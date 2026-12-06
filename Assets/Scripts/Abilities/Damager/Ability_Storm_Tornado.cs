using System.Collections;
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

            var spawnPosition = GetTargetPosition() + positionOffset;
            Debug.Log($"{ability.name} spawning at {spawnPosition} (offset {positionOffset}, rotation {rotationOffset.eulerAngles}). Aim: {(inputManager != null ? inputManager.LastAimDebug : "no PlayerInputManager")}", this);
            GameObject abilityObject = Instantiate(ability.prefab, spawnPosition, rotationOffset);
            Debug.Log($"{ability.name} instance '{abilityObject.name}' is now at {abilityObject.transform.position}", abilityObject);
            var damager = abilityObject.AddComponent<AbilityDamager>();
            damager.character = character;
            damager.damageAmount = character.combatManager.Damage + ability.baseDamage;
            
            Debug.LogWarning("Ability " + ability.name + " must change DPS timer.", abilityObject);
            //damager.damageTimer = ability;
            Destroy(abilityObject, ability.abilityDuration);
        }

        /// <summary>The ground under the cursor. Pointing at a character puts the storm at that character's feet.</summary>
        private Vector3 GetTargetPosition()
        {
            if (inputManager == null) inputManager = PlayerInputManager.Instance;
            if (inputManager == null) return transform.position;

            // Cursor is on the sky: fall back to the ground plane under it
            return inputManager.GetMouseWorldPosition();
        }
    }
}
