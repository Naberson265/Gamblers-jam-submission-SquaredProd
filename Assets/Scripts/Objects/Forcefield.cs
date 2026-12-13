using UnityEngine;

public class Forcefield : MonoBehaviour
{
    public float currentHP = 25f;
    private float invincibilityTime = 0;
    
    public void Update()
    {
        if (currentHP <= 0)
        {
            return;
        }
        transform.position = PlayerController.playerController.transform.position;
        if (invincibilityTime > 0)
        {
            invincibilityTime -= Time.deltaTime;
        }
        PlayerController.playerController.fielded = true;
    }
    public bool TakeHit(float damage)
    {
        if ((invincibilityTime <= 0 || damage <= 0) && PlayerController.playerController.immunePlusTime <= 0)
        {
            currentHP -= damage;
            if (currentHP <= 0)
            {
                currentHP = 0;
                Destroy(gameObject);
            }
            if (currentHP > 100)
            {
                currentHP = 100;
            }
            invincibilityTime = 0.5f;
            return true;
        }
        else
        {
            return false;
        }
    }
    private void OnDestroy()
    {
        if (PlayerController.playerController != null)
        {
            PlayerController.playerController.fielded = false;
        }
    }
}
