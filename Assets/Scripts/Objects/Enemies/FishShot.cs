using UnityEngine;

public class FishShot : MonoBehaviour
{
    public Vector2 targetPos;
    public float moveSpeed = 8f;
    public GameObject deathDust;
    public float duration = 2f;
    public Vector2 moveDirection;
    public bool enemyBall = true;
    public bool destroyOnHit = true;

    void Start()
    {
        targetPos = PlayerController.playerController.transform.position;
        Destroy(gameObject, duration);
        if (enemyBall) moveDirection = (targetPos - (Vector2)transform.position).normalized;
    }
    void Update()
    {
        transform.position += (Vector3)moveDirection * moveSpeed * Time.deltaTime;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && destroyOnHit)
        {
            Instantiate(deathDust, transform.position, transform.rotation);
            Destroy(gameObject, 0.02f);
        }
    }
}
