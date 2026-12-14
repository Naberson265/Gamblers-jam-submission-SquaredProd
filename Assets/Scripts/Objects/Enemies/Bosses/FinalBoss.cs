using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class FinalBoss : EnemyBase
{
    public static FinalBoss bossGreed { get; private set; }

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.2f;
    private float ogMoveSpeed = 3.2f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private Animator playerAnimator;
    private Vector2 lastMoveDirection = Vector2.down;
    public GameObject pSprite;
    public float stopDistance = 0.2f;
    public float timeUntilCorner;
    private int activeCornerTarget;
    private bool movingToCorner;

    [Header("Sound")]
    public AudioClip swordSFX, dashSFX, alert;
    public AudioSource sourceSteps;

    [Header("Attacks")]
    public float currentAttackCooldown = 5f;
    public float attackCooldown = 2f;
    public GameObject aquaCircleShot, electroBall, overcharge, flameH, flameV, bombObj;

    protected override void Awake()
    {
        ogMoveSpeed = moveSpeed;
        bossGreed = this;
        base.Awake();
    }
    protected override void FixedUpdate()
    {
        GameController.gameController.bosshealthSlider.value = currentHP;
        GameController.gameController.bosshealthText.text = $"{Mathf.RoundToInt(currentHP)} BOSS HEALTH";
        if (dead)
        {
            rb.linearVelocity = Vector2.zero;
            sourceSteps.enabled = false;
            return;
        }
        if (bumpTime > 0)
        {
            Vector2 direction = (Vector2)transform.position - bumpPosition;
            rb.linearVelocity = direction.normalized * bumpPower * Mathf.Min(10, 1 / Mathf.Pow(direction.magnitude, 2));
        }
        else if (!movingToCorner)
        {
            Vector2 toPlayer = (Vector2)PlayerController.playerController.transform.position - rb.position;
            Vector2 targetVelocity = Vector2.zero;
            if (toPlayer.sqrMagnitude > stopDistance * stopDistance || moveSpeed < 0f)
            {
                targetVelocity = toPlayer.normalized * moveSpeed;
            }
            else
            {
                MeleeAttack();
                StartCoroutine(BackOff());
            }
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
            sourceSteps.enabled = rb.linearVelocity.sqrMagnitude > 0.01f;
        }
        else if (movingToCorner)
        {
            Vector2 toCorner = (Vector2)GameController.gameController.bossCornerTargets[activeCornerTarget].transform.position - rb.position;
            Vector2 targetVelocity = Vector2.zero;
            if (toCorner.sqrMagnitude > 0.2f)
            {
                targetVelocity = toCorner.normalized * Mathf.Abs(moveSpeed);
            }
            else
            {
                movingToCorner = false;
                ProjectileAttack();
            }
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
            sourceSteps.enabled = rb.linearVelocity.sqrMagnitude > 0.01f;
        }
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = rb.linearVelocity.normalized;
        }
        playerAnimator.SetFloat("MotionX", lastMoveDirection.x);
        playerAnimator.SetFloat("MotionY", lastMoveDirection.y);
    }
    private IEnumerator BackOff()
    {
        moveSpeed = -Mathf.Abs(moveSpeed);
        yield return new WaitForSeconds(1f);
        moveSpeed = Mathf.Abs(moveSpeed);
    }
    protected override void Update()
    {
        timeUntilCorner -= Time.deltaTime;
        if (timeUntilCorner <= 0)
        {
            timeUntilCorner = 15f;
            activeCornerTarget = Random.Range(0, GameController.gameController.bossCornerTargets.Length);
            movingToCorner = true;
        }
        base.Update();
        if (dead) return;
        if (bumpTime <= 0)
        {
            currentAttackCooldown -= Time.deltaTime;
        }
        if (currentAttackCooldown <= 0)
        {
            if (Vector2.Distance(transform.position, PlayerController.playerController.transform.position) > 5f) ProjectileAttack();
            else MeleeAttack();
        }
    }
    public void MeleeAttack()
    {
        moveSpeed = ogMoveSpeed;
        int attackChosen = Random.Range(0, 3);
        // Hard attacks
        if (currentHP < maxHP / 2) attackChosen = Random.Range(0, 5);
        if (attackChosen == 0)
        {
            GameObject newOvercharge = Instantiate(overcharge, transform.position - new Vector3(0, 0.5f, 0), transform.rotation);
            Destroy(newOvercharge, 1);
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
        }
        if (attackChosen == 1)
        {
            aud.PlayOneShot(swordSFX);
            GameObject newFlame;
            if (Mathf.Abs(lastMoveDirection.x) > Mathf.Abs(lastMoveDirection.y))
                newFlame = Instantiate(flameV, transform.position + new Vector3(Mathf.Sign(lastMoveDirection.x), 0, 0), transform.rotation);
            else
                newFlame = Instantiate(flameH, transform.position + new Vector3(0, Mathf.Sign(lastMoveDirection.y), 0), transform.rotation);
            Destroy(newFlame, 1.2f);
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
        }
        if (attackChosen == 2)
        {
            Instantiate(bombObj, transform.position, transform.rotation);
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
        }
    }
    public void ProjectileAttack()
    {
        moveSpeed = ogMoveSpeed;
        currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
        int attackChosen = Random.Range(0, 4);
        // Hard attacks
        if (currentHP < maxHP / 2) attackChosen = Random.Range(0, 7);
        if (attackChosen == 0)
        {
            ElectroShot();
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
        }
        if (attackChosen == 1)
        {
            AquaShot();
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
        }
        if (attackChosen == 2)
        {
            aud.PlayOneShot(alert);
            StartCoroutine(Dash());
            currentAttackCooldown = attackCooldown + Random.Range(0.5f, 2f);
        }
        if (attackChosen == 3)
        {

        }
        if (attackChosen == 4)
        {
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
            StartCoroutine(AquaSpam());
        }
        if (attackChosen == 5)
        {
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
            StartCoroutine(ElectroSpam());
        }
        if (attackChosen == 6)
        {
            currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
            StartCoroutine(AquaSpam());
        }
    }
    public IEnumerator AquaSpam()
    {
        aud.PlayOneShot(alert);
        yield return new WaitForSeconds(0.5f);
        currentAttackCooldown = attackCooldown;
        if (dead) yield break;
        AquaShot();
        yield return new WaitForSeconds(0.6f);
        currentAttackCooldown = attackCooldown;
        if (dead) yield break;
        AquaShot();
        yield return new WaitForSeconds(0.6f);
        currentAttackCooldown = attackCooldown;
        if (dead) yield break;
        AquaShot();
        currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
    }
    public IEnumerator ElectroSpam()
    {
        aud.PlayOneShot(alert);
        currentAttackCooldown = attackCooldown;
        yield return new WaitForSeconds(0.5f);
        if (dead) yield break;
        ElectroShot();
        yield return new WaitForSeconds(0.6f);
        if (dead) yield break;
        currentAttackCooldown = attackCooldown;
        ElectroShot();
        yield return new WaitForSeconds(0.6f);
        if (dead) yield break;
        ElectroShot();
        currentAttackCooldown = attackCooldown + Random.Range(-0.5f, 1f);
    }
    public void AquaShot()
    {
        GameObject newShot = Instantiate(aquaCircleShot, transform.position + new Vector3(0, 0, 0), transform.rotation);
        newShot.GetComponent<FishShot>().moveDirection = new Vector2(0, 1f);
        newShot = Instantiate(aquaCircleShot, transform.position + new Vector3(0, 0, 0), transform.rotation);
        newShot.GetComponent<FishShot>().moveDirection = new Vector2(0, -1f);
        newShot = Instantiate(aquaCircleShot, transform.position + new Vector3(0, 0, 0), transform.rotation);
        newShot.GetComponent<FishShot>().moveDirection = new Vector2(1, 0f);
        newShot = Instantiate(aquaCircleShot, transform.position + new Vector3(0, 0, 0), transform.rotation);
        newShot.GetComponent<FishShot>().moveDirection = new Vector2(-1, 0f);
    }
    public void ElectroShot()
    {
        GameObject newShot = Instantiate(electroBall, transform.position + new Vector3(0, 0, 0), transform.rotation);
    }
    protected override void Die()
    {
        if (!dead)
        {
            Debug.Log($"Die() called with currentHP = {currentHP}\n{System.Environment.StackTrace}", this);
            rb.simulated = false;
            dead = true;
            StartCoroutine(DieRoutine());
        }
    }
    protected override IEnumerator DieRoutine()
    {
        yield return new WaitForSeconds(2f);
        Instantiate(deathDust, transform.position, transform.rotation);
        GameController.gameController.bossDefeated = true;
        PlayerPrefs.SetInt("GameCompleted", PlayerPrefs.GetInt("GameCompleted") + 1);
        PlayerPrefs.Save();
        // he supposed to disappear on kill
        transform.position += new Vector3(10000, 1000, 0);
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Ending");
        gameObject.SetActive(false);
        yield break;
    }
    public IEnumerator Dash()
    {
        yield return new WaitForSeconds(0.5f);
        moveSpeed = moveSpeed * 3;
        while (moveSpeed > ogMoveSpeed)
        {
            moveSpeed -= Time.deltaTime * ogMoveSpeed * 2;
            yield return null;
        }
        moveSpeed = ogMoveSpeed;
    }
}
