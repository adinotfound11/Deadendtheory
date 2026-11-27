using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// counts fuses and does win and lose
public class GameManager : MonoBehaviour
{
    // so other scripts can reach this
    public static GameManager instance;

    // level to load after winning
    public string nextScene;
    public TextMeshProUGUI fuseText;
    public GameObject winScreen;
    public GameObject loseScreen;
    public bool gameOver = false;

    bool won = false;
    int fuses = 0;
    int totalFuses = 0;

    void Awake()
    {
        instance = this;

        // time might still be frozen
        Time.timeScale = 1;
    }

    void Start()
    {
        // count all the fuses in the level
        totalFuses = FindObjectsByType<Collectible>().Length;
        ShowFuses();
    }

    void Update()
    {
        // only works after the level ends
        if (gameOver == false)
        {
            return;
        }

        // R to restart
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // enter for next level if you won
        if (won && Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene(nextScene);
        }
    }

    // fuse calls this when picked up
    public void CollectFuse()
    {
        fuses++;
        ShowFuses();
    }

    // the door checks this
    public bool HasAllFuses()
    {
        return fuses >= totalFuses;
    }

    public void Win()
    {
        // stop if the level already ended
        if (gameOver)
        {
            return;
        }

        gameOver = true;
        won = true;
        winScreen.SetActive(true);

        // freeze the game
        Time.timeScale = 0;
    }

    public void Lose()
    {
        // same as win
        if (gameOver)
        {
            return;
        }

        gameOver = true;
        loseScreen.SetActive(true);

        // freeze the game
        Time.timeScale = 0;
    }

    void ShowFuses()
    {
        if (HasAllFuses())
        {
            fuseText.text = "Find the exit!";
        }
        else
        {
            fuseText.text = "Fuses: " + fuses + " / " + totalFuses;
        }
    }
}
