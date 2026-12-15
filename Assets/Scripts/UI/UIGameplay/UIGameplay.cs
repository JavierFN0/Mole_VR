using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIGameplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame

    public void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }

    public void UpdateTime(int time)
    {
        timeText.text = FormatTime(time);
    }

    private string FormatTime(int time)
    {
        string minutes = "0";
        string seconds = "0";
        int seconds_num = 0;
        int minutes_num = 0;
        while (time >= 60)
        {
            minutes_num++;
            time -= 60;
        }
        seconds_num = time;
        minutes = minutes_num.ToString();
        seconds = seconds_num.ToString();
        if (seconds_num < 10)
        {
            seconds = "0" + seconds_num;
        }
        return $"{minutes}:{seconds}";
    }
}
