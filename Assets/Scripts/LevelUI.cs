using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelUI : MonoBehaviour
{
    public TextMeshProUGUI levelText;

    void Update()
    {
        levelText.text = "Level: " + LevelManager.Instance.currentLevel.ToString();
    }
}
