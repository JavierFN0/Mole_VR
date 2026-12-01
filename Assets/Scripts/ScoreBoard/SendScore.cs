using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
//using System.Collections.Generic;

public class SendScore : MonoBehaviour
{
    [SerializeField] private NetworkConfig server;
    private int score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void SendScoreFunc()
    {
        if (server.IsOnline)
        {
            score = GetComponent<Score>().GetScore();
            NetworkConfig.ScoreDTO result = new NetworkConfig.ScoreDTO();
            result.score = score;
            result.email = server.Email;
            StartCoroutine(SendScoreCoroutine(result, server.apiURL));
        }
    }
    
    private IEnumerator SendScoreCoroutine(NetworkConfig.ScoreDTO scor, string direcc)
    {
        using (UnityWebRequest webRequest = new UnityWebRequest(direcc+"/api/scores", "POST"))
        {
            string jsonFromNewton = JsonConvert.SerializeObject(scor, Formatting.Indented);
            
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonFromNewton);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");
            
            //yield return null;
            yield return webRequest.SendWebRequest();
            Debug.Log(jsonFromNewton);
            
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Puntuacio enviada");
            }
            else
            {
                Debug.LogError("Error en enviar dades POST: " + webRequest.error);
            }
            
        }
    }
}
