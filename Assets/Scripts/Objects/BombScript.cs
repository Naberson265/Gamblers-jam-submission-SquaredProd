using UnityEngine;

public class BombScript : MonoBehaviour
{
    public float timer = 2f;
    public GameObject explodeDust;
    public Collider2D range;

    void Start()
    {
        range.enabled = false;
    }
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = 100;
            range.enabled = true;
            Instantiate(explodeDust, transform.position, Quaternion.identity);
            Destroy(gameObject, 0.05f);
        }
    }
}
