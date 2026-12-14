using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class EnemyBase : MonoBehaviour
{
    [Header("Health")]
    public float invincibilityTime = 0;
    protected Vector3 lastPosition;
    public bool dead;
    public float currentHP;
    public float maxHP = 25;
    public GameObject deathDust;
    public DamagePlayerTrigger linkedDmgTrig;
    public float deathMPDrop;
    public bool canMorph = true, canBeBumped = true;

    [Header("Movement")]
    public float bumpTime = 0;
    protected float bumpPower;
    protected Vector2 bumpPosition;
    protected Rigidbody2D rb;

    [Header("Sound")]
    protected AudioSource aud;
    public AudioClip bumpSound;

    protected virtual void Awake()
    {
        currentHP = maxHP;
        rb = GetComponent<Rigidbody2D>();
        aud = GetComponent<AudioSource>();
        linkedDmgTrig = GetComponentInChildren<DamagePlayerTrigger>();
    }
    protected virtual void FixedUpdate()
    {
        if (dead)
        {
            return;
        }
        if (bumpTime > 0 && canBeBumped)
        {
            Vector2 direction = (Vector2)transform.position - bumpPosition;
            rb.linearVelocity = direction.normalized * bumpPower * Mathf.Min(10, 1 / Mathf.Pow(direction.magnitude, 2));
        }
    }
    protected virtual void Update()
    {
        if (dead)
        {
            return;
        }
        if (bumpTime > 0)
        {
            bumpTime -= Time.deltaTime;
        }
        if (invincibilityTime > 0)
        {
            linkedDmgTrig.enabled = false;
            invincibilityTime -= Time.deltaTime;
        }
        else
        {
            linkedDmgTrig.enabled = true;
        }
        lastPosition = transform.position;
        if (currentHP <= 0)
            Die();
    }
    public virtual void TakeHit(float damage)
    {
        if (invincibilityTime <= 0 || damage <= 0)
        {
            currentHP -= damage;
            if (currentHP < 0)
            {
                currentHP = 0;
                Die();
            }
            invincibilityTime = 0.4f;
            aud.PlayOneShot(bumpSound);
        }
    }
    public virtual void TakeHit(float damage, Vector2 bumpLocation)
    {
        if (invincibilityTime <= 0 || damage <= 0)
        {
            currentHP -= damage;
            if (currentHP < 0)
            {
                currentHP = 0;
                Die();
            }
            invincibilityTime = 0.4f;
            if (bumpLocation != Vector2.positiveInfinity && canBeBumped)
            {
                bumpTime = 0.2f;
                bumpPower = 1f;
                bumpPosition = bumpLocation;
            }
            aud.PlayOneShot(bumpSound);
        }
    }
    protected virtual void Die()
    {
        if (!dead)
        {
            rb.simulated = false;
            dead = true;
            PlayerController.playerController.MPChange(deathMPDrop);
            StartCoroutine(DieRoutine());
        }
    }
    protected virtual IEnumerator DieRoutine()
    {
        Instantiate(deathDust, transform.position, transform.rotation);
        gameObject.SetActive(false);
        yield break;
    }
    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "EnemyMorpher" && canMorph)
        {
            rb.simulated = false;
            dead = true;
            PlayerController.playerController.TakeHit(-2.5f, false);
            StartCoroutine(DieRoutine());
        }
    }
}
