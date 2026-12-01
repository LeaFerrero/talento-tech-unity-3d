using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameIntro : MonoBehaviour
{
    public GameManager gameManager;
    public AudioManager audioManager;

    public void Continue()
    {
        audioManager.PlayButtonSound();
        gameManager.LoadNextSceneWithDelay(0.3f);
    }
}
