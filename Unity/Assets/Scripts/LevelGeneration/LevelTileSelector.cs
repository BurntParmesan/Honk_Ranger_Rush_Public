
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
// + RoomTileGenerator will generate all level tiles
//
public class LevelTileSelector : MonoBehaviour
{

    public GameObject TestStraightTile;
    public GameObject TestCornerTile;
    public GameObject TestEntranceTile;
    public GameObject TestExitTile;
    public GameObject RoomTile;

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

        return levelTile;
    }

    public GameObject ChooseLevelTilePrefab(ETileType tileType, EBiome biome,int orientation = 0) // current chooses the only level Tile available at the moment, in future will choose algorythmically
    {
        GameObject levelTilePrefab = null;
        switch (tileType)
        {
            case ETileType.Straight:
                {
                    levelTilePrefab = RoomTile;
                    break;
                }
            case ETileType.Corner:
                {
                    levelTilePrefab = RoomTile;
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
            LT.SetTileType(tileType, orientation);
        }

        RoomTileGenerator rtg;
        if (levelTile.TryGetComponent<RoomTileGenerator>(out rtg))
        {
            rtg.Init(biome, level.transform.position, LT.CreateSingleTileBoundary(levelTile, level.transform.position));
        }

        //PlaneLevelTileGenerator plbg;
        //if (levelTile.TryGetComponent<PlaneLevelTileGenerator>(out plbg))
        //{
        //    plbg.GenerateLevelTile(biome);
        //}


        //levelTile.transform.Rotate(new Vector3(0, 1, 0), orientation * 90);

        return levelTile;
    }
}