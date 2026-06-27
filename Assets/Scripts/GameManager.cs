using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isGameOver = false;

    public int coins = 0;

    public TMP_Text coinCounterText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Application.targetFrameRate = 60;
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        int finalScore = ScoreManager.Instance.GetScoreInt();
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (finalScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", finalScore);
        }

        Time.timeScale = 0f;
        UIManager.Instance.ShowGameOverPanel();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void AddCoins(int amount)
    {
        coins += amount;

        if (coinCounterText != null)
            coinCounterText.text = "Coins: " + coins;
    }
}
