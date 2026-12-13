using UnityEngine;
using TMPro;

public class CheckpointTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerController.playerController.lastCheckpoint = transform.position;
            // Restore full health
            PlayerController.playerController.TakeHit(-PlayerController.playerController.currentHP, false);
            Destroy(gameObject);
        }
    }
}
