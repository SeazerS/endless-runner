using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI CoinTexT;

   

    void Awake()
    {
        Instance = this;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void ShowGameOverPanel()
    {
        int finalScore = ScoreManager.Instance.GetScoreInt();
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        int level = LevelManager.Instance.currentLevel;
        int coinTexT = GameManager.Instance.coins;
        

        scoreText.text = "Score: " + finalScore;
        highScoreText.text = "High Score: " + highScore;
        levelText.text = "Level: " + level;
        CoinTexT.text = "Coin: " + coinTexT;


        

        gameOverPanel.SetActive(true);
    }
}


