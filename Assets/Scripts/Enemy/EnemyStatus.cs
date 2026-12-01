using System;
using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    GameObject gameManager;
    private int value = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.GetComponent<Score>().AddScore(value);
        }
    }
}
