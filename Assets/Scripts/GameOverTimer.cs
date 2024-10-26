using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class GameOverTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private float timerTime;
    [SerializeField] private float timerSpeed;

    public static EventHandler gameOver;

    // Start is called before the first frame update
    void Start()
    {
        timerText = this.gameObject.GetComponent<TMP_Text>();
        timerTime = 10.0f;
        timerSpeed = 0.01f;
    }

    public void StartTimer()
    {
        StartCoroutine(TimeLeft());
    }

    public void StopTimer()
    {
        StopCoroutine(TimeLeft());
    }

    // Timer controller
    // IF TIME ZERO TRIGGER GAME OVER EVENT
    IEnumerator TimeLeft()
    {
        timerText.text = Math.Round(timerTime, 2).ToString();
        yield return new WaitForSeconds(timerSpeed);
        timerTime -= 0.01f;
    }
}
