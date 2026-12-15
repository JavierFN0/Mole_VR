using UnityEngine;

public class Score : MonoBehaviour
{
    [SerializeField] private NetworkConfig server;
    [SerializeField] private GameObject uiManager;
    [SerializeField] private int score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
        //InvokeRepeating("TestingScore", 0, 1);
    }

    // Update is called once per frame
    public int GetScore()
    {
        return score;
    }
    public void SetScore()
    {
        server.Score = score;
        uiManager.GetComponent<UIGameplay>().UpdateScore(score);
    }

    public void AddScore(int added)
    {
        score += added;
        uiManager.GetComponent<UIGameplay>().UpdateScore(score);
    }
    public void MinusScore(int removed)
    {
        score -= removed;
        uiManager.GetComponent<UIGameplay>().UpdateScore(score);
    }

    private void TestingScore()
    {
        score++;
    }
}
