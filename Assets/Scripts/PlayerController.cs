using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public static PlayerController playerController { get; private set; }

    [Header("Health")]
    private float invincibilityTime = 0;
    private Vector3 lastPosition;
    public bool dead, frozen;
    public float currentHP, currentMP;
    public float maxHP = 100;
    public Slider healthSlider;
    public TMP_Text healthText;
    public Animator slideAnimator;
    public Slider MPSlider;
    public TMP_Text MPText;
    public Animator slideMPAnimator;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 15f;
    private float bumpTime = 0;
    private float bumpPower;
    private Vector2 bumpPosition;
    private Rigidbody2D rb;
    [SerializeField] private Animator playerAnimator;
    private Vector2 lastMoveDirection = Vector2.down;
    // public List<SpeedMultiplier> speedMults = new List<SpeedMultiplier>();

    [Header("Sound")]
    private AudioSource aud;
    public AudioClip bumpSound, swordSFX;
    public AudioSource sourceSteps;

    [Header("Abilities/Moveset")]
    public List<float> abilityCooldowns;
    public float globalCooldown = 1f;
    public GameObject[] attackHitboxes; // 0=Sword Slash, 1=, 2=

    void Awake()
    {
        currentHP = maxHP;
        playerController = this;
        rb = GetComponent<Rigidbody2D>();
        aud = GetComponent<AudioSource>();
        healthSlider.maxValue = maxHP;
    }
    void FixedUpdate()
    {
        healthSlider.value = currentHP;
        healthText.text = $"{currentHP} HEALTH";
        MPSlider.value = currentMP;
        MPText.text = $"{currentMP} MANA";
        if (dead)
        {
            return;
        }
        if (bumpTime > 0)
        {
            Vector2 direction = (Vector2)transform.position - bumpPosition;
            rb.linearVelocity = direction.normalized * bumpPower * Mathf.Min(10, 1 / Mathf.Pow(direction.magnitude, 2));
        }
        Vector2 inputDir = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        playerAnimator.SetFloat("MotionX", inputDir.x);
        playerAnimator.SetFloat("MotionY", inputDir.y);
        if (inputDir.magnitude != 0)
        {
            if (!sourceSteps.enabled)
            {
                sourceSteps.enabled = true;
                sourceSteps.Play();
            }
            playerAnimator.SetFloat("LastX", inputDir.x);
            playerAnimator.SetFloat("LastY", inputDir.y);
        }
        else
            sourceSteps.enabled = false;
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
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = rb.linearVelocity.normalized;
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
        if (Input.GetButtonDown("Interact"))
        {

        }
        lastPosition = transform.position;
        if (currentHP <= 0)
            Die();
        // ABLITY STUFF
        if (globalCooldown < 0)
        {
            if (Input.GetButtonDown("Move1"))
            {
                if (Input.GetButton("MoveCombo1"))
                {
                    // Ability 6
                }
                else if (Input.GetButton("MoveCombo2"))
                {
                    // Ability 11
                }
                else if (Input.GetButton("MoveCombo3"))
                {
                    // Ability 16
                }
                else
                {
                    // Ability 1
                    StartCoroutine(PunchRoutine());
                }
            }
            else if (Input.GetButtonDown("Move2"))
            {
                if (Input.GetButton("MoveCombo1"))
                {
                    // Ability 7
                }
                else if (Input.GetButton("MoveCombo2"))
                {
                    // Ability 12
                }
                else if (Input.GetButton("MoveCombo3"))
                {
                    // Ability 17
                }
                else
                {
                    // Ability 2
                }
            }
            if (Input.GetButtonDown("Move3"))
            {
                if (Input.GetButton("MoveCombo1"))
                {
                    // Ability 8
                }
                else if (Input.GetButton("MoveCombo2"))
                {
                    // Ability 13
                }
                else if (Input.GetButton("MoveCombo3"))
                {
                    // Ability 18
                }
                else
                {
                    // Ability 3
                }
            }
            else if (Input.GetButtonDown("Move4"))
            {
                if (Input.GetButton("MoveCombo1"))
                {
                    // Ability 9
                }
                else if (Input.GetButton("MoveCombo2"))
                {
                    // Ability 14
                }
                else if (Input.GetButton("MoveCombo3"))
                {
                    // Ability 19
                }
                else
                {
                    // Ability 4
                }
            }
            else if (Input.GetButtonDown("Move5"))
            {
                if (Input.GetButton("MoveCombo1"))
                {
                    // Ability 10
                }
                else if (Input.GetButton("MoveCombo2"))
                {
                    // Ability 15
                }
                else if (Input.GetButton("MoveCombo3"))
                {
                    // Ability 20
                }
                else
                {
                    // Ability 5
                }
            }
        }
        else
        {
            globalCooldown -= Time.deltaTime;
        }
    }
    /* public void NewSpeedMultiplier(float speed, float duration)
    {
        SpeedMultiplier newMultiplier = gameObject.AddComponent<SpeedMultiplier>();
        newMultiplier.speedMultiplier = speed;
        newMultiplier.duration = duration;
        speedMults.Add(newMultiplier);
    } */
    IEnumerator PunchRoutine()
    {
        attackHitboxes[0].transform.localPosition = lastMoveDirection * 0.75f;
        attackHitboxes[0].SetActive(true);
        globalCooldown = 0.15f;
        playerAnimator.SetTrigger("Punch");
        yield return new WaitForSeconds(0.1f);
        attackHitboxes[0].SetActive(false);
        aud.PlayOneShot(swordSFX);
        yield break;
    }
    public void TakeHit(float damage)
    {
        if (invincibilityTime <= 0 || damage <= 0)
        {
            if (damage < 0)
                slideAnimator.SetTrigger("Hit");
            if (damage >= 0)
                slideAnimator.SetTrigger("Heal");
            currentHP -= damage;
            if (currentHP < 0)
            {
                currentHP = 0;
                Die();
            }
            invincibilityTime = 2f;
        }
    }
    public void TakeHit(float damage, Vector2 bumpLocation)
    {
        if (invincibilityTime <= 0 || damage <= 0)
        {
            if (damage > 0)
                slideAnimator.SetTrigger("Hit");
            if (damage <= 0)
                slideAnimator.SetTrigger("Heal");
            currentHP -= damage;
            if (currentHP < 0)
            {
                currentHP = 0;
                Die();
            }
            invincibilityTime = 2f;
            if (bumpLocation != Vector2.positiveInfinity)
            {
                bumpTime = 0.2f;
                bumpPower = 1f;
                bumpPosition = bumpLocation;
            }
        }
    }
    public void MPChange(float addedMP)
    {
        if (currentMP + addedMP < 0)
        {
            return;
        }
        if (addedMP < 0)
            slideMPAnimator.SetTrigger("Hit");
        if (addedMP >= 0)
            slideMPAnimator.SetTrigger("Heal");
        currentMP += addedMP;
        if (currentMP > 100)
        {
            currentMP = 100;
        }
    }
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
