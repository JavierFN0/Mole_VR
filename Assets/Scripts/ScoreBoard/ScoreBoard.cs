using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using UnityEngine.SceneManagement;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] private NetworkConfig server;
    private List<NetworkConfig.UserGameDTO> players;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        if (server.IsOnline)
        {
            StartCoroutine(GetRequestAsync());
            return;
        }
        players = new List<NetworkConfig.UserGameDTO>();
        if (SceneManager.GetActiveScene().name == "GameOver")
        {
            gameObject.GetComponent<GameOverUI>().PrintPlayerScore(server.Name, server.Score);
        }
    }
    
    private IEnumerator GetRequestAsync()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(server.apiURL+"/api/leaderboard"))
        {
            yield return webRequest.SendWebRequest();
            
            string resposta = webRequest.downloadHandler.text;
            
            players = JsonConvert.DeserializeObject<List<NetworkConfig.UserGameDTO>>(resposta);
            Debug.Log("Llista de jugadors recibida y procesada:");
            foreach (NetworkConfig.UserGameDTO player in players)
            {
                Debug.Log($"- Nom: {player.username} | Correu: {player.email} | Puntuacio: {player.score}");
            }
        }
        if (SceneManager.GetActiveScene().name == "GameOver")
        {
            gameObject.GetComponent<GameOverUI>().PrintPlayers(players);
            gameObject.GetComponent<GameOverUI>().PrintPlayerScore(server.Name, server.Score);
        }
    }

    public List<NetworkConfig.UserGameDTO> GetPlayers()
    {
        return players;
    }
}
