using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GroundSpawner : MonoBehaviour
{
    [Header("Tilemap References")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private TileBase groundTile;

    [Header("Spawn Settings")]
    [SerializeField] private int initialTileCount = 20; 
    [SerializeField] private int tileSegmentLength = 10;
    [SerializeField] private Transform player; 
    [SerializeField] private float spawnDistance = 20f; 

    [Header("Ground Dimensions")]
    [SerializeField] private int groundHeight = 3;

    private List<Vector3Int> activeTilePositions = new List<Vector3Int>(); 
    private int nextSpawnX = 0;

    void Start()
    {
        if (tilemap == null)
        {
            Debug.LogError("Tilemap referansý eksik! Inspector'dan atayýn.");
            return;
        }

        if (groundTile == null)
        {
            Debug.LogError("Ground Tile referansý eksik! Inspector'dan atayýn.");
            return;
        }
        SpawnInitialGround();
    }

    void Update()
    {
        if (player != null)
        {
            float distanceToNextSpawn = (nextSpawnX * tilemap.cellSize.x) - player.position.x;

            if (distanceToNextSpawn < spawnDistance)
            {
                SpawnGroundSegment();
            }
        }
    }

    void SpawnInitialGround()
    {
        for (int i = 0; i < initialTileCount; i++)
        {
            CreateGroundColumn(i);
        }
        nextSpawnX = initialTileCount;

        Debug.Log($"Ýlk zemin oluþturuldu: {initialTileCount} tile geniþliðinde");
    }

    void SpawnGroundSegment()
    {
        for (int i = 0; i < tileSegmentLength; i++)
        {
            CreateGroundColumn(nextSpawnX);
            nextSpawnX++;
        }

        Debug.Log($"Yeni segment oluþturuldu. Toplam X pozisyonu: {nextSpawnX}");
    }

    void CreateGroundColumn(int xPosition)
    {
        for (int y = 0; y < groundHeight; y++)
        {
            Vector3Int tilePosition = new Vector3Int(xPosition, -y, 0);
            tilemap.SetTile(tilePosition, groundTile);
            activeTilePositions.Add(tilePosition);
        }
    }

    public void ClearOldTiles(float playerX)
    {
        List<Vector3Int> tilesToRemove = new List<Vector3Int>();

        foreach (Vector3Int tilePos in activeTilePositions)
        {
            float tileWorldX = tilePos.x * tilemap.cellSize.x;
            if (tileWorldX < playerX - 30f)
            {
                tilesToRemove.Add(tilePos);
                tilemap.SetTile(tilePos, null);
            }
        }

        foreach (Vector3Int tilePos in tilesToRemove)
        {
            activeTilePositions.Remove(tilePos);
        }

        if (tilesToRemove.Count > 0)
        {
            Debug.Log($"{tilesToRemove.Count} eski tile temizlendi");
        }
    }

    void OnDrawGizmos()
    {
        if (tilemap != null && Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Vector3 nextSpawnWorldPos = new Vector3(nextSpawnX * tilemap.cellSize.x, 0, 0);
            Gizmos.DrawWireSphere(nextSpawnWorldPos, 1f);

            if (player != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(player.position, nextSpawnWorldPos);
            }
        }
    }
}
