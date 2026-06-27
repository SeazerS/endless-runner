using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore;
    }

    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene"); //SCENE NAME
    }

    public void OpenSettings()
    {
        Debug.Log("Settings açýlacak");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

