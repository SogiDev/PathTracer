using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    public class PlayerCombatManager : CharacterCombatManager
    {
        private PlayerInputManager inputManager;
        private Animator animator;
        public List<AttackSO> combo;

        [Header("AttackData")]
        private float lastClickedTime;
        private float lastComboEnd;
        private int comboCounter;
        private float timeBetweenCombo = 0.5f;
        private float timeBetweenAttack = 0.2f;

        [SerializeField] Weapon weapon;

        protected override void Awake()
        {
            base.Awake();
            animator = GetComponent<Animator>();
        }

        protected override void Start()
        {
            base.Start();
            inputManager = PlayerInputManager.Instance;
        }

        // Update is called once per frame
        protected override void Update()
        {
            if (inputManager.attackInput)
            {
                weapon = weaponHolder.CurrentWeapon;
                AttackTarget();
            }
            ExitAttack();
        }

        protected override void AttackTarget()
        {
            if (!character.canAttack || !weapon.CanAttack) return;

            // An equipped weapon decides the attack (Light / Heavy / Ranged / Special); otherwise fall back to fists.
            if (weaponHolder != null && weaponHolder.HasWeapon)
            {
                StartCoroutine(WeaponAttack(weaponHolder.CurrentWeapon));
            }

            if (Time.time - lastComboEnd > timeBetweenCombo && comboCounter <= combo.Count)
            {
                CancelInvoke(nameof(EndCombo));

                if (Time.time - lastComboEnd >= timeBetweenAttack)
                {
                    animator.runtimeAnimatorController = combo[comboCounter].animatorOV;
                    //animator.SetTrigger(Animator.StringToHash("Attack"));
                    character.animationManager.PlayTargetAnimation("Attack", false);

                    // Set Weapon Damage Boost
                    //weapon.Data.damage += combo[comboCounter].damage; 

                    comboCounter++;
                    lastClickedTime = Time.time;
                    if (comboCounter == combo.Count)
                    {
                        comboCounter = 0;
                    }
                }
            }
        }

        void ExitAttack()
        {
            // 90% Finished
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9 &&
                animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
            {
                Invoke(nameof(EndCombo), 1);
            }
        }

        void EndCombo()
        {
            comboCounter = 0;
            lastComboEnd = Time.time;
        }

    }
}