using NUnit.Framework;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.UIElements;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for storing the modular blocks in a single level
// 
// 
// Ver. 1.1.1: 12/09/2025: Samuel Hogan
// + barebones level architecture
//
// Ver. 1.1.2: 18/09/2025: Samuel Hogan
// + added PositionBlocks method to move blocks into world space based on their map coordinates
//
// Ver. 1.1.3: 19/09/2025: Samuel Hogan
// + Added XOffset formula to move blocks to 0 on X axis
//
// Ver. 1.2.1: 21/09/2025: Samuel Hogan
// + added CheckPosition and CachePosition functions for purposes of not making overlapping paths
// + added orientation functionality
//
// Ver. 1.3.1: 26/09/2025: Samuel Hogan
// + Changed level from acting as a standalone script to a script on a GameObject
// + Added BakeMesh function
//
// Ver. 1.3.2: 02/10/2025: Samuel Hogan
// + replaced all instances of "block" with "tile"
//
// Ver. 1.3.3: 12/10/2025: Samuel Hogan
// + Added BranchTiles List
// + Added AddTileToBranch method
//
// Ver. 1.3.4: 13/10/2025: Filipe Botelho
// - removed rotation on tile, LevelTile will haddle Orientation
// + DEBUG_LOAD_TEST_LEVEL used to load test tiles and rotate them
//
// Ver. 1.3.5: 15/10/2025: Samuel Hogan
// + Changed Tiles from an array to a list
//
// Ver. 1.3.6: 27/10/2025: Samuel Hogan
// + Fixed CheckPosition when passing in a direction
//
// Ver. 1.3.7: 27/10/2025: Filipe Botelho
// + had to divide tileSize by 2 in PositionTiles
// - removed tile scaling in PositionTiles it will be handled by TileGenerator before object are on the tiles
//
// Ver. 1.3.8: 30/10/2025: Felix Turgeon
// + Slightly raised level to stop enemies from clipping into terrain
//
// Ver. 1.3.9: 10/11/2025: Samuel Hogan
// - removed some unneeded comments
//
// Ver. 1.3.10: 11/11/2025: Samuel Hogan
// + added worldPos.y being set when tiles are being positioned, still broken, using exaggerated values for the time being
//
// Ver 1.4.1: 12/11/2025: Samuel Hogan
// + Filled in SetTileHeights, currently working, slow to process, can be optimized
//
// Ver 1.4.2: 16/11/2025: Filipe Botelho
// + playerSpawnPoint getter and setter for the Game manager
// + GetTerrainHeight(Vector3) to set the Y of each tile
//
// Ver 1.4.3: 29/11/2025: Filipe Botelho
// + add setter for player spawn point
// + change set spawnpoint in PositionTiles to use tile type VS using first index
//
// Ver. 1.4.4: 15/01/2026: Samuel Hogan
// + changed version history from 0.#edit number# to #version#.#feature#.#fix#
//
public class Level : MonoBehaviour
{
    public GameObject TEMP_TEST_PREFAB;

    //public LevelTile[] Tiles;
    [SerializeField] bool DEBUG_LOAD_TEST_LEVEL = false;

    public List<LevelTile> Tiles/* = new List<LevelTile>()*/;

    //public LevelTile[] Branches;

    //public List<LevelTile> BranchTiles = new List<LevelTile>();

    bool[,] TileSpaceCache;

    public int TileSpaceCacheRootSize;

    public Terrain terrain { get; set; }

    Vector3 playerSpawnPoint;

    public void InitializeLevel(int tileCount)
    {
        //Tiles = new LevelTile[tileCount];
        Tiles = new List<LevelTile>();
        TileSpaceCacheRootSize = (tileCount + 2) * 2;
        TileSpaceCache = new bool[TileSpaceCacheRootSize, TileSpaceCacheRootSize];

        for (int x = 0; x < TileSpaceCacheRootSize; x++)
        {
            for (int y = 0; y < TileSpaceCacheRootSize; y++)
            {
                TileSpaceCache[x, y] = false;
            }
        }
    }

