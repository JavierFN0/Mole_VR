using UnityEngine;
using UnityEngine.SceneManagement;

public class UIPauseMenu : MonoBehaviour
{
    [SerializeField] GameObject menu;
    [SerializeField] GameObject gameManager;

    public void SubmitScore()
    {
        gameManager.GetComponent<Score>().SetScore();
        gameManager.GetComponent<SendScore>().SendScoreFunc();
        GetComponent<UIActions>().MoveTo("GameOver");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && SceneManager.GetActiveScene().name == "Level1")
        {
            toggleMenu();
        }
    }

    private void toggleMenu()
    {
        CursorToggle();
        menu.SetActive(!menu.activeSelf);
    }

    private void CursorToggle()
    {
        if (Cursor.visible)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        
    }
}
