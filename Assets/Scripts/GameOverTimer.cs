using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;

public class GameOverTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private float timerTime;
    [SerializeField] private float gameOverTimerTime;
    [SerializeField] private float timerSpeed;
    [SerializeField] private bool timerReachedZero;
    private IEnumerator coroutine;

    public static EventHandler GameOver;

    // Start is called before the first frame update
    void Start()
    {
        coroutine = TimeLeft();
        timerText = this.gameObject.GetComponentInChildren<TMP_Text>();
        ResetTimer();
        timerSpeed = 0.01f;
        timerReachedZero = false;
    }

    private void ResetTimer()
    {
        timerTime = gameOverTimerTime;
    }

    public void StartTimer()
    {
        ResetTimer();
        StartCoroutine(coroutine);
    }

    public void StopTimer()
    {
        UnityEngine.Debug.Log("Stop GameOver Timer");
        StopCoroutine(coroutine);
    }

    // Timer controller
    // IF TIME ZERO TRIGGER GAME OVER EVENT
    IEnumerator TimeLeft()
    {
        while (!timerReachedZero)
        {
            timerText.text = Math.Round(timerTime, 0).ToString();
            yield return new WaitForSeconds(timerSpeed);
            timerTime -= 0.01f;

            if (timerTime <= 0.0f)
            {
                timerTime = 0.0f;
                timerReachedZero = true;
                GameOver?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
