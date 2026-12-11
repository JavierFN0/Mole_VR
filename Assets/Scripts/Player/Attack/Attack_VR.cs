using System.Collections;
using UnityEngine;

public class Attack_VR : MonoBehaviour
{
    public GameObject punch_r;
    public GameObject punch_l;
    private bool punching = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!punching)
        {
            if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
            {
                StartCoroutine(SummonPunch(punch_r));
            }
            if (OVRInput.GetDown(OVRInput.RawButton.LIndexTrigger))
            {
                StartCoroutine(SummonPunch(punch_l));
            } 
        }
    }

    IEnumerator SummonPunch(GameObject punch)
    {
        punching = true;
        punch.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        punch.SetActive(false);
        punching = false;
    }
}
