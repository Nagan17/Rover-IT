using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float timeElpsed;

    public bool stopTime = false;

    [SerializeField] TextMeshProUGUI timerText;

    // Update is called once per frame
    void Update()
    {
        StartTimer();
    }

    void StartTimer() 
    {
        if(stopTime != true)
        {
            timeElpsed += Time.deltaTime;

            int minutes = Mathf.FloorToInt(timeElpsed / 60f);
            int seconds = Mathf.FloorToInt(timeElpsed % 60f);
            int milliseconds = Mathf.FloorToInt((timeElpsed * 1000f) % 1000f);

            timerText.text = string.Format("{0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);
        }
    }
}
