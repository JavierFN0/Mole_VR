using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIMainMenu : MonoBehaviour
{
    [SerializeField] GameObject loginMenu;
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject leaderboard;
    [SerializeField] GameObject scorePrefab;

    public void LeaveLogin()
    {
        loginMenu.SetActive(false);
        mainMenu.SetActive(true);
        PrintPlayers();
    }
    
    private void PrintPlayers()
    {
        List<NetworkConfig.UserGameDTO> players = GetComponent<ScoreBoard>().GetPlayers();
        foreach (NetworkConfig.UserGameDTO player in players)
        {
            GameObject scoreIterate = Instantiate(scorePrefab, leaderboard.transform);
            scoreIterate.GetComponent<TMP_Text>().text = $"{player.username}: {player.score} points";
        }
    }
}
