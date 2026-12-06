using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public static PlayerController playerController { get; private set; }

    [Header("Health")]
    private float invincibilityTime = 0;
    private float maxinvincibilityTime = 0.2f;
    private Vector3 lastPosition;
    public bool dead, frozen;
    public float currentHP;
    public float maxHP = 100;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 15f;
    private float bumpTime = 0;
    private float bumpPower;
    private Vector2 bumpPosition;
    private Rigidbody2D rb;
    [SerializeField] private Animator playerAnimator;
    // public List<SpeedMultiplier> speedMults = new List<SpeedMultiplier>();

    [Header("Sound")]
    private AudioSource aud;
    public AudioClip bumpSound;

    void Awake()
    {
        playerController = this;
        rb = GetComponent<Rigidbody2D>();
        aud = GetComponent<AudioSource>();
    }
    void FixedUpdate()
    {
        if (dead)
        {
            return;
        }
        if (bumpTime > 0)
        {
            Vector2 direction = (Vector2)transform.position - bumpPosition;
            rb.linearVelocity = direction.normalized * bumpPower * Mathf.Min(10, 1 / Mathf.Pow(direction.magnitude, 2));
        }
        else
        {
            Vector2 inputDir = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            playerAnimator.SetFloat("MotionX", inputDir.x);
            playerAnimator.SetFloat("MotionY", inputDir.y);
            if (inputDir.magnitude != 0)
            {
                playerAnimator.SetFloat("LastX", inputDir.x);
                playerAnimator.SetFloat("LastY", inputDir.y);
            }
            if (frozen) inputDir = Vector2.zero;
            
            if (inputDir.sqrMagnitude > 1f) inputDir.Normalize();
            float currentSpeed = moveSpeed;
            /* foreach (SpeedMultiplier speedMult in speedMults)
            {
                currentSpeed *= speedMult.speedMultiplier;
            } */
            Vector2 targetVelocity = inputDir * currentSpeed;
            float rate = inputDir.sqrMagnitude > 0.01f ? acceleration : deceleration;
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);
        }
    }
    private void Update()
    {
        if (dead)
        {
            return;
        }
        if (bumpTime > 0)
        {
            bumpTime -= Time.deltaTime;
        }
        else if (invincibilityTime > 0)
        {
            invincibilityTime -= Time.deltaTime;
        }
        if (Input.GetButtonDown("Interact") || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E))
        {
            playerAnimator.SetTrigger("Punch");
        }
        lastPosition = transform.position;
        if (currentHP <= 0)
            Die();
    }
    /* public void NewSpeedMultiplier(float speed, float duration)
    {
        SpeedMultiplier newMultiplier = gameObject.AddComponent<SpeedMultiplier>();
        newMultiplier.speedMultiplier = speed;
        newMultiplier.duration = duration;
        speedMults.Add(newMultiplier);
    } */
    private void Die()
    {
        if (!dead)
        {
            rb.simulated = false;
            playerAnimator.SetFloat("MotionX", 0);
            playerAnimator.SetFloat("MotionY", 0);
            dead = true;
            GameController.gameController.GameEnd();
            StartCoroutine(DieRoutine());
        }
    }
    private IEnumerator DieRoutine()
    {
        yield break;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
}
