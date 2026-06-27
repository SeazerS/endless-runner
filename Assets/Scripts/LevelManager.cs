using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level Settings")]
    public int maxLevel = 20;

    [Tooltip("Her level için gerekli skor. Uzunluðu maxLevel kadar olmalý.")]
    public int[] levelScoreRequirements;

    [Tooltip("Her levelde oyuncunun hýzý.")]
    public float[] playerSpeedPerLevel;

    [Tooltip("Her levelde engellerin spawn süresi (interval).")]
    public float[] obstacleSpawnRatePerLevel;

    public int currentLevel = 1;

    private PlayerController player;
    private ObstacleSpawner spawner;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        spawner = FindObjectOfType<ObstacleSpawner>();

        ApplyLevelSettings(1);
    }

    void Update()
    {
        int score = ScoreManager.Instance.GetScoreInt();

        for (int i = maxLevel; i >= 1; i--)
        {
            if (score >= levelScoreRequirements[i - 1])
            {
                if (currentLevel != i)
                {
                    currentLevel = i;
                    ApplyLevelSettings(i);
                    Debug.Log("LEVEL UP ? " + i);
                }
                break;
            }
        }
    }

    void ApplyLevelSettings(int level)
    {
        if (player != null && playerSpeedPerLevel.Length >= level)
        {
            player.speed = playerSpeedPerLevel[level - 1];
        }

        if (spawner != null && obstacleSpawnRatePerLevel.Length >= level)
        {
            spawner.spawnInterval = obstacleSpawnRatePerLevel[level - 1];
        }
    }
}
