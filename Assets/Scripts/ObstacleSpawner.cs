using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public float spawnInterval = 1.5f;
    public float spawnXOffset = 10f;
    public Transform player; //Character
    private float timer;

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

        Vector3 camPos = Camera.main.transform.position;

       
        float spawnY = player.position.y - 0.05f; 

        Vector3 pos = new Vector3(camPos.x + spawnXOffset, spawnY, 0f);
        ObjectPooler.Instance.SpawnFromPool("Obstacle", pos, Quaternion.identity);
    }
}
