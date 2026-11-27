using UnityEngine;
using UnityEngine.SceneManagement;

// main menu buttons
public class MainMenu : MonoBehaviour
{
    public string firstLevel = "Level 1";

    void Start()
    {
        // show the mouse again
        Cursor.lockState = CursorLockMode.None;
        // in case we came from pause
        Time.timeScale = 1;
    }

    // play button
    public void PlayGame()
    {
        SceneManager.LoadScene(firstLevel);
    }

    // quit only works in a build
    public void QuitGame()
    {
        Application.Quit();
    }
}
