using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    int minutes;
    int seconds;
    int milliseconds;

    public float timeElpsed;

    public bool stopTime = false;

    [SerializeField] TextMeshProUGUI timerText;

    public static List<string> _times = new List<string>();

    // Update is called once per frame
    void Update()
    {
        StartTimer();
        ScoreManager.UpdateCurrentPlayerTime(minutes, seconds, milliseconds);
    }

    void StartTimer() 
    {
        if(stopTime != true)
        {
            timeElpsed += Time.deltaTime;

            timerText.text = GetTimer();
        }
    }

    string GetTimer()
    {
        string result;

         minutes = Mathf.FloorToInt(timeElpsed / 60f);
         seconds = Mathf.FloorToInt(timeElpsed % 60f);
         milliseconds = Mathf.FloorToInt((timeElpsed * 1000f) % 1000f);

        result = string.Format("{0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);

        return result;
    }
}
