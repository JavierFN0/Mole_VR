using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemy;
    [SerializeField] private float enemyLimit = 7;
    [SerializeField] private float _spawnInterval = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SummonEnemy", 2f, _spawnInterval);
    }

    void SummonEnemy()
    {
        if (GameObject.FindGameObjectsWithTag("Enemy").Length < enemyLimit)
        {
            Vector3 randomPos = new Vector3(Random.Range(10f, -10f), 0, Random.Range(10f, -10f));
            Instantiate(enemy, randomPos, Quaternion.identity);
        }
    }
}
