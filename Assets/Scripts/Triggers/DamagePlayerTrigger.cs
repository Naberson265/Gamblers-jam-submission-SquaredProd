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
            if (bump)
                PlayerController.playerController.TakeHit(damageDeal, canShield, transform.position);
            else
                PlayerController.playerController.TakeHit(damageDeal, canShield);
        }
    }
}
