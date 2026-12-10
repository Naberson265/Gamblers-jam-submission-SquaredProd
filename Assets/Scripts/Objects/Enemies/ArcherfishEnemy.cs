using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class ArcherfishEnemy : EnemyBase
{
    [Header("Additional")]
    public Animator enemyAnim;
    public float timeBetweenPopups = 10f;
    private float timer = 1f;
    public float rangeToAppear = 7f;
    public GameObject fishBullet;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    protected override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;
        if (rangeToAppear > Vector2.Distance(transform.position, PlayerController.playerController.transform.position) && timer <= 0)
        {
            enemyAnim.SetTrigger("Shoot");
            Invoke(nameof(SpawnShot), 0.58f);
            timer = timeBetweenPopups;
        }
    }
    protected override IEnumerator DieRoutine()
    {
        CancelInvoke(nameof(SpawnShot));
        Instantiate(deathDust, transform.position, transform.rotation);
        gameObject.SetActive(false);
        yield break;
    }
    void SpawnShot()
    {
        Instantiate(fishBullet, transform.position, transform.rotation);
    }
}
