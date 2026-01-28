using UnityEngine;

public class FinishLIne : MonoBehaviour
{
    public GameObject car;
    public TimerScript Timer;
    public TMPro.TMP_Text resultText;

    private bool Finished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject != car) return;

        Timer.finished = true;
        Debug.Log("Finish Line bereikt!");

        if (Timer.timerEnded)
            Timer.timerText.text = "You Lose!!";
        else
            Timer.timerText.text = "You win! :D";


        Timer.finished = !Timer.timerEnded;
    }
}


