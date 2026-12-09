using DS;
using System.Collections;
using UnityEngine;

public class AbilityDamager : MonoBehaviour
{
    public CharacterManager character;
    [Tooltip("Set by the ability that spawns this (Ability.GetDamage).")]
    public DamageOutput damage;
    public float damageTimer = 0.5f;
    bool canDamage = true;
    protected virtual IEnumerator WaitForDamage()
    {
        yield return new WaitForSeconds(this.damageTimer);
        canDamage = true;
    }

    protected virtual void OnTriggerStay(Collider other)
    {
        var target = other.GetComponent<CharacterManager>();
        if (target != null && target != this.character)
        {
            if (canDamage)
            {
                canDamage = false;
                target.TakeDamage(this.damage);
                StartCoroutine(WaitForDamage());
            }
        }

    }
}
