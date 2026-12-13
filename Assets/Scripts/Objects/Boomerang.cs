using UnityEngine;

public class Boomerang : MonoBehaviour
{
    public Vector2 targetPos;
    public float moveSpeed = 8f;
    public GameObject deathDust;
    public Vector2 moveDirection;
    public float outwardDuration = 1f;
    private float timer = 0f;
    private bool returning = false;

    void Start()
    {
        moveDirection = PlayerController.playerController.lastMoveDirection;
    }
    void Update()
    {
        if (!returning)
        {
            timer += Time.deltaTime;
            transform.position += (Vector3)moveDirection * moveSpeed * Time.deltaTime;
            if (timer >= outwardDuration) returning = true;
        }
        else
        {
            transform.position = Vector2.MoveTowards(transform.position, PlayerController.playerController.transform.position, moveSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, PlayerController.playerController.transform.position) < 0.2f) Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        // Delete only if coming back to player
        if (other.CompareTag("Player") && returning)
        {
            Destroy(gameObject);
        }
    }
}
