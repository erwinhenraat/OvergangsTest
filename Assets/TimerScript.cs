using System;
using UnityEngine;
using TMPro;
public class TimerScript : MonoBehaviour
{
    public float targetTime = 10.0f;
    public TMP_Text timerText;

    public bool timerEnded = false;
    public bool finished = false;

    void Update()
    {
        if (timerEnded) return;

        targetTime -= Time.deltaTime;

        if (targetTime <= 0.0f)
        {
            targetTime = 0.0f;
            timerEnded = true;
            finished = true;
            timerText.text = "Time is up :D";
        }
        else
        {
            timerText.text = Mathf.Ceil(targetTime).ToString();
        }
    }
}





