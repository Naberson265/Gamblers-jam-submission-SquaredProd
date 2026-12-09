using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class EnemyBase : MonoBehaviour
{
    [Header("Health")]
    private float invincibilityTime = 0;
    private Vector3 lastPosition;
    public bool dead;
    public float currentHP;
    public float maxHP = 25;
    public GameObject deathDust;

    [Header("Movement")]
    private float bumpTime = 0;
    private float bumpPower;
    private Vector2 bumpPosition;
    private Rigidbody2D rb;

    [Header("Sound")]
    private AudioSource aud;
    public AudioClip bumpSound;

    protected void Awake()
    {
        currentHP = maxHP;
        rb = GetComponent<Rigidbody2D>();
        aud = GetComponent<AudioSource>();
    }
    protected void FixedUpdate()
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
    }
    protected void Update()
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
        lastPosition = transform.position;
        if (currentHP <= 0)
            Die();
    }
    public void TakeHit(float damage)
    {
        if (invincibilityTime <= 0)
        {
            currentHP -= damage;
            if (currentHP < 0)
            {
                currentHP = 0;
                Die();
            }
            invincibilityTime = 0.2f;
        }
    }
    public void TakeHit(float damage, Vector2 bumpLocation)
    {
        if (invincibilityTime <= 0)
        {
            currentHP -= damage;
            if (currentHP < 0)
            {
                currentHP = 0;
                Die();
            }
            invincibilityTime = 0.2f;
            if (bumpLocation != Vector2.positiveInfinity)
            {
                bumpTime = 0.2f;
                bumpPower = 1f;
                bumpPosition = bumpLocation;
            }
        }
    }
    protected void Die()
    {
        if (!dead)
        {
            rb.simulated = false;
            dead = true;
            StartCoroutine(DieRoutine());
        }
    }
    protected IEnumerator DieRoutine()
    {
        // Instantiate(deathDust, transform.position, transform.rotation);
        gameObject.SetActive(false);
        yield break;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

    }
}
