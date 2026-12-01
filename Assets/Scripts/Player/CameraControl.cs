using System;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] private float sensitivity = 5f;
    private float rotationY = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        rotationY -= mouseY;
        rotationY = Math.Clamp(rotationY, -20f, 30f);
        transform.parent.Rotate(new Vector3(0, mouseX*sensitivity, 0));
        transform.localRotation = Quaternion.Euler(rotationY, 0f, 0f);
    }

    public float GetSensitivity()
    {
        return sensitivity;
    }
}
