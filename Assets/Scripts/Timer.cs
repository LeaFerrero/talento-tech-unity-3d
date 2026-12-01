using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private int startMinutes = 1;
    [SerializeField] private int startSeconds = 00;
    [SerializeField] private HUD hud;
    [SerializeField] private GameManager gameManager;
    private bool isRunning = true;
    private float remainingTime;
    private int remainingMinutes;
    private int remainingSeconds;

    private void Start()
    {
        remainingTime = startMinutes * 60 + startSeconds;  
        isRunning = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (isRunning)
        {
            remainingTime -= Time.deltaTime;
            remainingMinutes = (int)(remainingTime / 60);
            remainingSeconds = (int)(remainingTime % 60);
            if (remainingTime <= 0f)
            {
                remainingTime = 0f;
                isRunning = false;
                TimerFinished();
            }

            hud.UpdateTimerUi(remainingMinutes, remainingSeconds);
        }

    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void AddSeconds(float secondsAdded)
    {
        remainingTime += secondsAdded;
    }

    private void TimerFinished()
    {
        gameManager.GameOver();
    }
}
