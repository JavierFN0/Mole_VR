using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Microsoft.MixedReality.Toolkit.Experimental.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class VirtualKeyboardHandler : MonoBehaviour
{
    public NonNativeKeyboard keyboard;
    public TMP_InputField separateInputField;
    public TMP_InputField email;
    public TMP_InputField name;
    public Focusable current;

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

    public void TargetEmail()
    {
        separateInputField = email;
    }
    public void TargetName()
    {
        separateInputField = name;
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
