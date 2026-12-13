using UnityEngine;

public class Hook : MonoBehaviour
{
    public Vector2 targetPos;
    public float moveSpeed = 8f;
    public GameObject deathDust;
    public Vector2 moveDirection;
    public float outwardDuration = 1f;
    private float timer = 0f;
    private bool returning = false;
    public float maxRange = 10f;
    private EnemyBase hookedEnemy;
    private Rigidbody2D hookedEnemyRb;

    void Start()
    {
        EnemyBase nearestEnemy = FindNearestEnemy();
        if (nearestEnemy != null)
            moveDirection = ((Vector2)nearestEnemy.transform.position - (Vector2)transform.position).normalized;
        else
            moveDirection = PlayerController.playerController.lastMoveDirection.normalized;
    }
    void Update()
    {
        if (!returning)
        {
            timer += Time.deltaTime;
            transform.position += (Vector3)moveDirection * moveSpeed * Time.deltaTime;
            if (timer >= outwardDuration)
            {
                returning = true;
            }
        }
        else
        {
            Transform player = PlayerController.playerController.transform;
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
            if (hookedEnemy != null)
            {
                if (hookedEnemyRb != null)
                {
                    hookedEnemyRb.MovePosition(transform.position);
                    hookedEnemyRb.linearVelocity = Vector2.zero;
                }
                else
                    hookedEnemy.transform.position = transform.position;
            }
            if (Vector2.Distance(transform.position, player.position) < 2f)
            {
                if (hookedEnemyRb != null)
                {
                    hookedEnemyRb.linearVelocity = Vector2.zero;
                }
                hookedEnemy = null;
                hookedEnemyRb = null;
                Destroy(gameObject);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!returning && hookedEnemy == null)
        {
            EnemyBase enemy = other.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                hookedEnemy = enemy;
                hookedEnemyRb = enemy.GetComponent<Rigidbody2D>();
                returning = true;
                return;
            }
        }
        if (other.CompareTag("Player") && returning)
        {
            if (hookedEnemyRb != null)
                hookedEnemyRb.linearVelocity = Vector2.zero;
            hookedEnemy = null;
            hookedEnemyRb = null;
            Destroy(gameObject);
        }
    }
    EnemyBase FindNearestEnemy()
    {
        // arrays clutched up at the last moment
        EnemyBase[] allEnemies = FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);
        EnemyBase closest = null;
        float closestDistance = maxRange * maxRange;
        Vector2 currentPos = transform.position;
        foreach (EnemyBase enemy in allEnemies)
        {
            if (enemy == null) continue;
            float dist = ((Vector2)enemy.transform.position - currentPos).sqrMagnitude;
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closest = enemy;
            }
        }
        return closest;
    }
}
