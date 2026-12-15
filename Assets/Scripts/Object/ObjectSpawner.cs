using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject object_prefab;
    [SerializeField] private int object_count = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnObject());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnObject()
    {
        int u = 0;
        while (u < object_count)
        {
            Vector3 randomPos = new Vector3(Random.Range(10f, -10f), 0.5f, Random.Range(10f, -10f));
            Instantiate(object_prefab, randomPos, Quaternion.identity);
            u++;
        }
        yield return new WaitForSeconds(0.1f);
    }
}
