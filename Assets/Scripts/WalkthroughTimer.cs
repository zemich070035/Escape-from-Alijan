using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkthroughTimer : MonoBehaviour
{
    public static float time;
    public static string endingTime;

    private static IEnumerator TimerCoroutine()
    {
        while (MainDoor.locks > 0)
        {
            time += Time.deltaTime;

            yield return null;
        }

        var endingTimeInSeconds = Convert.ToSingle(Math.Round(Convert.ToDouble(time), 3));

        float minutes;
        float seconds;
        //float milliseconds;

        if (endingTimeInSeconds >= 60f)
        {
            minutes = (float)Math.Truncate(endingTimeInSeconds / 60f);

            seconds = (float)endingTimeInSeconds - (float)(Math.Truncate(endingTimeInSeconds / 60f)) * 60f;

            //milliseconds = endingTimeInSeconds - (int)endingTimeInSeconds;

            if (seconds < 10)
                endingTime = minutes + ":0" + seconds;
            else
                endingTime = minutes + ":" + seconds;
        }
        else
        {
            seconds = (float)endingTimeInSeconds - (float)(Math.Truncate(endingTimeInSeconds / 60f)) * 60f;

            if (seconds < 10)
                endingTime = "0:0" + seconds;
            else
                endingTime = "0:" + seconds;
        }
    }
    
    private void Start()
    {
        StartCoroutine(TimerCoroutine());
    }

    private void Update()
    {
        Debug.Log(Convert.ToSingle(Math.Round(Convert.ToDouble(time), 3)));
    }
}
