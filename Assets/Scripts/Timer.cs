using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private float timerTime;
    [SerializeField] private float timerSpeed;
    [SerializeField] private bool stopTimer;

    // Start is called before the first frame update
    void Start()
    {
        timerText = this.gameObject.GetComponent<TMP_Text>();
        timerTime = 0.0f;
        timerSpeed = 1.0f;
        stopTimer = false;
        StartCoroutine(TimeLeft());
    }

    // Timer controller
    IEnumerator TimeLeft()
    {
        while (!stopTimer)
        {
            timerText.text = "Timer: " + Math.Round(timerTime, 2).ToString();
            yield return null;
            timerTime += Time.deltaTime * timerSpeed;
        }
        timerText.text = "0";
        Debug.Log("Time reached zero!");
    }
}
