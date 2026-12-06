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
    public bool paused;
    public bool inWheel;
    private AudioSource aud;
    private Coroutine currentMusic;

    void Awake()
    {
        gameController = this;
    }
    void Start()
    {
        aud = GetComponent<AudioSource>();
    }
    void Update()
    {
        if (Input.GetButtonDown("Pause") && !PlayerController.playerController.frozen && !inWheel)
        {
            if (paused) Unpause();
            else Pause();
        }
        if (Input.GetKeyDown(KeyCode.H))
            OpenWheelScreen();
        /* if (!aud.isPlaying && currentMusic == null && !chasing)
            currentMusic = StartCoroutine(ChangeSong(shuffledSongs[UnityEngine.Random.Range(0, shuffledSongs.Length)])); */
    }
    public IEnumerator ChangeSong(AudioClip songToSwitchTo, bool useTransitions = true)
    {
        if (useTransitions)
        {
            while (aud.volume > 0)
            {
                aud.volume -= 0.1f;
                yield return new WaitForSeconds(0.1f);
            }
            aud.volume = 0;
        }
        aud.clip = songToSwitchTo;
        aud.Play();
        if (useTransitions)
        {
            while (aud.volume < 1)
            {
                aud.volume += 0.1f;
                yield return new WaitForSeconds(0.1f);
            }
            aud.volume = 1;
        }
        currentMusic = null;
    }
    public void OpenWheelScreen()
    {
        wheelScreen.SetActive(true);
        Time.timeScale = 0;
        inWheel = true;
    }
    public void GameEnd()
    {
        aud.Stop();
        aud.enabled = false;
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
}
