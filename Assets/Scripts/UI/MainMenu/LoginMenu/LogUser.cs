using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;
using Newtonsoft.Json;

public class LogUser : MonoBehaviour
{
    [SerializeField] private NetworkConfig server;
    [SerializeField] private TMP_InputField _nameInput;
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_Text _errorMessage;
    [SerializeField] private Button _submitButton;
    
    private NetworkConfig.UserDTO _userNow = new NetworkConfig.UserDTO();
    
    private void Start()
    {
        _errorMessage.text = "";
    }

    private void Awake()
    {
        _submitButton.onClick.AddListener(OnSubmitClicked);
    }

    private void OnSubmitClicked()
    {
        string name = _nameInput.text;
        string mail = _emailInput.text;

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(mail))
        {
            Debug.Log("ERROR: Omple tot els camps");
            _errorMessage.text = "ERROR: Omple tot els camps";
            return;
        }
        if (!mail.Contains("@"))
        {
            Debug.Log("ERROR: Format de correu incorrecte");
            _errorMessage.text = "ERROR: Format de correu incorrecte";
            return;
        }
        
        SendUserFunc(mail, name);
    }

    private void SendUserFunc(string email, string name)
    {
        _errorMessage.text = "";
        server.Name = name;
        server.Email = email;
        if (!server.IsOnline)
        {
            GetComponent<UIMainMenu>().LeaveLogin();
            
        }else
        {
            StartCoroutine("SendUserCoro");
        }
    }

    private IEnumerator SendUserCoro()
    {
        using (UnityWebRequest webRequest = new UnityWebRequest(server.apiURL+"/api/register", "POST"))
        {
            string jsonFromNewton = JsonConvert.SerializeObject(_userNow, Formatting.Indented);
            
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonFromNewton);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");
            
            yield return webRequest.SendWebRequest();
            Debug.Log(jsonFromNewton);
            
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Funciona POST register");
                GetComponent<UIMainMenu>().LeaveLogin();
            }
            else
            {
                Debug.LogError("Error en enviar dades POST: " + webRequest.error);
            }
            
        }
    }
}
