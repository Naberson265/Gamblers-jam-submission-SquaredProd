using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class CrabEnemy : EnemyBase
{
    [Header("Additional")]
    public Animator enemyAnim;
    public float moveSpeed = 1f;
    public AudioClip stepsSound;
    public GameObject[] targets;
    public int currentTarget;

    void Awake()
    {
        base.Awake();
    }
    void FixedUpdate()
    {
        base.FixedUpdate();
    }
    void Update()
    {
        base.Update();
        transform.position = Vector2.MoveTowards(transform.position, targets[currentTarget].position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, targets[currentTarget].position) < 0.01f)
        {
            // Reset the target position to the original object position.
            currentTarget++;
            if (currentTarget > targets.Length - 1) currentTarget = 0;
        }
    }
}