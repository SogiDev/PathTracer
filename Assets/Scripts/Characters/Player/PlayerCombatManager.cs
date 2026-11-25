using System.Collections;
using UnityEngine;

namespace DS
{
    public class PlayerCombatManager : CharacterCombatManager
    {
        private PlayerInputManager inputManager;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Start()
        {
            inputManager = PlayerInputManager.Instance;
        }

        // Update is called once per frame
        protected override void Update()
        {
            if (inputManager.attackInput) { AttackTarget(); }
        }

    }
}