using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    public class PlayerCombatManager : CharacterCombatManager
    {
        private PlayerInputManager inputManager;
        private Animator animator;
        // The controller on the prefab. Combo hits swap in AttackSO override controllers; a weapon with no combo
        // swaps this back so its attackAnimation plays the base clip instead of the last combo hit's.
        private RuntimeAnimatorController baseController;

        [Tooltip("Unarmed combo. With a weapon equipped the weapon's own combo (WeaponObject.combo) is used instead.")]
        public List<AttackSO> combo;

        // The combo comboCounter currently indexes: the unarmed list or the equipped weapon's.
        private List<AttackSO> activeCombo;

        // Each timer has its own clock, so they can no longer overlap:
        //   timeBetweenAttack -> measured from the last hit
        //   timeBetweenCombo  -> measured from the end of the last full combo
        //   comboWindow       -> measured from the last hit; past it the next press starts at hit 1 again
        [Header("Combo Timing")]
        [Tooltip("Minimum time between two hits of a combo. A press sooner than this is buffered, not dropped.")]
        [SerializeField] private float timeBetweenAttack = 0.2f;
        [Tooltip("Cooldown after the final hit of a full combo before a new combo can start.")]
        [SerializeField] private float timeBetweenCombo = 0.5f;
        [Tooltip("How long after a hit the next press still continues the combo. Keep it longer than the attack clips.")]
        [SerializeField] private float comboWindow = 1.2f;
        [Tooltip("How long an early press is remembered, so mashing during a swing still lands the next hit.")]
        [SerializeField] private float inputBufferTime = 0.25f;

        private int comboCounter;
        private float lastAttackTime = float.NegativeInfinity;
        private float lastComboEnd = float.NegativeInfinity;
        private float bufferedPressTime = float.NegativeInfinity;

        [SerializeField] Weapon weapon;

        protected override void Awake()
        {
            base.Awake();
            animator = GetComponent<Animator>();
            baseController = animator.runtimeAnimatorController;
        }

        protected override void Start()
        {
            base.Start();
            inputManager = PlayerInputManager.Instance;
        }

        // Update is called once per frame
        protected override void Update()
        {
            // The player paused mid-combo: start over at the first hit. No cooldown, the combo wasn't finished.
            if (comboCounter > 0 && Time.time - lastAttackTime > comboWindow) comboCounter = 0;

            // One press = one hit. Holding the button no longer fires a hit every frame.
            if (inputManager.attackPressed)
            {
                inputManager.attackPressed = false;
                bufferedPressTime = Time.time;
            }

            if (Time.time - bufferedPressTime <= inputBufferTime)
            {
                weapon = weaponHolder != null ? weaponHolder.CurrentWeapon : null;
                AttackTarget();
            }
        }

        protected override void AttackTarget()
        {
            // IsDead is separate: a swing that was in progress at death sets canAttack back to true
            if (character.IsDead || !character.canAttack) return;

            // The weapon's cooldown applies; WeaponAttack keeps canAttack off for attackDuration. Until then the press stays buffered.
            if (weapon != null && !weapon.CanAttack) return;

            // An equipped weapon brings its own combo (its animation overrides); otherwise the unarmed combo is used.
            var steps = weapon != null ? weapon.Data.combo : combo;
            var hasCombo = steps != null && steps.Count > 0;
            if (weapon == null && !hasCombo) return; // Fists need at least one combo hit to animate

            // Equipped, switched or holstered a weapon since the last hit: start the new combo at its first hit.
            if (steps != activeCombo)
            {
                activeCombo = steps;
                comboCounter = 0;
            }

            // Too soon after the previous hit, or still cooling down from a finished combo: keep the press buffered.
            if (Time.time - lastAttackTime < timeBetweenAttack) return;
            if (comboCounter == 0 && Time.time - lastComboEnd < timeBetweenCombo) return;

            bufferedPressTime = float.NegativeInfinity; // This press is used up

            // This hit's override replaces the attack clip. A weapon with no combo uses the base controller's clip,
            // so it doesn't inherit the last unarmed hit's override.
            var hit = hasCombo ? steps[comboCounter] : null;
            animator.runtimeAnimatorController = hit != null && hit.animatorOV != null ? hit.animatorOV : baseController;

            if (animationManager != null) { animationManager.ApplyFlightState(); }

            if (weapon != null)
            {
                // Plays weapon.Data.attackAnimation on the controller set above (so the override's clip) and runs
                // the weapon's hitbox / shot timing.
                StartCoroutine(WeaponAttack(weapon));
            }
            else
            {
                animator.SetTrigger("Attack");
            }

            // Combo damage boost: weapon.Data is a shared asset, so don't add to its damage here (that edits the
            // asset for every user of the weapon). Pass steps[comboCounter].damage into the hit instead.
            //weapon.Data.damage += combo[comboCounter].damage;

            lastAttackTime = Time.time;
            if (!hasCombo) return;

            comboCounter++;
            if (comboCounter >= steps.Count)
            {
                // Full combo landed: wrap to the first hit and start the combo cooldown.
                comboCounter = 0;
                lastComboEnd = Time.time;
            }
        }
    }
}
