using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float timeElpsed;

    public bool stopTime = false;

    [SerializeField] TextMeshProUGUI timerText;

    public static List<string> _times = new List<string>();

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

            timerText.text = GetTimer();
        }
    }

    string GetTimer()
    {
        string result;

        int minutes = Mathf.FloorToInt(timeElpsed / 60f);
        int seconds = Mathf.FloorToInt(timeElpsed % 60f);
        int milliseconds = Mathf.FloorToInt((timeElpsed * 1000f) % 1000f);
        
        result = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);

        return result;
    }
}
