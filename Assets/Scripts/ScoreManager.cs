using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public Transform player;
    public float score = 0f;

    private float startX;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        startX = player.position.x;
    }

    void Update()
    {
        score = player.position.x - startX;
        if (score < 0) score = 0;
    }

    public int GetScoreInt()
    {
        return Mathf.FloorToInt(score);
    }
}
