using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for storing the modular blocks in a single level
// 
// 
// Ver. 0.01: 12/09/2025: Samuel Hogan
// + barebones level architecture
//
// Ver. 0.02: 18/09/2025: Samuel Hogan
// + added PositionBlocks method to move blocks into world space based on their map coordinates
//
// Ver. 0.03: 19/09/2025: Samuel Hogan
// + Added XOffset formula to move blocks to 0 on X axis
//
// Ver. 0.04: 21/09/2025: Samuel Hogan
// + added CheckPosition and CachePosition functions for purposes of not making overlapping paths
// + added orientation functionality
//
// Ver. 0.05: 26/09/2025: Samuel Hogan
// + Changed level from acting as a standalone script to a script on a GameObject
// + Added BakeMesh function
//
// Ver. 0.06: 02/10/2025: Samuel Hogan
// + replaced all instances of "block" with "tile"
//
// Ver. 0.07: 12/10/2025: Samuel Hogan
// + Added BranchTiles List
// + Added AddTileToBranch method
//
// Ver. 0.08: 13/10/2025: Filipe Botelho
// - removed rotation on tile, LevelTile will haddle Orientation
// + DEBUG_LOAD_TEST_LEVEL used to load test tiles and rotate them
//
// Ver. 0.09: 15/10/2025: Samuel Hogan
// + Changed Tiles from an array to a list
//
// Ver. 0.10: 27/10/2025: Samuel Hogan
// + Fixed CheckPosition when passing in a direction
//
// Ver. 0.11: 27/10/2025: Filipe Botelho
// + had to divide tileSize by 2 in PositionTiles
// - removed tile scaling in PositionTiles it will be handled by TileGenerator before object are on the tiles
//
// Ver. 0.12: 30/10/2025: Felix Turgeon
// + Slightly raised level to stop enemies from clipping into terrain
//
// Ver. 0.13: 10/11/2025: Samuel Hogan
// - removed some unneeded comments
//
// Ver. 0.14: 11/11/2025: Samuel Hogan
// + added worldPos.y being set when tiles are being positioned, still broken, using exaggerated values for the time being
//
// Ver. 0.15: 12/11/2025: Samuel Hogan
// + Filled in SetTileHeights, currently working, slow to process, can be optimized
//
// Ver 0.16: 16/11/2025: Filipe Botelho
// + playerSpawnPoint getter and setter for the Game manager
// + GetTerrainHeight(Vector3) to set the Y of each tile
//
// Ver 0.17: 29/11/2025: Filipe Botelho
// + add setter for player spawn point
// + change set spawnpoint in PositionTiles to use tile type VS using first index
//
// Ver. 0.18: 22/01/2026: Samuel Hogan
// + Added naveMeshBakeTimer and preparingForNavMeshBake variables to delay the baking of the nav mesh
// + Moved nav mesh baking into update, will occur naveMeshBakeTimer (0.1) seconds after level generation ends
//
// Ver. 0.19: 19/02/2026: Samuel Hogan
// + Added bottomLeftMapSpace and topRightMapSpace Vector2Ints to track "box area" that the level takes up to minimize
//      unnecessary terrain generation
// + Added bottomLeftWorldSpace and topRightWorldSpace Vector2s to track world space bounds
// + Added getters for world space extents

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

    float navMeshBakeTimer = 0.1f;
    bool preparingForNavMeshBake = false;

    private Vector2Int bottomLeftMapSpace;
    private Vector2Int topRightMapSpace;

    private Vector2 bottomLeftWorldSpace = new Vector2(0, 0);
    private Vector2 topRightWorldSpace = new Vector2(0, 0);

    public float GetTopWorldSpace() { return topRightWorldSpace.y; }
    public float GetBottomWorldSpace() { return bottomLeftWorldSpace.y; }
    public float GetLeftWorldSpace() { return bottomLeftWorldSpace.x; }
    public float GetRightWorldSpace() { return topRightWorldSpace.x; }


    public void Update()
    {
        if (preparingForNavMeshBake)
        {
            navMeshBakeTimer -= Time.deltaTime;
            if (navMeshBakeTimer <= 0)
            {
                preparingForNavMeshBake = false;
                NavMeshSurface navMeshSurface = GetComponent<NavMeshSurface>();
                if (navMeshSurface != null)
                {
                    navMeshSurface.BuildNavMesh();
                }
            }
        }
    }

    public void InitializeLevel(int tileCount)
    {
        //Tiles = new LevelTile[tileCount];
        Tiles = new List<LevelTile>();
        TileSpaceCacheRootSize = (tileCount + 2) * 2;
        TileSpaceCache = new bool[TileSpaceCacheRootSize, TileSpaceCacheRootSize];

        bottomLeftMapSpace = new Vector2Int((int)(TileSpaceCacheRootSize / 2), (int)(TileSpaceCacheRootSize / 2));
        topRightMapSpace = new Vector2Int((int)(TileSpaceCacheRootSize / 2), (int)(TileSpaceCacheRootSize / 2));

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

        //float bufferSize = 60.0f;

        bottomLeftWorldSpace =  new Vector2(origin.transform.position.x + (bottomLeftMapSpace.x * tileSize * tileScale) - Offset /*- bufferSize*/, origin.transform.position.y + (bottomLeftMapSpace.y  * tileSize * tileScale) - Offset /*- bufferSize*/);
        topRightWorldSpace =    new Vector2(origin.transform.position.x + (topRightMapSpace.x   * tileSize * tileScale) - Offset /*+ bufferSize*/, origin.transform.position.y + (topRightMapSpace.y    * tileSize * tileScale) - Offset /*+ bufferSize*/);
    }

    public void BakeNavMesh()
    {
        //EditorApplication.isPaused = true;

        //DEBUGGINGBAKENAVMESH(2.0f);

        preparingForNavMeshBake = true;

        //NavMeshSurface navMeshSurface = GetComponent<NavMeshSurface>();
        //if (navMeshSurface != null)
        //{
        //    navMeshSurface.BuildNavMesh();
        //}
    }



    //// Coroutine method that waits for a specified time
    //IEnumerator DEBUGGINGBAKENAVMESH(float waitTime)
    //{
    //    Debug.Log("Waiting for " + waitTime + " seconds...");

    //    // Pause the coroutine for 'waitTime' seconds
    //    yield return new WaitForSeconds(waitTime);

    //    // Code here will execute AFTER the wait time has passed
    //    Debug.Log("Wait is over. Executing action now.");

    //    NavMeshSurface navMeshSurface = GetComponent<NavMeshSurface>();
    //    if (navMeshSurface != null)
    //    {
    //        navMeshSurface.BuildNavMesh();
    //    }
    //}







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

        if(x > topRightMapSpace.x)
        {
            topRightMapSpace.x = x;
        }
        else if (x < bottomLeftMapSpace.x)
        {
            bottomLeftMapSpace.x = x;
        }

        if (y > topRightMapSpace.y)
        {
            topRightMapSpace.y = y;
        }
        else if (y < bottomLeftMapSpace.y)
        {
            bottomLeftMapSpace.y = y;
        }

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
