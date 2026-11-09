using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject languageMenu;

    private bool isPaused = false;

    public void BeginGame()
    {
        isPaused = false;
        Time.timeScale = 1;
        SceneManager.LoadScene("TheFleshRoom");
    }

    public void ReturnToMenu()
    {
        isPaused = false;
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenuScene");
    }

    public void Restart()
    {
        isPaused = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OpenLanguageMenu()
    {
        isPaused = false;
        Time.timeScale = 1;
        languageMenu.SetActive(true);
    }

    public void CloseLanguageMenu()
    {
        isPaused = false;
        Time.timeScale = 1;
        languageMenu.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Game is quitting...");
        Application.Quit();
    }

    public void PauseGame(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isPaused = !isPaused;
            languageMenu.SetActive(isPaused); // Show/hide language menu when paused

            if (isPaused)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }

            Time.timeScale = isPaused ? 0 : 1; // Toggle pause
        }
    }
}
