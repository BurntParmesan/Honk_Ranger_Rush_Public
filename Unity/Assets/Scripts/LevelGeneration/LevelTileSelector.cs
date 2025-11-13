using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script will be responsible for randomly choosing a tile of a given type
// among a set of modular blocks and rotate it appropriately
//
// Ver. 0.01: 12/09/2025: Samuel Hogan
// + basic architecture in place, no real functionality yet
//
// Ver. 0.02: 25/09/22: Filipe Botelho
// + call to GenerateLevelBlock  to generate blocks
//
//
// Ver. 0.03: 26/09/2025: Samuel Hogan
// + Added level member variable
// + Blocks now instantiate as a child of Level
//
// Ver. 0.04: 25/09/27: Filipe Botelho
// ~ switched rotation from prefab to gameobject
//
// Ver. 0.05: 02/10/2025: Samuel Hogan
// + file name changed from "LevelBlockSelector" to "LevelTileSelector"
// + Replaced all instances of "block" with "tile"
// 
// Ver. 0.06: 06/10/2025: Samuel Hogan
// + fixed ChooseLevelTilePrefab function to set the tile type appropriately
//
// Ver. 0.07: 10/10/2025: Filipe Botelho
// + added EBiome as a param to ChooseLevelTilePrefabto be passed to PlaneLevelTileGenerator
//
// Ver. 0.08: 10/10/2025: Filipe Botelho
// - removed rotation on tile, LevelTile will set the orientation
// - removed PlaneLevelTileGenerator
// - removed all other tilePrefabs
// + TileGenerator will generate all level tiles
// + LevelExitPrefab used to force spawn exit prefab on last tile
// + forceObjectToSpawn used if we want to spawn a game object at the center of a tile
// + objectToSpawn if null nothing will spawn, forceObjectToSpawn = true and objectToSpawn = null will force nothing to spawn
// + DEBUG_LOAD_TEST_LEVEL used to load test tiles
//
// Ver. 0.09: 10/10/2025: Filipe Botelho
// + CreateRoom function used to create rooms by roomDimensions
//
// Ver. 0.10: 12/10/2025: Samuel Hogan
// + Added TJuction, Cross, and DeadEnd tile type support to ChooseLevelTilePrefab
//
// Ver. 0.11: 16/10/2025: Filipe Botelho
// - removed overloaded ChooseLevelTilePrefab
//
// Ver. 0.12: 18/10/2025: Filipe Botelho
// + created UpdateOpeningList to make it easier to create a list of openings for room creation
//
// Ver. 0.13: 20/10/2025: Samuel Hogan
// - Removed ChooseLevelTile function as it is no longer used
//
// Ver. 0.14: 27/10/2025: Filipe Botelho
// + CalculatePrefabSize to calculate the tile size vs manualy entering the value
//
// Ver. 0.15: 03/11/2025: Samuel Hogan
// + added check for Room TileType in ChooseLevelTIlePrefab
//
// Ver. 0.16: 12/11/2025: Filipe Botelho
// + added parameter to TileGenerator to pass in terrain from level
//

public class LevelTileSelector : MonoBehaviour
{
    [SerializeField] bool DEBUG_LOAD_TEST_LEVEL = false;
    public GameObject TestStraightTile;
    public GameObject TestCornerTile;
    public GameObject TestTJunctionTile;
    public GameObject TestCrossTile;
    public GameObject TestDeadEndTile;
    public GameObject TestEntranceTile;
    public GameObject TestExitTile;
    public GameObject RoomTilePrefab;
    public GameObject LevelExitPrefab;

