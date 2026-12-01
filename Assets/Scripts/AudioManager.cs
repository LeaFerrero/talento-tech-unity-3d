using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource buttonAudioSource;
    [SerializeField] private AudioSource hiccupAudioSource;    
    [SerializeField] private AudioSource jumpAudioSource;
    [SerializeField] private AudioSource ufoLiftAudioSource;
    [SerializeField] private AudioSource gameOverAudioSource;
    [SerializeField] private AudioSource songAudioSource;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private AudioClip hiccupSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip ufoLiftSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip song;
    [SerializeField] private GameManager gameManager;


    private void Start()
    {
        if (gameManager.GetSceneIndex() > 1)
        {
            PlaySong();
        }
    }   
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) 
        {
            ToggleSoundEffects();
        }

        if (Input.GetKeyDown(KeyCode.N))
        {
            ToggleSong();
        }
    }
    private void ToggleSoundEffects()
    {
        jumpAudioSource.mute = !jumpAudioSource.mute;
        buttonAudioSource.mute = !buttonAudioSource.mute;
        hiccupAudioSource.mute = !hiccupAudioSource.mute;
        gameOverAudioSource.mute = !gameOverAudioSource.mute;
    }
    private void ToggleSong()
    {
        songAudioSource.mute = !songAudioSource.mute;
    }

    public void PlayHiccupSound()
    {
        hiccupAudioSource.clip = hiccupSound;
        hiccupAudioSource.Play();
    }

    public void PlayJumpSoud()
    {
        jumpAudioSource.clip = jumpSound;
        jumpAudioSource.Play();
    }

    public void PlayUfoLiftSound()
    {
        ufoLiftAudioSource.clip = ufoLiftSound;
        ufoLiftAudioSource.Play();
    }

    public void PlayButtonSound()
    {
        buttonAudioSource.clip = buttonSound;
        buttonAudioSource.Play();
    }

    public void PlayGameOverSound()
    {
        gameOverAudioSource.clip = gameOverSound;
        gameOverAudioSource.Play();
    }

    public void PlaySong()
    {
        if (songAudioSource != null)
        {
            songAudioSource.clip = song;
            songAudioSource.Play();
        }
    }
}
