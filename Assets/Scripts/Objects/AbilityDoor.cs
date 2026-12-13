using UnityEngine;

public class AbilityDoor : MonoBehaviour
{
    public int required;
    void FixedUpdate()
    {
        if (AbilityManagement.abilityMan.TotalAbilitiesUnlocked() >= required)
        {
            Instantiate(PlayerController.playerController.dashDust, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
