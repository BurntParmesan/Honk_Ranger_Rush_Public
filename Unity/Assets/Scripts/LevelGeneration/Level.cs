using NUnit.Framework;
using Unity.AI.Navigation;
using UnityEngine;
using System.Collections.Generic;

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

public class Level : MonoBehaviour
{
    //public LevelTile[] Tiles;
    [SerializeField] bool DEBUG_LOAD_TEST_LEVEL = false;

    public List<LevelTile> Tiles/* = new List<LevelTile>()*/;

    //public LevelTile[] Branches;

    //public List<LevelTile> BranchTiles = new List<LevelTile>();

    bool[,] TileSpaceCache;

    public int TileSpaceCacheRootSize;

    //public float tileScale = 1.0f;

    //int tileSize = 6;

    public void InitializeLevel(int tileCount)
    {
        //Tiles = new LevelTile[tileCount];
        Tiles = new List<LevelTile>();
        TileSpaceCacheRootSize = (tileCount + 2) * 2;
        TileSpaceCache = new bool[TileSpaceCacheRootSize, TileSpaceCacheRootSize];

        for(int x = 0; x < TileSpaceCacheRootSize; x++)
        {
            for (int y = 0; y < TileSpaceCacheRootSize; y++)
            {
                TileSpaceCache[x, y] = false;
            }
        }
    }

    public bool AddTile(int mapXPos, int mapZPos/*, int tileIndex*/, LevelTile tile)
    {

        //if (tileIndex > Tiles.Count)
        //{
        //    // LEVEL IS FULL
        //    return false;
        //}
        tile.SetMapXPos(mapXPos + (int)(TileSpaceCacheRootSize / 2));
        tile.SetMapZPos(mapZPos + (int)(TileSpaceCacheRootSize / 2));


        Tiles.Add(tile);


        return true;
    }

    //public bool AddTileToBranch(int mapXPos, int mapZPos, LevelTile tile)
    //{
    //    tile.SetMapXPos(mapXPos + (int)(Tiles.Count / 2));
    //    tile.SetMapZPos(mapZPos + (int)(Tiles.Count / 2));

    //    BranchTiles.Add(tile);
    //    return true;
    //}

    public void PositionTiles(LevelGenerator origin, float tileScale)
    {
        float tileSize = Tiles[0].TileSize / 2; //TODO this needs more testing
        float Offset = tileSize * TileSpaceCacheRootSize * tileScale / 2; // truncating is intentional
        foreach (var Tile in Tiles)
        {
            //Tile.transform.position = 


            Vector3 worldPos = Vector3.zero;

            worldPos = origin.transform.position;
            worldPos.x = worldPos.x + (Tile.GetMapXPos() * tileSize * tileScale) - Offset;
            worldPos.z = worldPos.z + (Tile.GetMapZPos() * tileSize * tileScale) - Offset;
            worldPos.y += 0.2f;
            //Tile.transform.localScale = new Vector3(tileScale, tileScale, tileScale);
            if(DEBUG_LOAD_TEST_LEVEL)
                Tile.transform.rotation = Quaternion.Euler(0, Tile.GetOrientation() * 90.0f, 0);
            Tile.transform.position = worldPos;
        }

        //for(int i = 0; i < BranchTiles.Count; i++)
        //{
        //    Vector3 worldPos = Vector3.zero;

        //    worldPos = origin.transform.position;
        //    worldPos.x = worldPos.x + (BranchTiles[i].GetMapXPos() * BranchTiles[i].TileSize * tileScale) - Offset;
        //    worldPos.z = worldPos.z + (BranchTiles[i].GetMapZPos() * BranchTiles[i].TileSize * tileScale) - Offset;

        //    BranchTiles[i].transform.localScale = new Vector3(tileScale, tileScale, tileScale);
        //    BranchTiles[i].transform.rotation = Quaternion.Euler(0, BranchTiles[i].GetOrientation() * 90.0f, 0);
        //    BranchTiles[i].transform.position = worldPos;
        //}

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
        if(x == 0 && y == 0 && TileSpaceCache[TileSpaceCacheRootSize / 2, TileSpaceCacheRootSize / 2])
        {
            int temp_ohNoBadThing = 4;
            temp_ohNoBadThing += 1;
        }


        x += TileSpaceCacheRootSize / 2;
        y += TileSpaceCacheRootSize / 2;
        if(x >= TileSpaceCacheRootSize || y >= TileSpaceCacheRootSize || x < 0 || y < 0)
        {
            int bp = 5;
            bp += 74;
            return false;
        }

        return !TileSpaceCache[x, y];

        //return !TileSpaceCache[(y + (int)(Tiles.Count / 2)) * Tiles.Count + x + (int)(Tiles.Count / 2)];
    }
    public bool CheckPosition(int x, int y, ETileJointDirection direction)
    {
        switch(direction)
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

        //if (TileSpaceCache[(y + (int)(Tiles.Count / 2)) * Tiles.Count + x + (int)(Tiles.Count / 2)]) // the location is already occupied, this should never be true
        //{
        //    return false;
        //}
        //TileSpaceCache[(y + (int)(Tiles.Count / 2)) * Tiles.Count + x + (int)(Tiles.Count / 2)] = true;

        return true;
    }
    public bool CachePosition(int x, int y, ETileJointDirection direction)
    {
        switch(direction)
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

    //ref LevelTile GetTileAtPosition(int x, int y)
    //{
    //    //for (int i = 0; i < Tiles.Count; i++)
    //    //{
    //    //    if (Tiles[i].GetMapXPos() == x && Tiles[i].GetMapZPos() == y)
    //    //    {
    //    //        return ref Tiles[i];
    //    //    }
    //    //}
    //}

    //public int GetTileIndexAtPosition(int x , int y)
    //{
    //    x += TileSpaceCacheRootSize / 2;
    //    y += TileSpaceCacheRootSize / 2;
    //    for (int i = 0; i < Tiles.Count; i++)
    //    {
    //        if (Tiles[i].GetMapXPos() == x && Tiles[i].GetMapZPos() == y)
    //        {
    //            return i;
    //        }
    //    }
    //    return -1;
    //}
}
