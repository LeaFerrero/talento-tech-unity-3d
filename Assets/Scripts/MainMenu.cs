using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameManager gameManager;
    public AudioManager audioManager;
    public void Play()
    {
        audioManager.PlayButtonSound();
        gameManager.StartGame(0.3f);
    }
    public void Exit()
    {
        audioManager.PlayButtonSound();
        gameManager.ExitGame();
    }
}
