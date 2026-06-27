using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


public class CoinSpawner : MonoBehaviour
{
    public Tilemap groundTilemap;

    public Transform player; 
    public float spawnDistanceAhead = 10f; 
    public float coinHeightOffset = 1f; 

    public float spawnInterval = 2.0f;
    public float spawnXOffset = 10f;
    public float minY = 1.5f;
    public float maxY = 3f;

    float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            Spawn();
            timer = 0f;
        }
    }

    void Spawn()
    {
        if (player == null) return;

        float x = player.position.x + spawnDistanceAhead;

        float y = player.position.y + coinHeightOffset;

        Vector3 spawnPos = new Vector3(x, y, 0);

        ObjectPooler.Instance.SpawnFromPool("Coin", spawnPos, Quaternion.identity);
    }
}

