using Unity.VisualScripting;
using UnityEngine;

public class ObjectCounter : MonoBehaviour
{
    [SerializeField] private Score score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Object")
        {
            score.AddScore(1);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Object")
        {
            score.MinusScore(1);
        }
    }
}
