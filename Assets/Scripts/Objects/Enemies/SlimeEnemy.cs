using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class SlimeEnemy : EnemyBase
{
    [Header("Additional")]
    public Animator enemyAnim;
    public Vector3 origin;
    public float moveSpeed = 1f;
    [SerializeField] private float acceleration = 60f;

    protected override void Awake()
    {
        base.Awake();
        origin = transform.position;
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    protected override void Update()
    {
        base.Update();
        if (dead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (bumpTime <= 0)
        {
            Vector2 toPlayer = (Vector2)PlayerController.playerController.transform.position - rb.position;
            Vector2 targetVelocity = Vector2.zero;
            if ((toPlayer.sqrMagnitude > 0.5f && toPlayer.sqrMagnitude < 25f) || moveSpeed < 0f)
            {
                targetVelocity = toPlayer.normalized * moveSpeed;
            }
            else
            {
                Vector2 toOrigin = (Vector2)origin - rb.position;
                if (toOrigin.sqrMagnitude > 0.5f || moveSpeed < 0f)
                {
                    targetVelocity = toOrigin.normalized * moveSpeed;
                }
            }
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }
    }
}
