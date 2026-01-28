using System;
using UnityEngine;
using TMPro;
public class Timer : MonoBehaviour
{
    public float targetTime = 10.0f;
    private TMP_Text timerText;

    void Start()
    {
        timerText = GetComponent<TMP_Text>();
    }
    void Update()
    {
        targetTime -= Time.deltaTime;

        if (targetTime <= 0.0f)
        {
            targetTime = 0.0f;
            TimerEnded();
        }
        if (targetTime >= 0.0f)
        {
            timerText.text = "Time Left: " + Mathf.Ceil(targetTime).ToString() + "s";
        }
    }



    void TimerEnded()
    {
        Debug.Log("Timer is up :D");
        timerText.text = "Timer is up :D";
    }
}

