        using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private TMP_Text collectedWinesText;
    [SerializeField] private TMP_Text totalWinesText;
    [SerializeField] private TMP_Text timerMinutesText;
    [SerializeField] private TMP_Text timerSecondsText;

    // Start is called before the first frame update
    public void AddTotalCollectiblesToHUD(int totalWines)
    {
        totalWinesText.text = totalWines.ToString();
    }

    public void UpdateWinesUi(int collectedWines)
    {
        collectedWinesText.text = collectedWines.ToString();
    }

    public void UpdateTimerUi(int remainingMinutes, int remainingSeconds)
    {
        timerMinutesText.text = remainingMinutes.ToString("00");
        timerSecondsText.text = remainingSeconds.ToString("00");
    }
}
