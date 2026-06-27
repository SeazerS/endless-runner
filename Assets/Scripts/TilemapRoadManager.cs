using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapRoadManager : MonoBehaviour
{
    public Tilemap groundTilemap;
    public TileBase groundTile;
    public Transform player;
    public int segmentLength = 10;
    public int visibleSegmentsAhead = 5;

    private int lastGeneratedX;
    private int groundCellY;
    private float yOffset;

    void Start()
    {
        BoundsInt bounds = groundTilemap.cellBounds;

        int rightmostTileX = int.MinValue;
        Vector3 lastTileWorldPos = Vector3.zero;

        foreach (var pos in bounds.allPositionsWithin)
        {
            if (groundTilemap.HasTile(pos))
            {
                if (pos.x > rightmostTileX)
                {
                    rightmostTileX = pos.x;
                    lastTileWorldPos = groundTilemap.CellToWorld(pos);
                }
            }
        }

        float groundWorldY = lastTileWorldPos.y;

        Vector3Int cell = groundTilemap.WorldToCell(new Vector3(0, groundWorldY, 0));
        groundCellY = cell.y;

        yOffset = groundWorldY - groundTilemap.CellToWorld(cell).y;

        lastGeneratedX = rightmostTileX + 1;
        GenerateTiles(lastGeneratedX, segmentLength * visibleSegmentsAhead);
    }

    void Update()
    {
        int playerCellX = groundTilemap.WorldToCell(player.position).x;

        if (playerCellX + visibleSegmentsAhead * segmentLength > lastGeneratedX)
        {
            GenerateTiles(lastGeneratedX, segmentLength);
        }
    }

    void GenerateTiles(int startX, int length)
    {
        for (int x = startX; x < startX + length; x++)
        {
            Vector3 worldPos = groundTilemap.CellToWorld(new Vector3Int(x, groundCellY, 0));
            worldPos.y += yOffset;
            Vector3Int correctedCell = groundTilemap.WorldToCell(worldPos);

            groundTilemap.SetTile(correctedCell, groundTile);
        }

        lastGeneratedX = startX + length;
    }
}