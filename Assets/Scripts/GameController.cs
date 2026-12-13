using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    public static GameController gameController { get; private set; }
    public GameObject pauseScreen;
    public GameObject wheelScreen;
    public bool paused, inWheel, rushMusic, bossMode, bossIntroPlayed, bossDefeated;
    public AudioSource aud;
    public AudioClip rushSong, bossSongStart, bossSongLoop;
    public AudioClip[] mainSongs;
    public int currentSong;
    public TMP_Text guideText;
    public Animator guideTextAnimator;
    public Image tinter1;
    public SpriteRenderer tinter2;

    void Awake()
    {
        gameController = this;
    }
    void Start()
    {
        aud = GetComponent<AudioSource>();
        if (PlayerPrefs.GetInt("GameCompleted") == 0) StartCoroutine(StartGuide());
    }
    void Update()
    {
        if (Input.GetButtonDown("Pause") && !PlayerController.playerController.frozen && !inWheel && !bossMode)
        {
            if (paused) Unpause();
            else Pause();
        }
        if (!bossDefeated)
        {
            if (!bossMode)
            {
                if (rushMusic && aud.clip != rushSong)
                {
                    aud.clip = rushSong;
                    aud.Play();
                }
                else if (!rushMusic && aud.clip != mainSongs[currentSong])
                {
                    aud.clip = mainSongs[currentSong];
                    aud.Play();
                }
            }
            else if (bossMode && !bossIntroPlayed && aud.clip != bossSongStart)
            {
                aud.clip = bossSongStart;
                aud.Play();
            }
            else if (bossMode && bossIntroPlayed && aud.clip != bossSongLoop)
            {
                aud.clip = bossSongLoop;
                aud.Play();
            }
        }
        else
        {
            aud.clip = null;
        }
    }
    public void OpenWheelScreen()
    {
        wheelScreen.SetActive(true);
        Time.timeScale = 0;
        inWheel = true;
    }
    public void Pause()
    {
        paused = true;
        Time.timeScale = 0;
        pauseScreen.SetActive(true);
    }
    public void Unpause()
    {
        paused = false;
        Time.timeScale = 1;
        pauseScreen.SetActive(false);
    }
    public IEnumerator StartGuide()
    {
        yield return new WaitForSeconds(3.5f);
        guideText.gameObject.SetActive(true);
        guideText.text = "Press E to attack";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        guideText.text = "Press Q to defend";
        guideTextAnimator.SetTrigger("ShowUp");
        yield return new WaitForSeconds(3.5f);
        guideText.text = "Gain MP to spin the ability wheel";
        guideTextAnimator.SetTrigger("ShowUp");
        yield break;
    }
    public IEnumerator SetNewTint(Color newTintFull, Color newTintWater)
    {
        Color startColor = tinter1.color;
        float elapsed = 0f;
        while (elapsed < 1)
        {
            elapsed += Time.deltaTime;
            tinter1.color = Color.Lerp(startColor, newTintFull, elapsed / 1);
            tinter2.color = Color.Lerp(startColor, newTintWater, elapsed / 1);
            yield return null;
        }
        tinter1.color = newTintFull;
        tinter2.color = newTintWater;
    }
    public IEnumerator StartBoss()
    {
        bossMode = true;
        bossIntroPlayed = false;
        yield return new WaitForSeconds(34.955f);
        bossIntroPlayed = true;
    }
}
