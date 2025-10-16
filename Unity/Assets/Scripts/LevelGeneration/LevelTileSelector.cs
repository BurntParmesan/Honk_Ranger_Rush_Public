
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
// TODO CreateRoom() started but moved to a new task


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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public LevelTile ChooseLevelTile(ETileType tileType, int orientation = 0) // NOT YET IMPLEMENTED
    {
        LevelTile levelTile = new LevelTile();

        levelTile.SetTileType(tileType);

        levelTile.SetOrientation(orientation);

        return levelTile;
    }

    public GameObject ChooseLevelTilePrefab(ETileType tileType, EBiome biome,int orientation) // current chooses the only level Tile available at the moment, in future will choose algorythmically
    {
        bool forceObjectToSpawn = false;
        GameObject levelTilePrefab = null;
        GameObject objectToSpawn = null;
        switch (tileType)
        {
            case ETileType.Straight:
                {
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab: TestStraightTile;
                    break;
                }
            case ETileType.Corner:
                {
                    levelTilePrefab = (!DEBUG_LOAD_TEST_LEVEL) ? RoomTilePrefab : TestCornerTile;
                    break;
                }
            case ETileType.TJunction:
                {
                    levelTilePrefab = TestTJunctionTile;
                    break;
                }
            case ETileType.Cross:
                {
                    levelTilePrefab = TestCrossTile;
                    break;
                }
            case ETileType.DeadEnd:
                {
                    levelTilePrefab = TestDeadEndTile;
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
        }

        GameObject levelTile = Instantiate(levelTilePrefab, level.transform);

        LevelTile LT = levelTile.GetComponent<LevelTile>();
        if (LT != null)
        {
            LT.SetTileType(tileType);
            LT.biome = biome;
            LT.SetOrientation(orientation);
        }

        TileGenerator rtg;
        if (levelTile.TryGetComponent<TileGenerator>(out rtg))
        {
            List<List<STileBoundaryData>> roomTilesDataList = new List<List<STileBoundaryData>> { new() };

            roomTilesDataList[0].Add(LT.CreateTileBoundary(levelTile));
            rtg.Init(biome, level.transform.position, roomTilesDataList, forceObjectToSpawn, objectToSpawn);
        }

        if(DEBUG_LOAD_TEST_LEVEL)
            levelTile.transform.Rotate(new Vector3(0, 1, 0), orientation * 90);

        return levelTile;
    }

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
                    levelTilePrefab = TestTJunctionTile;
                    break;
                }
            case ETileType.Cross:
                {
                    levelTilePrefab = TestCrossTile;
                    break;
                }
            case ETileType.DeadEnd:
                {
                    levelTilePrefab = TestDeadEndTile;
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
        }

        GameObject levelTile = Instantiate(levelTilePrefab, level.transform);

        LevelTile LT = levelTile.GetComponent<LevelTile>();
        if (LT != null)
        {
            LT.SetTile(tile);
        }

        TileGenerator rtg;
        if (levelTile.TryGetComponent<TileGenerator>(out rtg))
        {
            List<List<STileBoundaryData>> roomTilesDataList = new List<List<STileBoundaryData>> { new() };

            roomTilesDataList[0].Add(LT.CreateTileBoundary(levelTile));
            rtg.Init(tile.biome, level.transform.position, roomTilesDataList, forceObjectToSpawn, objectToSpawn);
        }

        //PlaneLevelTileGenerator plbg;
        //if (levelTile.TryGetComponent<PlaneLevelTileGenerator>(out plbg))
        //{
        //    plbg.GenerateLevelTile(biome);
        //}

        if (DEBUG_LOAD_TEST_LEVEL)
            levelTile.transform.Rotate(new Vector3(0, 1, 0), tile.GetOrientation() * 90);

        return levelTile;
    }

    public GameObject ChooseLevelTestTilePrefab(LevelTile tile)
    {
        GameObject levelTilePrefab = null;
        switch (tile.GetTileType())
        {
            case ETileType.Straight:
                {
                    levelTilePrefab = TestStraightTile;
                    break;
                }
            case ETileType.Corner:
                {
                    levelTilePrefab = TestCornerTile;
                    break;
                }
            case ETileType.TJunction:
                {
                    levelTilePrefab = TestTJunctionTile;
                    break;
                }
            case ETileType.Cross:
                {
                    levelTilePrefab = TestCrossTile;
                    break;
                }
            case ETileType.DeadEnd:
                {
                    levelTilePrefab = TestDeadEndTile;
                    break;
                }
            case ETileType.Entrance:
                {
                    levelTilePrefab = TestEntranceTile;
                    break;
                }
            case ETileType.Exit:
                {
                    levelTilePrefab = TestExitTile;
                    break;
                }
        }

        GameObject levelTile = Instantiate(levelTilePrefab, level.transform);

        LevelTile LT = levelTile.GetComponent<LevelTile>();
        if (LT != null)
        {
            LT.SetTile(tile);
        }

        TileGenerator rtg;
        if (levelTile.TryGetComponent<TileGenerator>(out rtg))
        {
            List<List<STileBoundaryData>> roomTilesDataList = new List<List<STileBoundaryData>> { new() };

            roomTilesDataList[0].Add(LT.CreateTileBoundary(levelTile));
        }

        //PlaneLevelTileGenerator plbg;
        //if (levelTile.TryGetComponent<PlaneLevelTileGenerator>(out plbg))
        //{
        //    plbg.GenerateLevelTile(biome);
        //}

        //if (DEBUG_LOAD_TEST_LEVEL)
        //levelTile.transform.Rotate(new Vector3(0, 1, 0), tile.GetOrientation() * 90);
        levelTile.transform.rotation = Quaternion.Euler(0, tile.GetOrientation() * 90, 0);

        return levelTile;
    }

    
    public List<GameObject> CreateRoom(EBiome biome, Vector2 roomDimensions,Vector3 startingPOS, Dictionary<Vector2, ETileBoundaryCardinal> openingsList, Vector3 tileScale)
    {
        List<List<STileBoundaryData>> roomTilesDataList;
        roomTilesDataList = Enumerable.Range(0, (int)roomDimensions.y).Select(i => new List<STileBoundaryData>()).ToList();
        GameObject levelTile = null;

        for (int y = 0; y < roomDimensions.y; y++)
        {
            for (int x = 0; x < roomDimensions.x; x++)
            {
                levelTile = Instantiate(RoomTilePrefab, level.transform);
                
                LevelTile LT;
                if (levelTile.TryGetComponent<LevelTile>(out LT))
                {
                    //set all sides open at first
                    LT.SetNorthSide(ETileJointType.TileToTile);
                    LT.SetSouthSide(ETileJointType.TileToTile);
                    LT.SetEastSide(ETileJointType.TileToTile);
                    LT.SetWestSide(ETileJointType.TileToTile);
                   
                    if (x == 0) //left side
                    {
                        LT.SetWestSide(ETileJointType.None);
                    }
                    if (y + 2 > roomDimensions.y)//top side
                    {
                        LT.SetNorthSide(ETileJointType.None);
                    }
                    if (y==0)//buttom side
                    {
                        LT.SetSouthSide(ETileJointType.None);
                    }
                    if (x== roomDimensions.x-1)//right side
                    {
                        LT.SetEastSide(ETileJointType.None);
                    }
                    foreach (var (POS,cardinal) in openingsList)//find all openings and remove boundary
                    {
                        if (POS.x == x && POS.y == y)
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
                    roomTilesDataList[y].Add(LT.CreateTileBoundary(levelTile,tileScale));
                }
            }
        }
        //create and position tiles
        TileGenerator rtg;
        if (levelTile.TryGetComponent<TileGenerator>(out rtg))
        {
            rtg.Init(biome, startingPOS, roomTilesDataList, true);
        }
        //create return list of tiles
        List<GameObject> tilesList = new List<GameObject>();
        foreach (var row  in roomTilesDataList)
        {
            foreach (var tile in row)
            {
                tilesList.Add(tile.tile);
            }
        }
        return tilesList;
    }
}