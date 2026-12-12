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
    public bool paused, inWheel, rushMusic;
    public AudioSource aud;
    public AudioClip mainSong, rushSong;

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

        if (rushMusic && aud.clip != rushSong)
        {
            aud.clip = rushSong;
            aud.Play();
        }
        else if (!rushMusic && aud.clip != mainSong)
        {
            aud.clip = mainSong;
            aud.Play();
        }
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
