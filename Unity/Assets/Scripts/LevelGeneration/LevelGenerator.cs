using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Concurrent;
using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for creating the level by algorythmically generating the blocks
// of which the level will consist
// 
// Ver. 0.01: 12/09/2025: Samuel Hogan
// + barebones level generation architecture
//
// Ver. 0.02: 18/09/2025: Samuel Hogan
// + Straight block prefab is in place and can now generate a straight line level of any length (within reason)
//
// Ver. 0.03: 19/09/2025: Samuel Hogan
// + added numberOfBlocks public int to test different level lengths more quickly
// + added block scale options
//
// Ver. 0.04: 20/09/2025: Samuel Hogan
// - removed StraightBlockPrefab
// + reworked prefab to use a LevelBlockSelector component, the intent was to make the prefab less clunky
//
// Ver. 0.05: 21/09/2025: Samuel Hogan
// + added "snake" level generation
//
// Ver. 0.06: 22/09/2025: Samuel Hogan
// + fixed straight line generation due to changes to functionality while making snake level generator
//
// Ver. 0.07: 22/09/2025: Samuel Hogan
// + fixed rotation on Exit block
//
// Ver. 0.08: 23/09/2025: Samuel Hogan
// + added level as member variable
// + added comments for clarity
// + fixed exit rotation
//
// Ver. 0.09: 26/09/2025: Samuel Hogan
// + Modified level bahaviour to instantiate a gameobject as opposed to a member variable
// + Added NavMesh baking functionality
// + Added error catch for LevelBlockSelector in case it's empty
//
// Ver. 0.10: 29/09/2025: Samuel Hogan
// + Added FavourNorth member variable to make the level generally generate in the northern direction (positive z)
//
// Ver. 0.11: 02/10/2025: Samuel Hogan
// + added null check to isGenerated test, how isGenerated got here still unclear
// + replaced all instances of "block" with "tile"
//
// Ver. 0.12: 05/10/2025: Samuel Hogan
// + restructured member variables
// + renamed GenerateSnakeLevel to GenerateLevel and removed arguments
// + replaced all use of "length" in GenerateLevel with "m_numberOfTiles"
// + level length and number of turns are now randomized
// + changed GenerateLevel from bool to int and created error codes
// - removed straight level generation
//
// Ver. 0.13: 06/10/2025: Samuel Hogan
// + Implemented scriptable object checking
//
// Ver. 0.14: 07/10/2025: Samuel Hogan
// - Removed LevelParameters struct
//
// Ver. 0.15: 08/10/2025: Filipe Botelho
// + Init function that takes in the node type and uses SelectLevelDataScriptableObject to pull the matching SO
// + moved spawn Enemies logic into it's own function
//
// Ver. 0.16: 08/10/2025: Filipe Botelho
// + added currentBiome var to keep track of currently used biome
// + added EBiome param to TileSelector.ChooseLevelTilePrefab(path[i], currentBiome, orientation).GetComponent<LevelTile>();
//
// Ver. 0.17: 08/10/2025: Filipe Botelho
// + force the entrance tile to open to the north
//
// Ver. 0.18: 15/10/2025: Filipe Botelho
// + GenerateBossLevel, SelectBossRoomDataScriptableObject,spawnBoss,CalculatePrefabSize all added to generate the boss level
//
// Ver. 0.19: 18/10/2025: Filipe Botelho
// + GenerateRestLevel will generate the restroom
//

//public struct LevelParamaters
//{
//    public int minTileCount;
//    public int maxTileCount;

//    public int minBranchCount;
//    public int maxBranchCount;

//    public int minBranchDepth; // the minimum number of times a branch can subdivide
//    public int maxBranchDepth; // the maximum number of times a branch can subdivide

//}

//data for the node type and the SO LevelData
[System.Serializable]
public struct LevelTypes
{
    [SerializeField] public ENodeType nodeType;
    [SerializeField] public LevelData levelData;
}
[System.Serializable]
public struct SBossRoomData
{
    [SerializeField] public EBiome BiomeBoss;
    [SerializeField] public BossRoomScriptableObject bossRoomScriptableObject;
}

public class LevelGenerator : MonoBehaviour
{

