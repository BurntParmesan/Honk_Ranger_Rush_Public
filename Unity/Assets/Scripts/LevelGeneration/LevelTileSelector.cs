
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
// Ver. 0.07: 12/10/2025: Samuel Hogan
// + Added TJuction, Cross, and DeadEnd tile type support to ChooseLevelTilePrefab


public class LevelTileSelector : MonoBehaviour
{

    public GameObject TestStraightTile;
    public GameObject TestCornerTile;
    public GameObject TestTJunctionTile;
    public GameObject TestCrossTile;
    public GameObject TestDeadEndTile;
    public GameObject TestEntranceTile;
    public GameObject TestExitTile;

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

    public GameObject ChooseLevelTilePrefab(ETileType tileType, int orientation = 0) // current chooses the only level Tile available at the moment, in future will choose algorythmically
    {
        GameObject levelTilePrefab = null;
        switch (tileType)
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
        if(LT != null)
        {
            LT.SetTileType(tileType);
        }
        

        PlaneLevelTileGenerator plbg;
        if (levelTile.TryGetComponent<PlaneLevelTileGenerator>(out plbg))
        {
            plbg.GenerateLevelTile();
        }

        levelTile.transform.Rotate(new Vector3(0, 1, 0), orientation * 90);

        return levelTile;
    }
}