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
    public float currentHP, currentMP, totalMPGain;
    public float maxHP = 100;
    public Slider healthSlider;
    public TMP_Text healthText;
    public Animator slideAnimator;
    public Slider MPSlider;
    public TMP_Text MPText;
    public Animator slideMPAnimator;
    public Vector3 lastCheckpoint;
    private float nextMPSpin = 20f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 15f;
    private float bumpTime = 0;
    private float bumpPower;
    private Vector2 bumpPosition;
    private Rigidbody2D rb;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Animator shieldAnim;
    public Vector2 lastMoveDirection = Vector2.down;
    public GameObject pSprite;
    // public List<SpeedMultiplier> speedMults = new List<SpeedMultiplier>();

    [Header("Sound")]
    private AudioSource aud;
    public AudioClip bumpSound, swordSFX, dashSFX;
    public AudioSource sourceSteps;

    [Header("Abilities/Moveset")]
    public List<float> abilityCooldowns;
    public float globalCooldown = 1f;
    public GameObject[] attackHitboxes; // 0=Sword Slash, 1=Shield Sprite, 2=Shield Ram
    public bool isShielding, fielded;
    public float deflectTime, enrageTime, immunePlusTime, lifeStealTime, speedTime;
    public float dashMult = 3f;
    private float dashTime = 0f;
    private Vector2 dashDirection;
    // all ability objects
    public GameObject dashDust, flameH, flameV, electroBall, overcharge, boomerang,
    forcefieldObj, aquaCircleShot,hook, bomb, windBall, eneMorphTrigger;
    public float ramSpeed = 16f;
    public float ramDuration = 2f;
    public float ramTurnSpeed = 1f;
    public LayerMask wallLayer; 
    private float ramDashTime = 0f;
    private Vector2 ramDirection;

    void Awake()
    {
        currentHP = maxHP;
        playerController = this;
        rb = GetComponent<Rigidbody2D>();
        aud = GetComponent<AudioSource>();
        healthSlider.maxValue = maxHP;
        lastCheckpoint = transform.position;
    }
    void FixedUpdate()
    {  
        if (AbilityManagement.abilityMan.superMode) currentMP = 100;
        healthSlider.value = currentHP;
        healthText.text = $"{Mathf.RoundToInt(currentHP)} HEALTH";
        MPSlider.value = currentMP;
        MPText.text = $"{Mathf.RoundToInt(currentMP)} MANA";
        if (dead)
        {
            return;
        }
        if (ramDashTime > 0f)
        {
            ramDashTime -= Time.fixedDeltaTime;
            Vector2 steerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (!frozen && steerInput.sqrMagnitude > 0.01f)
            {
                ramDirection = Vector3.RotateTowards(ramDirection, steerInput.normalized, ramTurnSpeed * Time.fixedDeltaTime, 0f).normalized;
            }
            rb.linearVelocity = ramDirection * ramSpeed;
            lastMoveDirection = ramDirection;
            playerAnimator.SetFloat("MotionX", ramDirection.x);
            playerAnimator.SetFloat("MotionY", ramDirection.y);
            sourceSteps.enabled = false;
            if (ramDashTime <= 0)
            {
                attackHitboxes[2].SetActive(false);
                attackHitboxes[1].SetActive(false);
            }
            return;
        }
        else if (ramDashTime > -3f)
        {
            ramDashTime -= Time.fixedDeltaTime;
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
            if (attackHitboxes[1].activeSelf)
            {
                shieldAnim.SetFloat("LastX", lastMoveDirection.x);
                shieldAnim.SetFloat("LastY", lastMoveDirection.y);
            }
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
        if (speedTime > 0f) targetVelocity *= 1.5f;
        if (dashTime > 0f)
        {
            // Since normal movement uses set velocity, gotta use lerp
            dashTime -= Time.fixedDeltaTime;
            float t = 1f - Mathf.Clamp01(dashTime / 0.3f);
            float currentBoost = Mathf.Lerp(dashMult, 1f, t);
            targetVelocity *= currentBoost;
        }
        if (isShielding) targetVelocity *= 0.35f;
        float currentAccel = dashTime > 0f ? acceleration * dashMult : acceleration;
        float rate = inputDir.sqrMagnitude > 0.01f ? currentAccel : deceleration;
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);
        if (inputDir.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = inputDir.normalized;
        }
    }
    private void Update()
    {
        if (GameController.gameController.bossMode) currentMP += Time.deltaTime * 5f;
        if (currentMP > 100) currentMP = 100;
        if (dead)
        {
            return;
        }
        // TIMERS
        if (bumpTime > 0)
        {
            bumpTime -= Time.deltaTime;
        }
        else if (invincibilityTime > 0)
        {
            invincibilityTime -= Time.deltaTime;
        }

        if (speedTime > 0f) speedTime -= Time.deltaTime;
        if (enrageTime > 0f) enrageTime -= Time.deltaTime;
        if (deflectTime > 0f) deflectTime -= Time.deltaTime;
        if (lifeStealTime > 0f) lifeStealTime -= Time.deltaTime;
        if (immunePlusTime > 0f) immunePlusTime -= Time.deltaTime;

        if (speedTime <= 0f && enrageTime <= 0f && deflectTime <= 0f && lifeStealTime <= 0f && immunePlusTime <= 0f)
        {
            GameController.gameController.rushMusic = false;
        }
        if (Input.GetButtonDown("Interact"))
        {

        }
        lastPosition = transform.position;
        if (currentHP <= 0)
            Die();
        // ABLITY STUFF
        AbilityManagement abm = AbilityManagement.abilityMan;
        if (isShielding)
        {
            if (Input.GetButton("Move2"))
            {
                globalCooldown = 0.1f;
                attackHitboxes[1].SetActive(true);
                shieldAnim.SetFloat("LastX", lastMoveDirection.x);
                shieldAnim.SetFloat("LastY", lastMoveDirection.y);
            }
            if (Input.GetButtonUp("Move2"))
            {
                globalCooldown = 0f;
                isShielding = false;
                attackHitboxes[1].SetActive(false);
            }
        }
        if (globalCooldown < 0)
        {
            #region E Key Moves
            if (Input.GetButtonDown("Move1"))
            {
                if (Input.GetButton("MoveCombo1") && abm.UnlockCheck(5))
                {
                    if (MPChange(-20))
                    {
                        GameObject newElectroBall = Instantiate(electroBall, transform.position, transform.rotation);
                        newElectroBall.GetComponent<FishShot>().moveDirection = lastMoveDirection;
                    }
                }
                else if (Input.GetButton("MoveCombo2") && abm.UnlockCheck(10))
                {
                    // Ability 10
                    if (MPChange(-30))
                    {
                        Instantiate(aquaCircleShot, transform.position + new Vector3(0, 0.2f, 0), transform.rotation);
                        Instantiate(aquaCircleShot, transform.position + new Vector3(0, -0.2f, 0), transform.rotation);
                        Instantiate(aquaCircleShot, transform.position + new Vector3(0.2f, 0, 0), transform.rotation);
                        Instantiate(aquaCircleShot, transform.position + new Vector3(-0.2f, 0, 0), transform.rotation);
                    }
                }
                else if (Input.GetButton("MoveCombo3") && abm.UnlockCheck(15))
                {
                    // Ability 15
                    if (MPChange(-80))
                    {
                        enrageTime = 10f;
                        GameController.gameController.rushMusic = true;
                    }
                }
                else if (abm.UnlockCheck(0))
                {
                    // Ability 0
                    StartCoroutine(PunchRoutine());
                }
            }
            #endregion
            #region Q Key Moves
            else if (Input.GetButtonDown("Move2"))
            {
                if (Input.GetButton("MoveCombo1") && abm.UnlockCheck(6))
                {
                    if (MPChange(-35))
                    {
                        Instantiate(forcefieldObj, transform.position, transform.rotation);
                        aud.PlayOneShot(swordSFX);
                    }
                }
                else if (Input.GetButton("MoveCombo2") && abm.UnlockCheck(11))
                {
                    // Ability 11
                    if (invincibilityTime <= 0)
                    {
                        if (MPChange(-25))
                        {
                            TakeHit(-15f, false);
                        }
                    }
                }
                else if (Input.GetButton("MoveCombo3") && abm.UnlockCheck(16))
                {
                    // Ability 16
                    if (MPChange(-80))
                    {
                        immunePlusTime = 10f;
                        GameController.gameController.rushMusic = true;
                    }
                }
                else if (abm.UnlockCheck(1))
                {
                    isShielding = true;
                }
            }
            #endregion
            #region R Key Moves
            else if (Input.GetButtonDown("Move3"))
            {
                if (Input.GetButton("MoveCombo1") && abm.UnlockCheck(7))
                {
                    // Ability 7
                    if (MPChange(-25))
                    {
                        GameObject newOvercharge = Instantiate(overcharge, transform.position - new Vector3(0, 0.5f, 0), transform.rotation);
                        Destroy(newOvercharge, 1);
                    }
                }
                else if (Input.GetButton("MoveCombo2") && abm.UnlockCheck(12))
                {
                    // Ability 12
                    if (MPChange(-35))
                    {
                        Instantiate(eneMorphTrigger, transform.position, transform.rotation);
                    }
                }
                else if (Input.GetButton("MoveCombo3") && abm.UnlockCheck(17))
                {
                    // Ability 17
                    if (MPChange(-80))
                    {
                        lifeStealTime = 10f;
                        GameController.gameController.rushMusic = true;
                    }
                }
                else if (abm.UnlockCheck(2))
                {
                    // Ability 2
                    if (MPChange(-20))
                    {
                        Instantiate(bomb, transform.position, transform.rotation);
                    }
                }
            }
            #endregion
            #region Z Key Moves
            else if (Input.GetButtonDown("Move4"))
            {
                if (Input.GetButton("MoveCombo1") && abm.UnlockCheck(8))
                {
                    // Ability 8
                    if (MPChange(-20))
                        Instantiate(hook, transform.position, transform.rotation);
                }
                else if (Input.GetButton("MoveCombo2") && abm.UnlockCheck(13))
                {
                    // Ability 13
                    if (MPChange(-15))
                    {
                        Instantiate(dashDust, transform.position, transform.rotation);
                        aud.PlayOneShot(swordSFX);
                        Instantiate(windBall, transform.position + new Vector3(0, 0.2f, 0), transform.rotation);
                        Instantiate(windBall, transform.position + new Vector3(0, -0.2f, 0), transform.rotation);
                        Instantiate(windBall, transform.position + new Vector3(0.2f, 0, 0), transform.rotation);
                        Instantiate(windBall, transform.position + new Vector3(-0.2f, 0, 0), transform.rotation);
                        Instantiate(windBall, transform.position + new Vector3(0.2f, 0.2f, 0), transform.rotation);
                        Instantiate(windBall, transform.position + new Vector3(0.2f, -0.2f, 0), transform.rotation);
                        Instantiate(windBall, transform.position + new Vector3(-0.2f, 0.2f, 0), transform.rotation);
                        Instantiate(windBall, transform.position + new Vector3(-0.2f, -0.2f, 0), transform.rotation);
                    }
                }
                else if (Input.GetButton("MoveCombo3") && abm.UnlockCheck(18))
                {
                    // Ability 18
                    if (MPChange(-80))
                    {
                        deflectTime = 10f;
                        GameController.gameController.rushMusic = true;
                    }
                }
                else if (abm.UnlockCheck(3))
                {
                    // Ability 3
                    if (MPChange(-15))
                    {
                        Instantiate(boomerang, transform.position, transform.rotation);
                        aud.PlayOneShot(bumpSound);
                    }
                }
            }
            #endregion
            #region X Key Moves
            else if (Input.GetButtonDown("Move5"))
            {
                if (Input.GetButton("MoveCombo1") && abm.UnlockCheck(9))
                {
                    if (ramDashTime <= -3f && dashTime <= 0f && !frozen && MPChange(-20))
                    {
                        ramDashTime = ramDuration;
                        attackHitboxes[2].SetActive(true);
                        attackHitboxes[1].SetActive(true);
                        Vector2 rawInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                        ramDirection = rawInput.sqrMagnitude > 0.01f ? rawInput.normalized : lastMoveDirection;
                        invincibilityTime = Mathf.Max(invincibilityTime, ramDuration);
                    }
                }
                else if (Input.GetButton("MoveCombo2") && abm.UnlockCheck(14))
                {
                    // Ability 14
                    if (MPChange(-20))
                    {
                        aud.PlayOneShot(swordSFX);
                        GameObject newFlame;
                        if (Mathf.Abs(lastMoveDirection.x) > Mathf.Abs(lastMoveDirection.y))
                            newFlame = Instantiate(flameV, transform.position + new Vector3(Mathf.Sign(lastMoveDirection.x), 0, 0), transform.rotation);
                        else
                            newFlame = Instantiate(flameH, transform.position + new Vector3(0, Mathf.Sign(lastMoveDirection.y), 0), transform.rotation);
                        Destroy(newFlame, 1.2f);
                    }
                }
                else if (Input.GetButton("MoveCombo3") && abm.UnlockCheck(19))
                {
                    // Ability 19
                    if (MPChange(-80))
                    {
                        speedTime = 10f;
                        GameController.gameController.rushMusic = true;
                    }
                }
                else if (abm.UnlockCheck(4))
                {
                    // Ability 4
                    if (dashTime <= 0f && !frozen && MPChange(-10))
                    {
                        dashTime = 0.3f;
                        aud.PlayOneShot(dashSFX);
                        Instantiate(dashDust, transform.position, transform.rotation);
                    }
                }
            }
            #endregion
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
        attackHitboxes[0].transform.localPosition = lastMoveDirection * 0.5f;
        attackHitboxes[0].SetActive(true);
        globalCooldown = 0.15f;
        playerAnimator.SetTrigger("Punch");
        aud.PlayOneShot(swordSFX);
        yield return new WaitForSeconds(0.1f);
        attackHitboxes[0].SetActive(false);
        yield break;
    }
    public bool TakeHit(float damage, bool canShield)
    {
        if ((invincibilityTime <= 0 || damage <= 0))
        {
            if (!isShielding || !canShield)
            {
                if (damage < 0)
                    slideAnimator.SetTrigger("Heal");
                if (damage >= 0)
                {
                    if (immunePlusTime > 0 || fielded) return true;
                    slideAnimator.SetTrigger("Hit");
                    aud.PlayOneShot(bumpSound);
                }
                currentHP -= damage;
                if (currentHP < 0)
                {
                    currentHP = 0;
                    Die();
                }
                if (currentHP > 100)
                {
                    currentHP = 100;
                }
                invincibilityTime = 1f;
            }
            else
            {
                // Shield will negate most damage
                float dmgMult = 0.2f;
                if (PlayerPrefs.GetInt("Difficulty") == 0)
                {
                    return true;
                }
                if (PlayerPrefs.GetInt("Difficulty") == 2)
                {
                    dmgMult = 0.5f;
                }
                if (damage < 0)
                    slideAnimator.SetTrigger("Heal");
                if (damage >= 0)
                {
                    if (immunePlusTime > 0 || fielded) return true;
                    slideAnimator.SetTrigger("Hit");
                    aud.PlayOneShot(bumpSound);
                }
                currentHP -= damage * dmgMult;
                if (currentHP < 0)
                {
                    currentHP = 0;
                    Die();
                }
                if (currentHP > 100)
                {
                    currentHP = 100;
                }
                invincibilityTime = 0.2f;
            }
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool TakeHit(float damage, bool canShield, Vector2 bumpLocation)
    {
        if ((invincibilityTime <= 0 || damage <= 0))
        {
            if (!isShielding || !canShield)
            {
                if (damage < 0)
                    slideAnimator.SetTrigger("Heal");
                if (damage >= 0)
                {
                    if (immunePlusTime > 0 || fielded) return true;
                    slideAnimator.SetTrigger("Hit");
                }
                currentHP -= damage;
                if (currentHP < 0)
                {
                    currentHP = 0;
                    Die();
                }
                if (currentHP > 100)
                {
                    currentHP = 100;
                }
                invincibilityTime = 1f;
            }
            else
            {
                // Shield will negate most damage
                float dmgMult = 0.2f;
                if (PlayerPrefs.GetInt("Difficulty") == 0)
                {
                    return true;
                }
                if (PlayerPrefs.GetInt("Difficulty") == 2)
                {
                    dmgMult = 0.5f;
                }
                if (damage < 0)
                    slideAnimator.SetTrigger("Heal");
                if (damage >= 0)
                {
                    if (immunePlusTime > 0 || fielded) return true;
                    slideAnimator.SetTrigger("Hit");
                }
                currentHP -= damage * dmgMult;
                if (currentHP < 0)
                {
                    currentHP = 0;
                    Die();
                }
                if (currentHP > 100)
                {
                    currentHP = 100;
                }
                invincibilityTime = 0.2f;
            }
            if (bumpLocation != Vector2.positiveInfinity)
            {
                bumpTime = 0.2f;
                bumpPower = 1f;
                bumpPosition = bumpLocation;
            }
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool MPChange(float addedMP)
    {
        if (currentMP + addedMP < 0)
        {
            return false;
        }
        if (addedMP < 0)
            slideMPAnimator.SetTrigger("Hit");
        else if (addedMP >= 0)
        {
            slideMPAnimator.SetTrigger("Heal");
            totalMPGain += addedMP;
            if (totalMPGain >= nextMPSpin)
            {
                GameController.gameController.OpenWheelScreen();
                if (nextMPSpin == 20f) nextMPSpin = 50f;
                else if (nextMPSpin == 50f) nextMPSpin = 100f;
                else if (nextMPSpin == 100f) nextMPSpin = 200f;
                else nextMPSpin += 125f;
            }
        }
        currentMP += addedMP;
        if (currentMP > 100)
        {
            currentMP = 100;
        }
        return true;
    }
    private void Die()
    {
        if (!dead)
        {
            rb.simulated = false;
            playerAnimator.SetFloat("MotionX", 0);
            playerAnimator.SetFloat("MotionY", 0);
            dead = true;
            frozen = true;
            StartCoroutine(DieRoutine());
        }
    }
    private IEnumerator DieRoutine()
    {
        yield return new WaitForSecondsRealtime(1f);
        Instantiate(dashDust, transform.position, transform.rotation);
        pSprite.SetActive(false);
        // Poof!
        yield return new WaitForSecondsRealtime(0.5f);
        transform.position = lastCheckpoint;
        TakeHit(-maxHP * 2f, false); // set health to max
        MPChange(-currentMP); // set MP to 0
        yield return new WaitForSecondsRealtime(1f);
        GameController.gameController.bossMode = false;
        GameController.gameController.bossIntroPlayed = false;
        FindFirstObjectByType<CameraController>().bossMode = false;
        Instantiate(dashDust, transform.position, transform.rotation);
        GameController.gameController.ResetBossAssets();
        pSprite.SetActive(true);
        rb.simulated = true;
        dead = false;
        frozen = false;
        yield break;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (ramDashTime <= 0f) return;
        int hitLayer = 1 << collision.gameObject.layer;
        if ((wallLayer.value & hitLayer) != 0)
        {
            ramDashTime = 0f;
            rb.linearVelocity = Vector2.zero;
            aud.PlayOneShot(bumpSound);
            attackHitboxes[2].SetActive(false);
            attackHitboxes[1].SetActive(false);
            Instantiate(dashDust, transform.position, transform.rotation);
        }
    }
}