    LevelData levelData;
    //TODO make a struct with all important prefabs like exit sigh etc
    [SerializeField] GameObject TempRestRoomSign;
    [SerializeField] GameObject TempRestRoomBrigedTile;
    [SerializeField] GameObject TempExitPrefab;

    public List<LevelTypes> levelTypesList = new List<LevelTypes>();
    [SerializeField] List<SBossRoomData> bossRoomList = new List<SBossRoomData>();
    //LevelTileSelector levelTileSelector;

    //public GameObject StraightTilePrefab;

    public uint m_minTileCount = 7;
    public uint m_maxTileCount = 15;

    public uint m_minTurnCount = 0;
    public uint m_maxTurnCount = 10;

    public uint m_minBranchCount = 0;
    public uint m_maxBranchCount = 3;

    public uint m_minBranchDepth = 0;
    public uint m_maxBranchDepth = 2;

    public uint m_difficulty = 1;


    public int m_numberOfTiles;
    public int m_numberOfTurns;

    public float m_tileScale = 1.0f;

    //public bool generateStraightLevelOnStart = false;
    public bool temp_generateSnakeLevelOnStart = false; // will eventually be removed


    //public int temp_SnakeLength = 10;
    //public int temp_SnakeTurns = 4;

    //public bool temp_fixedExitTile = true; // if true, turns cannot be greater than OR equal to length

    public float favourNorth = 0.5f; // value from 0 to 1, represents the percent chance of a corner turning to the north

    public GameObject levelPrefab;

    //public Level level = null;

    bool isGenerated = false;

    EBiome currentBiome;
    ENodeType currentLevelType;

    public void Init(ENodeType nodeType, EBiome biome)
    {
        levelData = SelectLevelDataScriptableObject(nodeType);
        currentLevelType = nodeType;
        currentBiome = biome;
        if (levelData != null)
        {
            m_minTileCount = levelData.minTileCount;
            m_maxTileCount = levelData.maxTileCount;

            m_minTurnCount = levelData.minTurnCount;
            m_maxTurnCount = levelData.maxTurnCount;

            m_minBranchCount = levelData.minBranchCount;
            m_maxBranchCount = levelData.maxBranchCount;

            m_minBranchDepth = levelData.minBranchDepth;
            m_maxBranchDepth = levelData.maxBranchDepth;
        }
    }

    LevelData SelectLevelDataScriptableObject(ENodeType nodeType)
    {
        foreach (var data in levelTypesList)
        {
            if (data.nodeType == nodeType)
            {
                return data.levelData;
            }
        }
        return null;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //// for now we will generate a level straight away
        //if (generateStraightLevelOnStart)
        //{
        //    //GenerateStraightLevel(numberOfTiles);
        //}

        //if (levelData != null)
        //{
        //    m_minTileCount =    levelData.minTileCount;
        //    m_maxTileCount =    levelData.maxTileCount;

        //    m_minTurnCount =    levelData.minTurnCount;
        //    m_maxTurnCount =    levelData.maxTurnCount;

        //    m_minBranchCount =  levelData.minBranchCount;   
        //    m_maxBranchCount =  levelData.maxBranchCount;

        //    m_minBranchDepth =  levelData.minBranchDepth;
        //    m_maxBranchDepth =  levelData.maxBranchDepth;
        //}
    



        //if (temp_generateSnakeLevelOnStart)
        //{
        //    int errorCode = GenerateLevel(/*temp_SnakeLength, temp_SnakeTurns*/);
        //    if(errorCode == 0)
        //    {
        //        Debug.Log("Level generated successfully");
        //    }
        //    else if(errorCode == 1)
        //    {
        //        Debug.Log("Error 1: Illegal parameters when generating level");
        //    }
        //    else if(errorCode == 2)
        //    {
        //        Debug.Log("Error 2: Level script component does not exist");
        //    }
        //    else if(errorCode == 3)
        //    {
        //        Debug.Log("Error 3: Tile selector component does not exist");
        //    }
        //    else
        //    {
        //        Debug.Log("Unkown Error when generating level");
        //    }
            
        //    //if (temp_success == false)
        //    //{
        //    //    int bp = 5;
        //    //    bp += 4;
        //    //    Debug.Log("level failed to generate");
        //    //}
        //}

    }

