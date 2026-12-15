using System.Collections;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class MatchManagement : MonoBehaviour
{
    [SerializeField] private Score score;
    [SerializeField] private GameObject uiManager;
    [SerializeField] private int duration = 0;
    [SerializeField] private GameObject quitButton;
    [SerializeField] private NetworkConfig server;
    public int timeRemaining;
    public bool gameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        timeRemaining = duration;
        Invoke ( "_tick", 1f );
    }

    private void _tick()
    {
        timeRemaining += 1;
        uiManager.GetComponent<UIGameplay>().UpdateTime(timeRemaining);
        if (score.GetScore() == 5)
        {
            gameOver = true;
            quitButton.SetActive(true);
            score.SetScore();

        }
        if (!gameOver)
        {
            Invoke ( "_tick", 1f );
        }
    }

    public void ExitGame()
    {
        GetComponent<SendScore>().SendScoreFunc();
        StartCoroutine(SendTimeCoroutine(server.apiURL));
    }
    
    private IEnumerator SendTimeCoroutine(string direcc)
    {
        using (UnityWebRequest webRequest = new UnityWebRequest(direcc+"/api/times", "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(timeRemaining.ToString());
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");
            
            yield return new WaitForSeconds(0.1f);
            //yield return webRequest.SendWebRequest();
            
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Puntuacio enviada");
            }
            else
            {
                Debug.LogError("Error en enviar dades POST: " + webRequest.error);
            }
            
        }
        Application.Quit();
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
