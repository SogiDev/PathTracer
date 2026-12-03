using DS;
using System.Collections;
using UnityEngine;

public class AbilityDamager : MonoBehaviour
{
    public CharacterManager character;
    public float damageAmount = 10f;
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
                Debug.Log("Damage applied to " + target.name + " by " + character.name, gameObject);
                canDamage = false;
                target.TakeDamage(this.damageAmount);
                StartCoroutine(WaitForDamage());
            }
        }

    }
}
