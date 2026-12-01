using System;
using TMPro;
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
        if (time >= 60)
        {
            minutes = $"{time / 60}";
            seconds = $"{(time % 60) * 60}";
        }
        else
        {
            seconds = $"{time}";
        }

        if (seconds.Length == 1)
        {
            seconds = "0" + seconds;
        }
        return $"{minutes}:{seconds}";
    }
}
