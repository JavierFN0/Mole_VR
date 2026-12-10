using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Microsoft.MixedReality.Toolkit.Experimental.UI;
using UnityEngine.InputSystem;

public class VirtualKeyboardHandler : MonoBehaviour
{
    public NonNativeKeyboard keyboard;
    public TMP_InputField separateInputField;

    bool isTextSubmitt;

    private void OnEnable()
    {
        keyboard.OnTextSubmitted += HandleTextSubmitted;
        keyboard.OnTextUpdated += HandleTextUpdated;
    }
    private void OnDisable()
    {
        keyboard.OnTextSubmitted -= HandleTextSubmitted;
        keyboard.OnTextUpdated -= HandleTextUpdated;
    }

    public void TargetInput(string inputname)
    {
        separateInputField = GameObject.Find(inputname).GetComponent<TMP_InputField>();
    }

    void HandleTextSubmitted(object sender, EventArgs args)
    {
        isTextSubmitt = true;
        string capturedText = keyboard.InputField.text;
        separateInputField.text = capturedText;
    }

    void HandleTextUpdated(string text)
    {
        if (!isTextSubmitt && separateInputField != null)
        {
            separateInputField.text = text;
            Debug.Log("TextUpdated");
        }
        
        isTextSubmitt = false;
    }
}
