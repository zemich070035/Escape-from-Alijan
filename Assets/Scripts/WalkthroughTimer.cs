using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkthroughTimer : MonoBehaviour
{
    public static float time;
    public static float endingTime;

    private static IEnumerator TimerCoroutine()
    {
        while (MainDoor.locks > 0)
        {
            time += Time.deltaTime;

            yield return null;
        }

        endingTime = Convert.ToSingle(Math.Round(Convert.ToDouble(time), 3));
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
