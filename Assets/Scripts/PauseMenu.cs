using UnityEngine;
using UnityEngine.SceneManagement;

// esc to pause
public class PauseMenu : MonoBehaviour
{
    public GameObject pauseScreen;
    public string menuScene = "Main Menu";

    bool isPaused = false;

    void Update()
    {
        // game over already freezes time
        if (GameManager.instance.gameOver)
        {
            return;
        }

        // esc pauses and unpauses
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        // freeze game and show mouse
        isPaused = true;
        pauseScreen.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Resume()
    {
        // unfreeze and hide mouse
        isPaused = false;
        pauseScreen.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // main menu unfreezes the game
    public void QuitToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }

    // quit only works in a build
    public void QuitGame()
    {
        Application.Quit();
    }
}
