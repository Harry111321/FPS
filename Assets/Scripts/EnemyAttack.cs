using UnityEngine;

public class EnemyAttack : MonoBehaviour

{
    PlayerHealth target;

    [SerializeField] int damage = 40;

    void Start()
    {
        target = FindAnyObjectByType<PlayerHealth>();
    }

    public void AttackHitEvent()
    {
        if(target == null)
        {
            return;
        }

        //print("Ouch!");
        target.TakeDamage(damage);

        target.GetComponent<DisplayDamage>().ShowDamageImpact();
    }
}
