using UnityEngine;

public class DamagePlayerTrigger : MonoBehaviour
{
    public float damageDeal;
    public bool bump;
    public bool canShield = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            float dmgMult = 1;
            if (PlayerPrefs.GetInt("Difficulty") == 0)
            {
                dmgMult = 0.75f;
            }
            if (PlayerPrefs.GetInt("Difficulty") == 2)
            {
                dmgMult = 1.5f;
            }
            if (PlayerController.playerController.deflectTime > 0)
            {
                dmgMult *= 0.6f;
                if (GetComponent<EnemyBase>())
                    GetComponent<EnemyBase>().TakeHit(damageDeal * 0.3f);
            }
            if (bump)
                PlayerController.playerController.TakeHit(damageDeal * dmgMult, canShield, transform.position);
            else
                PlayerController.playerController.TakeHit(damageDeal * dmgMult, canShield);
        }
        if (other.CompareTag("Forcefield"))
        {
            float dmgMult = 1;
            if (PlayerPrefs.GetInt("Difficulty") == 0)
            {
                dmgMult = 0.75f;
            }
            if (PlayerPrefs.GetInt("Difficulty") == 2)
            {
                dmgMult = 1.5f;
            }
            other.gameObject.GetComponent<Forcefield>().TakeHit(damageDeal * dmgMult);
        }
    }
}