    Level level;
    public void SetLevel (Level level) {  this.level = level; }
    public Level GetLevel () { return level; }
    public GameObject ChooseLevelTilePrefab(LevelTile tile) // current chooses the only level Tile available at the moment, in future will choose algorythmically
    {
        bool forceObjectToSpawn = false;
        GameObject levelTilePrefab = null;
        GameObject objectToSpawn = null;
        switch (tile.GetTileType())
        {
            case ETileType.Straight:
                {
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestStraightTile;
                    break;
                }
            case ETileType.Corner:
                {
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestCornerTile;
                    break;
                }
            case ETileType.TJunction:
                {
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestTJunctionTile;
                    break;
                }
            case ETileType.Cross:
                {
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestCrossTile;
                    break;
                }
            case ETileType.DeadEnd:
                {
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestDeadEndTile;
                    break;
                }
            case ETileType.Entrance:
                {
                    forceObjectToSpawn = true;
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestEntranceTile;
                    break;
                }
            case ETileType.Exit:
                {
                    forceObjectToSpawn = true;
                    objectToSpawn = LevelExitPrefab;
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestExitTile;
                    break;
                }
            case ETileType.Room:
                {
                    levelTilePrefab = RoomTilePrefab;
                    break;
                }
        }

        GameObject levelTile = Instantiate(levelTilePrefab, level.transform);

        LevelTile LT = levelTile.GetComponent<LevelTile>();
        if (LT != null)
        {
            tile.TileSize = CalculatePrefabSize(levelTilePrefab).x;//can be moved to Start if load time is to long
            LT.SetTile(tile);
        }

        //TileGenerator rtg;
        //if (levelTile.TryGetComponent<TileGenerator>(out rtg))
        //{
        //    List<List<STileBoundaryData>> roomTilesDataList = new List<List<STileBoundaryData>> { new() };

        //    roomTilesDataList[0].Add(LT.CreateTileBoundary(levelTile));
        //    rtg.Init(tile.biome, level.transform.position, roomTilesDataList, level.terrain, forceObjectToSpawn, objectToSpawn);
        //}

        if (DEBUG_LOAD_TEST_LEVEL)
            levelTile.transform.Rotate(new Vector3(0, 1, 0), tile.GetOrientation() * 90);

        return levelTile;
    }
    public List<LevelTile> CreateRoom(EBiome biome, Vector2 roomDimensions,Vector3 startingPOS, Dictionary<Vector2, List<ETileBoundaryCardinal>> openingsList, Vector3 tileScale, bool noWalls=false)
    {
        List<List<STileBoundaryData>> roomTilesDataList;
        List<LevelTile> returnTileList = new List<LevelTile>(); 
        roomTilesDataList = Enumerable.Range(0, (int)roomDimensions.y).Select(i => new List<STileBoundaryData>()).ToList();
        GameObject levelTile = null;
        //startingPOS.y += 0.09f;
        for (int y = 0; y < roomDimensions.y; y++)
        {
            for (int x = 0; x < roomDimensions.x; x++)
            {
                levelTile = Instantiate(RoomTilePrefab, level.transform);
                
                LevelTile LT;
                if (levelTile.TryGetComponent<LevelTile>(out LT))
                {
                    LT.TileScale = tileScale;
                    //levelTile.transform.localScale = tileScale;
                    LT.TileSize = CalculatePrefabSize(levelTile).x;//can be moved to Start if load time is to long
                    //set all sides open at first
                    LT.SetNorthSide(ETileJointType.TileToTile);
                    LT.SetSouthSide(ETileJointType.TileToTile);
                    LT.SetEastSide(ETileJointType.TileToTile);
                    LT.SetWestSide(ETileJointType.TileToTile);
                    if (!noWalls)
                    {
                        if (x == 0) //left side
                        {
                            LT.SetWestSide(ETileJointType.None);
                        }
                        if (y + 2 > roomDimensions.y)//top side
                        {
                            LT.SetNorthSide(ETileJointType.None);
                        }
                        if (y == 0)//buttom side
                        {
                            LT.SetSouthSide(ETileJointType.None);
                        }
                        if (x == roomDimensions.x - 1)//right side
                        {
                            LT.SetEastSide(ETileJointType.None);
                        }
                        foreach (var (POS, cardinalList) in openingsList)//find all openings and remove boundary
                        {
                            if (POS.x == x && POS.y == y)
                            {
                                foreach (var cardinal in cardinalList)
                                {
                                    switch (cardinal)
                                    {
                                        case ETileBoundaryCardinal.North:
                                            LT.SetNorthSide(ETileJointType.TileToTile);
                                            break;
                                        case ETileBoundaryCardinal.South:
                                            LT.SetSouthSide(ETileJointType.TileToTile);
                                            break;
                                        case ETileBoundaryCardinal.East:
                                            LT.SetEastSide(ETileJointType.TileToTile);
                                            break;
                                        case ETileBoundaryCardinal.West:
                                            LT.SetWestSide(ETileJointType.TileToTile);
                                            break;
                                        case ETileBoundaryCardinal.MAX:
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                    }
                    roomTilesDataList[y].Add(LT.CreateTileBoundary(levelTile));
                    returnTileList.Add(LT);
                }
            }
        }
        //create and position tiles
        TileGenerator rtg;
        if (levelTile.TryGetComponent<TileGenerator>(out rtg))
        {
            rtg.Init(biome, startingPOS, roomTilesDataList, level.terrain, true);//true will make it not spawn any unique objects on the map
        }

        return returnTileList;
    }

    public void UpdateOpeningList(ref Dictionary<Vector2, List<ETileBoundaryCardinal>> dictionaryToAddTO, Vector2 tileIndexfrom2DList, ETileBoundaryCardinal cardinalToOpen)
    {
        if (dictionaryToAddTO == null)
        {
            return;
        }

        //if key exists add to list of cardinals
        if (dictionaryToAddTO.ContainsKey(tileIndexfrom2DList))
        {
            dictionaryToAddTO[tileIndexfrom2DList].Add(cardinalToOpen);
        }
        else //if key does not exists create key and create list cardinals
        {
            dictionaryToAddTO.Add(new Vector2(tileIndexfrom2DList.x,tileIndexfrom2DList.y), new List<ETileBoundaryCardinal>() { cardinalToOpen });
        }
    }
    Vector3 CalculatePrefabSize(GameObject objectToCalc)
    {
        Vector3 size = new Vector3();
        GameObject tempGO = Instantiate(objectToCalc, transform.position, objectToCalc.transform.rotation, transform);
        Vector3 newScale = new Vector3
            (
                (1 / transform.localScale.x) * tempGO.transform.localScale.x,
                (1 / transform.localScale.y) * tempGO.transform.localScale.y,
                (1 / transform.localScale.z) * tempGO.transform.localScale.z
            );

        tempGO.transform.localScale = newScale;
        Renderer prefabRenderer = tempGO.GetComponentInChildren<Renderer>();
        size = prefabRenderer.bounds.size;
        Destroy(tempGO);
        return size;
    }

    public void CallTileGenerator(GameObject tile)
    {
        bool forceObjectToSpawn = false;
        GameObject objectToSpawn = null;
        LevelTile lt;
        if (tile.TryGetComponent<LevelTile>(out lt))
        {
            switch (lt.GetTileType())
            {
                case ETileType.Straight:
                    {
                        
                        break;
                    }
                case ETileType.Corner:
                    {
                        
                        break;
                    }
                case ETileType.TJunction:
                    {
                        
                        break;
                    }
                case ETileType.Cross:
                    {
                        
                        break;
                    }
                case ETileType.DeadEnd:
                    {
                        
                        break;
                    }
                case ETileType.Entrance:
                    {
                        forceObjectToSpawn = true;
                        break;
                    }
                case ETileType.Exit:
                    {
                        forceObjectToSpawn = true;
                        objectToSpawn = LevelExitPrefab;
                        break;
                    }
                case ETileType.Room:
                    {
                        break;
                    }
            }
            TileGenerator rtg;
            if (tile.TryGetComponent<TileGenerator>(out rtg))
            {
                List<List<STileBoundaryData>> roomTilesDataList = new List<List<STileBoundaryData>> { new() };

                roomTilesDataList[0].Add(lt.CreateTileBoundary(tile));
                rtg.Init(lt.biome, tile.transform.position, roomTilesDataList, level.terrain, forceObjectToSpawn, objectToSpawn);
            }
        }
        
    }
}