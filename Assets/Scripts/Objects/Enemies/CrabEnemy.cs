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
    public float autoDistance = 3f;
    public AudioClip stepsSound;
    public Transform[] targets;
    public int currentTarget;

    protected override void Awake()
    {
        base.Awake();
        if (targets == null || targets.Length == 0) CreateDefaultTargets();
        StartCoroutine(WaitRandomSteps());
    }
    protected IEnumerator WaitRandomSteps()
    {
        yield return new WaitForSeconds(Random.Range(0f, 0.5f));
        aud.clip = stepsSound;
        aud.Play();
    }
    private void CreateDefaultTargets()
    {
        targets = new Transform[2];
        GameObject pointA = new GameObject(gameObject.name + "PointA");
        pointA.transform.position = transform.position + (new Vector3(-1, 0, 0) * autoDistance);
        targets[0] = pointA.transform;
        GameObject pointB = new GameObject(gameObject.name + "PointB");
        pointB.transform.position = transform.position + (new Vector3(1, 0, 0) * autoDistance);
        targets[1] = pointB.transform;
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    protected override void Update()
    {
        base.Update();
        if (bumpTime <= 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, targets[currentTarget].position, moveSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, targets[currentTarget].position) < 0.01f)
            {
                currentTarget++;
                if (currentTarget > targets.Length - 1) currentTarget = 0;
            }
        }
    }
}
