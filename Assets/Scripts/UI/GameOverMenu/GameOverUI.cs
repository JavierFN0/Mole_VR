using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject leaderboard;
    [SerializeField] private GameObject userscore;
    [SerializeField] private GameObject scorePrefab;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void PrintPlayers(List<NetworkConfig.UserGameDTO> players)
    {
        foreach (NetworkConfig.UserGameDTO player in players)
        {
            GameObject scoreIterate = Instantiate(scorePrefab, leaderboard.transform);
            scoreIterate.GetComponent<TMP_Text>().text = $"{player.username}: {player.score} points";
        }
    }

    public void PrintPlayerScore(string name, int score)
    {
        userscore.GetComponent<TMP_Text>().text = $"{name}: {score} points";
    }

}
