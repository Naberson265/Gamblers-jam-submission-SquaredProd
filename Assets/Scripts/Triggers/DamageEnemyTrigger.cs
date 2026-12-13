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
            float dmgMult = 1;
            if (PlayerPrefs.GetInt("Difficulty") == 0)
            {
                dmgMult = 1.5f;
            }
            if (PlayerPrefs.GetInt("Difficulty") == 2)
            {
                dmgMult = 0.7f;
            }
            EnemyBase enemyTarget = other.gameObject.GetComponent<EnemyBase>();
            if (bump)
                enemyTarget.TakeHit(damageDeal * dmgMult, transform.position);
            else
                enemyTarget.TakeHit(damageDeal * dmgMult);
        }
    }
}
