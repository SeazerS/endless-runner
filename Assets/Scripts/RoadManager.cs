using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RoadManager : MonoBehaviour
{
    public Transform player;
    public Tilemap groundTilemap;
    public TileBase groundTile;
    public int segmentLength = 10;
    public int visibleSegments = 6;

    private int lastGeneratedX = 0;

    void Start()
    {
        //Begining The Ground
        GenerateTiles(0);
    }

    void Update()
    {
        int playerTileX = Mathf.FloorToInt(player.position.x);

        if (playerTileX > lastGeneratedX - (visibleSegments * segmentLength) / 2)
        {
            GenerateTiles(lastGeneratedX + segmentLength);
        }
    }

    void GenerateTiles(int startX)
    {
        int endX = startX + segmentLength;
        int groundY = 23;

        for (int x = startX; x < endX; x++)
        {
            groundTilemap.SetTile(new Vector3Int(x, groundY, 0), groundTile);
        }

        lastGeneratedX = endX;
    }
}
