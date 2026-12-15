using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundManagement : MonoBehaviour
{
    [SerializeField] private GameObject uiManager;
    [SerializeField] private int duration = 15;
    public int timeRemaining;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        timeRemaining = duration;
        Invoke ( "_tick", 1f );
    }

    private void _tick()
    {
        timeRemaining -= 1;
        uiManager.GetComponent<UIGameplay>().UpdateTime(timeRemaining);
        if(timeRemaining > 0) {
            Invoke ( "_tick", 1f );
        }
        else
        {
            GetComponent<Score>().SetScore();
            GetComponent<SendScore>().SendScoreFunc();
            SceneManager.LoadSceneAsync("GameOver");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    
}
