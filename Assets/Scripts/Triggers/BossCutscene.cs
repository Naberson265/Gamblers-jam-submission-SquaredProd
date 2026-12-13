using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class BossCutscene : MonoBehaviour
{
    public Collider2D collide;
    public CameraController cam;
    public TMP_Text guideText;
    public Animator guideTextAnimator;
    public GameObject boss;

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
        yield return new WaitForSeconds(3.5f);
        guideText.gameObject.SetActive(true);
        guideText.text = "Before you can reach the treasure...";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        guideText.text = "you must remove the effects of the wizard's potion.";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        guideText.text = "You have to kill the physical manifestation of your desire to gamble.";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        guideText.text = "You must conquer the addiction using the moves you have acquired.";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        guideText.text = "It will use your own moves against you. Get ready.";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        guideText.text = "MP now is permanently rising!";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(2f);
        PlayerController.playerController.frozen = false;
        boss.SetActive(true);
        yield return new WaitForSeconds(12f);
        GameController.gameController.bossIntroPlayed = true;
        Destroy(gameObject);
    }
}
