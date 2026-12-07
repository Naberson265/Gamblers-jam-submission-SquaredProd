using UnityEngine;

public class DamageEnemyTrigger : MonoBehaviour
{
    // Player attacks enemy
    public float damageDeal;
    public bool bump;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            EnemyBase enemyTarget = other.gameObject.GetComponent<EnemyBase>();
            if (bump)
                enemyTarget.TakeHit(damageDeal, transform.position);
            else
                enemyTarget.TakeHit(damageDeal);
        }
    }
}
