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
            if (PlayerController.playerController.enrageTime > 0f)
            {
                dmgMult *= 1.3f;
            }
            if (PlayerController.playerController.lifeStealTime > 0f)
            {
                PlayerController.playerController.TakeHit(damageDeal * -0.35f, false);
            }
            EnemyBase enemyTarget = other.gameObject.GetComponent<EnemyBase>();
            if (bump)
                enemyTarget.TakeHit(damageDeal * dmgMult, transform.position);
            else
                enemyTarget.TakeHit(damageDeal * dmgMult);
        }
    }
}