    // Update is called once per frame
    void Update()
    {
        //if (!isGenerated)
        //{
        //    //Debug.Log("Level Generator");
        //    EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();
        //    if (enemyManager != null)
        //    {
        //        enemyManager.SpawnEnemies();
        //        isGenerated = true;
        //    }
        //}
    }
    void SpawnEnemies()
    {

        ////TODO spawn enemies bassed on node type and difficulty
        EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.SpawnEnemies();
        }
    }
    public void AdjustParametersByDifficulty()
    {
        Debug.Log("Level Parameters would be adjusted based on dynamic difficulty level");
    }

    //public bool GenerateStraightLevel(int length = 5)
    //{
    //    if (length <= 1)
    //    {
    //        // levels with a length of 1 are invalid at this point
    //        return false;
    //    }

    //    LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
    //    if (TileSelector == null)
    //    {
    //        // something went wrong, LevelTileSelector does not exist when it should
    //        int bp = 5;
    //        bp += 3;
    //        return false;
    //    }

    //    // create and initialize a new level

    //    GameObject levelGO = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
    //    Level level = levelGO.GetComponent<Level>();
    //    if (level == null)
    //    {
    //        return false;
    //    }
    //    level.InitializeLevel(length);


    //    // generate entrance tile
    //    //GameObject startTileGO = Instantiate(TileSelector.ChooseLevelTilePrefab(ETileType.Straight), Vector3.zero, Quaternion.identity);
    //    //levelTileSelector.ChooseLevelTile(ETileType.Straight); // TODO: implement random Tile of type selector

    //    LevelTile startTile = TileSelector.ChooseLevelTilePrefab(ETileType.Straight).GetComponent<LevelTile>();

    //    // create the entrance joint (functionality to be implemented)
    //    startTile.SetSouthSide(ETileJointType.Entrance);

    //    level.AddTile((length + 1) / 2, (length + 1) / 2, 0, startTile);

    //    // generate centre tiles
    //    for (int i = 1; i < length - 1; i++)
    //    {
    //        LevelTile midTile = TileSelector.ChooseLevelTilePrefab(ETileType.Straight).GetComponent<LevelTile>();

    //        //GameObject levelTile = Instantiate(TileSelector.ChooseLevelTilePrefab(ETileType.Straight), Vector3.zero, Quaternion.identity);

    //        //LevelTile levelTileMesh = levelTile.GetComponent<LevelTile>();

    //        level.AddTile((length + 1) / 2, (length + 1) / 2 + i, i, midTile);
    //    }


    //    // generate exit tile
    //    LevelTile endTile = TileSelector.ChooseLevelTilePrefab(ETileType.Exit).GetComponent<LevelTile>();

    //    // create the exit joint (functionality to be implemented)
    //    endTile.SetNorthSide(ETileJointType.Exit);

    //    level.AddTile((length + 1) / 2, (length + 1) / 2 + length - 1, length - 1, endTile);

    //    // catches illegal scales
    //    if (tileScale <= 0)
    //    {
    //        tileScale = 1.0f;
    //    }

    //    // ensure Tiles are in the correct world positions
    //    level.PositionTiles(this, tileScale);
    //    return true;
    //}
    public int GenerateLevel()
    {
        switch (currentLevelType)
        {
            case ENodeType.NormalCombat:
                return GenerateNormalCombatLevel();
            case ENodeType.EliteCombat:
                return GenerateNormalCombatLevel();//TODO switch to EliteCombat
            case ENodeType.Rest:
                return GenerateRestLevel();//TODO switch to Rest
            case ENodeType.TimeTrial:
                break;
            case ENodeType.Puzzle:
                break;
            case ENodeType.Boss:
                return GenerateBossLevel();
            case ENodeType.Goosed:
                return GenerateNormalCombatLevel();//TODO switch to Goosed
            case ENodeType.Closed:
                break;
            case ENodeType.Ranger:
                break;
            case ENodeType.MAX:
                break;
            default:
                break;
        }

        return 0;
    }
    public int GenerateNormalCombatLevel(/*int length, int turnCount*/)
    {
        //if (turnCount > length || length <= 1 || turnCount < 0 || (temp_fixedExitTile && turnCount >= length)) // ensure no illegal paramaters are in play
        //{
        //    return false;
        //}


        // check that parameters are safe

        if (m_minTileCount > m_maxTileCount ||          // make sure min and max are in the right order
            m_minTileCount <= 1 ||                      // make sure minimum length is at least 2
            m_minTurnCount > m_maxTurnCount ||          // make sure min and max are in the right order
            m_maxTurnCount > m_maxTileCount - 2 ||      // make sure there cannot be more turns than there are tiles
            m_minBranchCount > m_maxBranchCount ||      // make sure min and max are in the right oreder
            m_maxBranchCount > m_minTileCount - 2 ||    // make sure there are not more branches than there are tiles TODO: solve for turn consideration
            m_minBranchDepth > m_maxBranchDepth ||      // make sure min and max are in the right order
            m_maxBranchDepth > m_minTileCount / 2)      // would result in a level being too wide compared to length
        {
            return 1;
        }

        bool safe = true;

        int temp_randomizationIterations = 0;

        //int length = 0;
        //int turnCount = 0;

        do
        {
            m_numberOfTiles = Random.Range((int)m_minTileCount, (int)m_maxTileCount);

            if (m_maxTurnCount > m_numberOfTiles - 2)
            {
                m_numberOfTurns = Random.Range((int)m_minTurnCount, m_numberOfTiles - 2);
            }
            else
            {
                m_numberOfTurns = Random.Range((int)m_minTurnCount, (int)m_maxTurnCount);
            }

            if (m_numberOfTurns >= m_numberOfTiles - 1)
            {
                safe = false;
            }
            else
            {
                safe = true;
            }

            temp_randomizationIterations++;
        } while (safe == false);

        Debug.Log("Number of times needed to attempt to randomize: " + temp_randomizationIterations);




        int corners = m_numberOfTurns; // set turn number
        int straights = m_numberOfTiles - m_numberOfTurns - 2; // set straight number
        //if (temp_fixedExitTile) // if the last Tile is fixed as an exit, remove one straight Tile from the "deck"
        //{
        //    straights--;
        //}


        ETileType[] path = new ETileType[m_numberOfTiles];
        ETileJointDirection[] criticalPath = new ETileJointDirection[m_numberOfTiles];

        path[0] = ETileType.Entrance;

        for (int i = 1; i < m_numberOfTiles - 1; i++) // determine order of straight and corner Tiles
        {
            //if (temp_fixedExitTile && i == length - 1) // if the exit Tile is fixed, set it as exit Tile at end of loop
            //{
            //    path[i] = ETileType.Exit;
            //    continue;
            //}
            if (corners == 0)
            {
                path[i] = ETileType.Straight;
                straights--;
                continue;
            }
            if (straights == 0)
            {
                path[i] = ETileType.Corner;
                corners--;
                continue;
            }

            float turnRand = Random.Range(1, 100);

            float cornerOdds = corners * 100.0f / (corners + straights);

            if (turnRand <= cornerOdds)
            {
                path[i] = ETileType.Corner;
                corners--;
            }
            else
            {
                path[i] = ETileType.Straight;
                straights--;
            }
        }

        path[m_numberOfTiles - 1] = ETileType.Exit;


        // generate a path that does not overlap with itself

        ETileJointDirection direction = ETileJointDirection.North; // start in the north direction because player "enters" from south


        // create a new level
        GameObject levelGO = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        if (level == null)
        {
            return 2;
        }

        bool success = true;

        do // create a level layout that does not overlap with itself
        {
            direction = ETileJointDirection.North;
            success = true; // bool must be reset each attempt

            level.InitializeLevel(m_numberOfTiles);
            level.CachePosition((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2); // first position is fixed as center of map
            Vector2Int nextTile = new Vector2Int((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2);


            for (int i = 0; i < m_numberOfTiles; i++) // attempt to generate a level
            {

                if (path[i] == ETileType.Straight || path[i] == ETileType.Entrance || path[i] == ETileType.Exit) // if the current Tile is straight, continue in the same current direction for the next Tile
                {
                    switch (direction)
                    {
                        case ETileJointDirection.North:
                            {
                                nextTile.y += 1;
                                break;
                            }
                        case ETileJointDirection.East:
                            {
                                nextTile.x += 1;
                                break;
                            }
                        case ETileJointDirection.South:
                            {
                                nextTile.y -= 1;
                                break;
                            }
                        case ETileJointDirection.West:
                            {
                                nextTile.x -= 1;
                                break;
                            }
                    }
                    if (level.CheckPosition(nextTile.x, nextTile.y)) // ensure that Tile in front of Tile is safe
                    {
                        level.CachePosition(nextTile.x, nextTile.y); // mark that Tile as occupied
                    }
                    else // straight line leads to collision, generate path again
                    {
                        success = false;
                        break;
                    }

                    criticalPath[i] = direction; // store the direction


                }
                else
                {
                    ETileJointDirection dirToCheck = ETileJointDirection.North; // initialize direction to check

                    bool checkLeftFirst = true;
                    if (direction == ETileJointDirection.East || direction == ETileJointDirection.West)
                    {
                        switch (direction)
                        {
                            case ETileJointDirection.East:
                                {
                                    float randValue = Random.Range(0.01f, 1.0f);
                                    checkLeftFirst = randValue <= favourNorth;
                                    break;
                                }
                            case ETileJointDirection.West:
                                {
                                    checkLeftFirst = Random.Range(0.01f, 1.0f) > favourNorth;
                                    break;
                                }
                        }
                    }
                    else
                    {
                        checkLeftFirst = Random.Range(0, 100) % 2 == 0;
                    }


                    bool posIsFree = false;
                    for (int dir = 0; dir < 1; dir++) // check two directions, randomize which is checked first
                    {

                        if (
                                    (direction == ETileJointDirection.East && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                            || (direction == ETileJointDirection.West && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check the north direction
                            dirToCheck = ETileJointDirection.North;
                        }
                        else if (
                                    (direction == ETileJointDirection.North && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.South && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check east direction
                            dirToCheck = ETileJointDirection.East;
                        }
                        else if (
                                    (direction == ETileJointDirection.East && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.West && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check south direction
                            dirToCheck = ETileJointDirection.South;
                        }
                        else if (
                                    (direction == ETileJointDirection.North && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.South && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check west direction
                            dirToCheck = ETileJointDirection.West;
                        }
                        else
                        {
                            // this should never be run
                            int temp_bp = 5;
                            temp_bp += 72;
                        }
                        if (level.CheckPosition(nextTile.x, nextTile.y, dirToCheck)) // check the Tile in the designated direction
                        {
                            switch (dirToCheck)
                            {
                                case ETileJointDirection.North:
                                    {
                                        nextTile.y += 1;
                                        break;
                                    }
                                case ETileJointDirection.East:
                                    {
                                        nextTile.x += 1;
                                        break;
                                    }
                                case ETileJointDirection.South:
                                    {
                                        nextTile.y -= 1;
                                        break;
                                    }
                                case ETileJointDirection.West:
                                    {
                                        nextTile.x -= 1;
                                        break;
                                    }
                            }
                            level.CachePosition(nextTile.x, nextTile.y);
                            direction = dirToCheck;
                            criticalPath[i] = direction; // store the direction
                            posIsFree = true;
                            break;
                        }
                    }

                    if (posIsFree == false)
                    {
                        success = false;
                    }

                }
            }


        } while (success == false);

        //if (temp_fixedExitTile)
        //{
        //    path[length - 1] = ETileType.Exit;
        //}


        // instantiate Tiles
        Vector2Int pos = new Vector2Int((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2); // start position on map
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();

        if (TileSelector == null)
        {
            return 3;
        }

        TileSelector.SetLevel(level);

        for (int i = 0; i < m_numberOfTiles; i++)
        {
            int orientation = 0; // initialize orientation
            ETileJointDirection lastDirection = ETileJointDirection.North; // initialize last direction
            if (i == 0)
            {
                lastDirection = ETileJointDirection.North;
            }
            else
            {
                lastDirection = criticalPath[i - 1]; // determine last direction
            }

            if (path[i] == ETileType.Straight || path[i] == ETileType.Entrance || path[i] == ETileType.Exit)
            {
                orientation = (int)criticalPath[i];
            }
            else
            {
                switch (lastDirection)
                {
                    case ETileJointDirection.North:
                        {
                            if (criticalPath[i] == ETileJointDirection.East) // bottom right turn
                            {
                                orientation = 0;
                            }
                            else // bottom left turn
                            {
                                orientation = 1;
                            }
                            break;
                        }
                    case ETileJointDirection.East:
                        {
                            if (criticalPath[i] == ETileJointDirection.North) // top left turn
                            {
                                orientation = 2;
                            }
                            else // bottom left turn
                            {
                                orientation = 1;
                            }
                            break;
                        }
                    case ETileJointDirection.South:
                        {
                            if (criticalPath[i] == ETileJointDirection.East) // top right turn
                            {
                                orientation = 3;
                            }
                            else // top left turn
                            {
                                orientation = 2;
                            }
                            break;
                        }
                    case ETileJointDirection.West:
                        {
                            if (criticalPath[i] == ETileJointDirection.North) // top right turn
                            {
                                orientation = 3;
                            }
                            else // bottom right turn
                            {
                                orientation = 0;
                            }
                            break;
                        }
                }

            }

            if (i == 0) // Ver. 0.17 force entrace tile to open north
            {
                orientation = 2;
            }

            LevelTile newTile = TileSelector.ChooseLevelTilePrefab(path[i], currentBiome, orientation).GetComponent<LevelTile>();
            newTile.SetOrientation(orientation);
            if (i == 0)
            {
                newTile.SetSouthSide(ETileJointType.Entrance);
            }

            level.AddTile(pos.x, pos.y, i, newTile);

            switch (criticalPath[i])
            {
                case ETileJointDirection.North:
                    {
                        pos.y += 1;
                        break;
                    }
                case ETileJointDirection.East:
                    {
                        pos.x += 1;
                        break;
                    }
                case ETileJointDirection.South:
                    {
                        pos.y -= 1;
                        break;
                    }
                case ETileJointDirection.West:
                    {
                        pos.x -= 1;
                        break;
                    }
            }

            if (i == m_numberOfTiles)
            {
                switch (criticalPath[i])
                {
                    case ETileJointDirection.North:
                        {
                            newTile.SetNorthSide(ETileJointType.Exit);
                            break;
                        }
                    case ETileJointDirection.East:
                        {
                            newTile.SetEastSide(ETileJointType.Exit);
                            break;
                        }
                    case ETileJointDirection.South:
                        {
                            newTile.SetSouthSide(ETileJointType.Exit);
                            break;
                        }
                    case ETileJointDirection.West:
                        {
                            newTile.SetWestSide(ETileJointType.Exit);
                            break;
                        }
                }
            }
        }

        // catches illegal scales
        if (m_tileScale <= 0)
        {
            m_tileScale = 1.0f;
        }

        // ensure Tiles are in the correct world positions
        level.PositionTiles(this, m_tileScale);

        level.BakeNavMesh();

        Debug.Log("Level length: " + m_numberOfTiles);
        Debug.Log("Number of turns on critical path: " + m_numberOfTurns);
        Debug.Log("yeah");
        Debug.Log("yup");
        for (int i = 0; i < m_numberOfTiles; i++)
        {
            Debug.Log("Tile at position " + (i + 1) + ": ----------------------------------------------------------------------------------------------------");

            switch (path[i])
            {
                case ETileType.Straight:
                    {
                        Debug.Log("Type: Straight");
                        break;
                    }
                case ETileType.Corner:
                    {
                        Debug.Log("Type: Corner");
                        break;
                    }
                case ETileType.Entrance:
                    {
                        Debug.Log("Type: Entrance (Straight)");
                        break;
                    }
                case ETileType.Exit:
                    {
                        Debug.Log("Type: Exit (Straight)");
                        break;
                    }
                default:
                    {
                        Debug.Log("Other type or error");
                        break;
                    }
            }

            switch(criticalPath[i])
            {
                case ETileJointDirection.North:
                    {
                        Debug.Log("Direction: North (0)");
                        break;
                    }
                case ETileJointDirection.East:
                    {
                        Debug.Log("Direction: East (1)");
                        break;
                    }
                case ETileJointDirection.South:
                    {
                        Debug.Log("Direction: East (2)");
                        break;
                    }
                case ETileJointDirection.West:
                    {
                        Debug.Log("Direction: West (3)");
                        break;
                    }
                default:
                    {
                        Debug.Log("DIRECTION ERROR, OH NO, THIS IS BAD, IF YOU SEE THIS, SCREENSHOT ALL PREVIOUS MESSAGES ABOUT THIS LEVEL AND SEND IT TO HOGAN ALONG WITH A SCREENSHOT OF THE LEVEL FROM A TOP VIEW WITH POSITIVE Z IN THE TOP OF THE SCREEN, thanks");
                        break;
                    }
            }

        }
        SpawnEnemies();//TODO spawn enemies bassed on node type and difficulty
        
        return 0;
    }
    public int GenerateBossLevel()
    {
        BossRoomScriptableObject bossRoomData = SelectBossRoomDataScriptableObject(currentBiome);
        if (bossRoomData == null)
            return 1;
        Vector2 roomDimensions = bossRoomData.roomDimensions;
        GameObject bossPrefab = bossRoomData.bossPrefab;

        //used to create the entrance tile
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
        GameObject levelGO = Instantiate(levelPrefab, this.transform.position, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        level.InitializeLevel(1);
        TileSelector.SetLevel(level);
        LevelTile entranceTile = TileSelector.ChooseLevelTilePrefab(ETileType.Entrance, currentBiome, 2).GetComponent<LevelTile>();
        entranceTile.transform.localScale = new Vector3(m_tileScale, m_tileScale, m_tileScale);

        //calculate tile size and starting position
        Vector3 tileSize = CalculatePrefabSize(entranceTile.gameObject);
        float x = entranceTile.transform.position.x - (tileSize.x * (int)(roomDimensions.x/2));
        float z = entranceTile.transform.position.z + tileSize.z;


        //list used to tell CreateRoom where the room should have an opening
        Dictionary<Vector2, List<ETileBoundaryCardinal>> openingsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
        TileSelector.UpdateOpeningList(ref openingsList, new Vector2(2, 0), ETileBoundaryCardinal.South);

        //create room
        List<GameObject>tileList = TileSelector.CreateRoom(currentBiome, roomDimensions,new Vector3(x,0,z), openingsList,new Vector3(m_tileScale, m_tileScale, m_tileScale));

        //find center point of room and spawn boss
        Vector3 bossPOS = tileList[tileList.Count / 2].transform.position;//TODO this is not the center use roomDimensions x/2 y/2
        spawnBoss(bossPrefab,bossPOS);

        return 0;
    }
    BossRoomScriptableObject SelectBossRoomDataScriptableObject(EBiome biome)
    {
        foreach (var data in bossRoomList)
        {
            if (data.BiomeBoss == biome)
            {
                return data.bossRoomScriptableObject;
            }
        }
        return null;
    }
    void spawnBoss(GameObject bossToSpawn,Vector3 spawnPOS)
    {
        spawnPOS.y += 5;
        
        GameObject bossObj = Instantiate(bossToSpawn, spawnPOS, Quaternion.AngleAxis(90, Vector3.up));
    }
    int GenerateRestLevel()
    {
        //TODO create a bridge prefab for each biome
        Vector2 entranceRoomDimensions = new Vector2(3,2);
        Vector2 pathDimensions = new Vector2(3, 1);
        Vector2 rewardRoomDimentions = new Vector2(2, 3);
        Vector3 tileScale = new Vector3(m_tileScale, m_tileScale, m_tileScale);

        //used to create the entrance tile
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
        GameObject levelGO = Instantiate(levelPrefab, this.transform.position, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        level.InitializeLevel(1);
        TileSelector.SetLevel(level);
        LevelTile entranceTile = TileSelector.ChooseLevelTilePrefab(ETileType.Entrance, currentBiome, 2).GetComponent<LevelTile>();
        entranceTile.transform.localScale = tileScale;

        //calculate tile size and starting position
        Vector3 tileSize = CalculatePrefabSize(entranceTile.gameObject);
        float x = entranceTile.transform.position.x - (tileSize.x * (int)(entranceRoomDimensions.x / 2));
        float z = entranceTile.transform.position.z + tileSize.z;

        //list used to tell CreateRoom where the room should have an opening
        Dictionary<Vector2, List<ETileBoundaryCardinal>> entranceOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
        TileSelector.UpdateOpeningList(ref entranceOpeningsList, new Vector2(1, 0), ETileBoundaryCardinal.South);
        TileSelector.UpdateOpeningList(ref entranceOpeningsList, new Vector2(0, 1), ETileBoundaryCardinal.West);
        TileSelector.UpdateOpeningList(ref entranceOpeningsList, new Vector2(2, 1), ETileBoundaryCardinal.East);

        //create room
        List<GameObject> entranceRoomTileList = TileSelector.CreateRoom(currentBiome, entranceRoomDimensions, new Vector3(x, 0, z), entranceOpeningsList, tileScale);
        Vector3 signPOS = entranceRoomTileList[1].transform.position;
        GameObject signObj = Instantiate(TempRestRoomSign, signPOS, Quaternion.identity);

        //items
        {
            //list used to tell CreateRoom where the room should have an opening
            Dictionary<Vector2, List<ETileBoundaryCardinal>> itemPathOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.East);
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.North);
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.South);
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.West);

            float xItemPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.x - (tileSize.x * pathDimensions.x);
            float zItemPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.z;

            List<GameObject> itemPathTileList = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(xItemPath, 0, zItemPath), itemPathOpeningsList, tileScale);
            
            //bridge
            Vector3 bridgePOS = itemPathTileList[^1].transform.position;
            //bridgePOS.x -= tileSize.x / 2;
            GameObject bridgeObj = Instantiate(TempRestRoomBrigedTile, bridgePOS, Quaternion.AngleAxis(-90, Vector3.up));
            bridgeObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            OneWayBoxCollider owbc;
            owbc = bridgeObj.GetComponentInChildren<OneWayBoxCollider>();
            owbc.entryDirection.x = -1;

            //create item room
            Dictionary<Vector2, List<ETileBoundaryCardinal>> itemRoomOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            itemRoomOpeningsList.Add(new Vector2(1, 1), new List<ETileBoundaryCardinal>() { ETileBoundaryCardinal.East });

            float xItemRoom = itemPathTileList[0].transform.position.x - (tileSize.x * rewardRoomDimentions.x);
            float zItemRoom = itemPathTileList[0].transform.position.z - tileSize.x;
            List<GameObject> itemRoomTileList = TileSelector.CreateRoom(currentBiome, rewardRoomDimentions, new Vector3(xItemRoom, 0, zItemRoom), itemRoomOpeningsList, tileScale);

            //healing room exit
            Vector3 pos = new Vector3(itemRoomTileList[2].transform.position.x, 0, itemRoomTileList[2].transform.position.z);
            GameObject itemExit = Instantiate(TempExitPrefab, pos, Quaternion.AngleAxis(90, Vector3.up));
        }

        //healing
        {
            //list used to tell CreateRoom where the room should have an opening
            Dictionary<Vector2, List<ETileBoundaryCardinal>> healingPathOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.East);
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.West);
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.North);
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.South);

            float xHealingPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.x + (tileSize.x * pathDimensions.x);
            float zHealingPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.z;

            List<GameObject> healingTileList = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(xHealingPath, 0, zHealingPath), healingPathOpeningsList, tileScale);
            
            //Bridge
            Vector3 bridgePOS = healingTileList[0].transform.position;

            GameObject bridgeObj = Instantiate(TempRestRoomBrigedTile, bridgePOS, Quaternion.AngleAxis(90, Vector3.up));
            bridgeObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f); ;
            OneWayBoxCollider owbc;
            owbc = bridgeObj.GetComponentInChildren<OneWayBoxCollider>();
            owbc.entryDirection.x = 1;

            //create Healing room
            Dictionary<Vector2, List<ETileBoundaryCardinal>> healingRoomOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref healingRoomOpeningsList, new Vector2(0, 1), ETileBoundaryCardinal.West);

            float xHealingRoom = healingTileList[^1].transform.position.x + tileSize.x;
            float zHealingRoom = healingTileList[^1].transform.position.z - tileSize.x;

            List<GameObject> healingRoomTileList = TileSelector.CreateRoom(currentBiome, rewardRoomDimentions, new Vector3(xHealingRoom, 0, zHealingRoom), healingRoomOpeningsList, tileScale);

            //healing room exit
            Vector3 pos =new Vector3(healingRoomTileList[3].transform.position.x,0, healingRoomTileList[3].transform.position.z);
            GameObject healingExit = Instantiate(TempExitPrefab, pos, Quaternion.AngleAxis(90, Vector3.up));
        }
        return 0;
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
}