    public bool AddTile(int mapXPos, int mapZPos, LevelTile tile)
    {
        tile.SetMapXPos(mapXPos + (int)(TileSpaceCacheRootSize / 2));
        tile.SetMapZPos(mapZPos + (int)(TileSpaceCacheRootSize / 2));


        Tiles.Add(tile);


        return true;
    }

    public void PositionTiles(LevelGenerator origin, float tileScale)
    {
        float tileSize = Tiles[0].TileSize / 2; //TODO this needs more testing
        float Offset = tileSize * TileSpaceCacheRootSize * tileScale / 2; // truncating is intentional
        foreach (var Tile in Tiles)
        {

            Vector3 worldPos = Vector3.zero;

            worldPos = origin.transform.position;
            worldPos.x = worldPos.x + (Tile.GetMapXPos() * tileSize * tileScale) - Offset;
            worldPos.z = worldPos.z + (Tile.GetMapZPos() * tileSize * tileScale) - Offset;
            worldPos.y = GetTerrainHeight(worldPos).y; 

            if (DEBUG_LOAD_TEST_LEVEL)
                Tile.transform.rotation = Quaternion.Euler(0, Tile.GetOrientation() * 90.0f, 0);
            Tile.transform.position = worldPos;
            if (Tile.GetTileType() == ETileType.Entrance)
            {
                playerSpawnPoint = Tile.transform.position;
            }
        }
    }

    public void BakeNavMesh()
    {
        NavMeshSurface navMeshSurface = GetComponent<NavMeshSurface>();
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }
    }



    public bool CheckPosition(int x, int y)
    {
        if (x == 0 && y == 0 && TileSpaceCache[TileSpaceCacheRootSize / 2, TileSpaceCacheRootSize / 2])
        {
            int temp_ohNoBadThing = 4;
            temp_ohNoBadThing += 1;
        }


        x += TileSpaceCacheRootSize / 2;
        y += TileSpaceCacheRootSize / 2;
        if (x >= TileSpaceCacheRootSize || y >= TileSpaceCacheRootSize || x < 0 || y < 0)
        {
            int bp = 5;
            bp += 74;
            return false;
        }

        return !TileSpaceCache[x, y];
    }
    public bool CheckPosition(int x, int y, ETileJointDirection direction)
    {
        switch (direction)
        {
            case ETileJointDirection.North:
                {
                    return CheckPosition(x, y + 1);
                }
            case ETileJointDirection.East:
                {
                    return CheckPosition(x + 1, y);
                }
            case ETileJointDirection.South:
                {
                    return CheckPosition(x, y - 1);
                }
            case ETileJointDirection.West:
                {
                    return CheckPosition(x - 1, y);
                }
        }

        return false;
    }
    public bool CachePosition(int x, int y)
    {
        x += TileSpaceCacheRootSize / 2;
        y += TileSpaceCacheRootSize / 2;
        if (TileSpaceCache[x, y])
        {
            return false;
        }
        TileSpaceCache[x, y] = true;

        return true;
    }
    public bool CachePosition(int x, int y, ETileJointDirection direction)
    {
        switch (direction)
        {
            case ETileJointDirection.North:
                {
                    y += 1;
                    break;
                }
            case ETileJointDirection.East:
                {
                    x += 1;
                    break;
                }
            case ETileJointDirection.South:
                {
                    y -= 1;
                    break;
                }
            case ETileJointDirection.West:
                {
                    x -= 1;
                    break;
                }
            default:
                {
                    return false;
                }
        }
        return CachePosition(x, y);
    }
    Vector3 GetTerrainHeight(Vector3 worldPOS)
    {
        float height = terrain.SampleHeight(worldPOS);
        worldPOS.y = height + terrain.transform.position.y;//offset

        return worldPOS;
    }
    public Vector3 GetPlayerSpawnPoint()
    { 
        return playerSpawnPoint;
    }
    public void SetPlayerSpawnPoint(Vector3 POS)
    {
        playerSpawnPoint = POS;
    }
}
