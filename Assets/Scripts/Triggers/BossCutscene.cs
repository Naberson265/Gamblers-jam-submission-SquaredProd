using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class BossCutscene : MonoBehaviour
{
    public Collider2D collide;
    public CameraController cam;
    public GameObject boss;

    void Start()
    {
        cam = FindFirstObjectByType<CameraController>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            cam.bossMode = true;
            collide.enabled = false;
            GameController.gameController.bossMode = true;
            PlayerController.playerController.frozen = true;
            StartCoroutine(BossStarting());
        }
    }
    IEnumerator BossStarting()
    {
        GameController gc = GameController.gameController;
        yield return new WaitForSeconds(3.5f);
        gc.guideText.gameObject.SetActive(true);
        gc.guideText.text = "Before you can reach the treasure...";
        gc.guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        gc.guideText.text = "you must remove the effects of the wizard's potion.";
        gc.guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        gc.guideText.text = "You have to kill the physical manifestation of your desire to gamble.";
        gc.guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        gc.guideText.text = "You must conquer the addiction using the moves you have acquired.";
        gc.guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        gc.guideText.text = "It will use your own moves against you. Get ready.";
        gc.guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        gc.guideText.text = "MP now is permanently rising!";
        gc.guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(2f);
        PlayerController.playerController.frozen = false;
        boss.SetActive(true);
        // idk lazy fix
        transform.position += new Vector3(1000, 1000, 0);
        yield return new WaitForSeconds(12f);
        gc.bossIntroPlayed = true;
        Destroy(gameObject);
    }
}
