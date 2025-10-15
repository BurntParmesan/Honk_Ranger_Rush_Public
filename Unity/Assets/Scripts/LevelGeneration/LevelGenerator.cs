using TMPro.EditorUtilities;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.UI.GridLayoutGroup;
using NUnit.Framework;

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
// Ver. 0.14: 07/10/2025: Samuel Hogan
// + began new repo branch
// + added error notification for if level randomization iteration occurs 50 or more times along with displaying parameters that caused it
// + changed check for if tile being checked is the last in the list to detect correctly that it is the last tile, moved check to an
// else if statement after checking if it is the first in the series
//
// Ver. 0.15: 12/10/2025: Samuel Hogan
// + Added basic branch generation *NOTE: IT WAS NOT COMPLETED*
//
// Ver 0.16: 15/10/2025
// + Fixed and restructured Level Generation, now uses multiple funcitons

public struct Branch
{
    public bool isCriticalPath;
    public List<bool> turns;
    public List<LevelTile> tiles;
}


public class LevelGenerator : MonoBehaviour
{

    public LevelData levelData;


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
    public int m_numberOfBranches;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //// for now we will generate a level straight away
        //if (generateStraightLevelOnStart)
        //{
        //    //GenerateStraightLevel(numberOfTiles);
        //}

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




        if (temp_generateSnakeLevelOnStart)
        {
            int errorCode = GenerateLevel(/*temp_SnakeLength, temp_SnakeTurns*/);
            if (errorCode == 0)
            {
                Debug.Log("Level generated successfully");
            }
            else if (errorCode == 1)
            {
                Debug.Log("Error 1: Illegal parameters when generating level");
            }
            else if (errorCode == 2)
            {
                Debug.Log("Error 2: Level script component does not exist");
            }
            else if (errorCode == 3)
            {
                Debug.Log("Error 3: Tile selector component does not exist");
            }
            else
            {
                Debug.Log("Unkown Error when generating level");
            }

            //if (temp_success == false)
            //{
            //    int bp = 5;
            //    bp += 4;
            //    Debug.Log("level failed to generate");
            //}
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (!isGenerated)
        {
            //Debug.Log("Level Generator");
            EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();
            if (enemyManager != null)
            {
                enemyManager.SpawnEnemies();
                isGenerated = true;
            }
        }
    }

    public void AdjustParametersByDifficulty()
    {
        Debug.Log("Level Parameters would be adjusted based on dynamic difficulty level");
    }

    public int GenerateLevel(/*int length, int turnCount*/)
    {
        //if (turnCount > length || length <= 1 || turnCount < 0 || (temp_fixedExitTile && turnCount >= length)) // ensure no illegal paramaters are in play
        //{
        //    return false;
        //}


        // check that parameters are safe

        if (m_minTileCount > m_maxTileCount ||          // make sure min and max are in the right order
            m_minTileCount <= 1 ||                      // make sure minimum length is at least 2
            m_minTurnCount > m_maxTurnCount ||          // make sure min and max are in the right order
            m_maxTurnCount > m_maxTileCount /*- 2*/ ||      // make sure there cannot be more turns than there are tiles
            m_minBranchCount > m_maxBranchCount ||      // make sure min and max are in the right oreder
            m_maxBranchCount > m_minTileCount /*- 2*/ ||    // make sure there are not more branches than there are tiles TODO: solve for turn consideration
            m_minBranchDepth > m_maxBranchDepth ||      // make sure min and max are in the right order
            m_maxBranchDepth > m_minTileCount / 2)      // would result in a level being too wide compared to length
        {
            return 1;
        }

        // create a new level
        GameObject levelGO = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        if (level == null)
        {
            return 2;
        }


        bool safe = true;

        int temp_randomizationIterations = 0;

        //int length = 0;
        //int turnCount = 0;

        List<Branch> branches = new List<Branch>();

        Branch criticalPath = new Branch();
        criticalPath.isCriticalPath = true;
        criticalPath.turns = new List<bool>();
        criticalPath.tiles = new List<LevelTile>();


        do
        {
            m_numberOfTiles = Random.Range((int)m_minTileCount, (int)m_maxTileCount);

            if (m_maxTurnCount > m_numberOfTiles)
            {
                m_numberOfTurns = Random.Range((int)m_minTurnCount, m_numberOfTiles);
            }
            else
            {
                m_numberOfTurns = Random.Range((int)m_minTurnCount, (int)m_maxTurnCount);
            }


            if (m_maxBranchCount > m_numberOfTiles)
            {
                m_numberOfBranches = Random.Range((int)m_minBranchCount, m_numberOfTiles);
            }
            else
            {
                m_numberOfBranches = Random.Range((int)m_minBranchCount, (int)m_maxBranchCount);
            }




            if (m_numberOfTurns > m_numberOfTiles || m_numberOfBranches > m_numberOfTiles)
            {
                safe = false;
            }
            else
            {
                safe = true;
            }

            temp_randomizationIterations++;

            if (temp_randomizationIterations >= 50)
            {
                Debug.Log("Level randomization has taken at least 50 iterations, please screenshot the parameters in LevelData and send them to Hogan along with this message");


                Debug.Log("min tile count: " + m_minTileCount);
                Debug.Log("max tile count: " + m_maxTileCount);
                Debug.Log("min turn count: " + m_minTurnCount);
                Debug.Log("max turn count: " + m_maxTurnCount);
                Debug.Log("min branch count: " + m_minBranchCount);
                Debug.Log("max branch count: " + m_maxBranchCount);
                Debug.Log("min branch depth: " + m_minBranchDepth);
                Debug.Log("max branch depth: " + m_maxBranchDepth);
                Debug.Log("difficulty: " + m_difficulty);
                Debug.Log("======================================================================================================================================================");
                Debug.Log("");
            }

        } while (safe == false);

        Debug.Log("Number of times needed to attempt to randomize: " + temp_randomizationIterations);

        int corners = m_numberOfTurns; // set turn number
        int straights = m_numberOfTiles - m_numberOfTurns; // set straight number

        ShuffleTurnDeck(ref criticalPath, corners, straights);


        //// Add the entrance tile // logic moved into CacheCriticalPath function
        //{
        //    LevelTile entranceTile = new LevelTile();
        //    entranceTile.SetOrientation(0);
        //    entranceTile.SetNorthSide(ETileJointType.TileToTile);
        //    entranceTile.SetSouthSide(ETileJointType.Entrance);
        //    criticalPath.tiles.Add(entranceTile);
        //}

        CacheCriticalPath(ref level, ref criticalPath, ETileJointDirection.North);





        // generate a path that does not overlap with itself

        ETileJointDirection direction = ETileJointDirection.North; // start in the north direction because player "enters" from south

        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();

        /*
        // sort branch "cards"

        // Generate branches
        //==============================================================================================================================================

        bool branchesGeneratedSuccessfully = true;

        int branchGenerationIterations = 0;


        bool[] branchPath = new bool[(path.Length - 2) * 2]; // two bools for each tile along the critical path

        do
        {
            branchesGeneratedSuccessfully = true;

            for (int i = 0; i < branchPath.Length; i++) // reset and initialize branch locations
            {
                branchPath[i] = false;
            }

            int branchableTiles = m_numberOfTiles - 2;

            int maxBranches = (int)Mathf.Clamp(m_maxBranchCount, m_minBranchCount, branchableTiles);

            m_numberOfBranches = (int)Random.Range(m_minBranchCount, maxBranches);


            // simulate a deck of cards with total cards equal to branchableTiles, branchTiles equal to number of branches, and the rest as nonBranchTiles
            int nonBranchTiles = branchableTiles - m_numberOfBranches;
            int branchTiles = m_numberOfBranches;

            for (int i = 0; i < branchableTiles; i++)
            {
                if (nonBranchTiles == 0) // all remainging "cards" are branch tiles, set the tile to have a branch, decrease branch tile count, and continue
                {
                    branchPath[i] = true;
                    branchTiles--;
                    continue;
                }
                if (branchTiles == 0) // all remainging "cards" are non branch tiles, set the tile to have a branch, decrease branch tile count, and continue
                {
                    branchPath[i] = false;
                    nonBranchTiles--;
                    continue;
                }

                float branchOdds = branchTiles * 100 / (nonBranchTiles + branchTiles); // "draw" a "card" from the "deck"

                float branchRand = Random.Range(0, 100);

                if (branchRand <= branchOdds) // is a branch
                {
                    branchPath[i] = true;
                    branchTiles--;
                }
                else // is not a branch
                {
                    branchPath[i] = false;
                    nonBranchTiles--;
                }
            }

            // branch locations have been decided

            // levelTile.getOpenJoint(int position[first, second, third, or fourth])





            //// create a new level
            //GameObject levelGO = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
            //Level level = levelGO.GetComponent<Level>();
            //if (level == null)
            //{
            //    return 2;
            //}

            bool success = true;



            do // create a level layout that does not overlap with itself
            {
                level.Tiles.Clear();
                mainPathTiles.Clear();

                direction = ETileJointDirection.North;
                success = true; // bool must be reset each attempt

                level.InitializeLevel(m_numberOfTiles);
                level.CachePosition((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2); // first position is fixed as center of map
                Vector2Int nextTile = new Vector2Int((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2);


                for (int i = 0; i < m_numberOfTiles; i++) // attempt to generate a level
                {
                    int orientationValue = 5;



                    if (path[i] == ETileType.Straight || path[i] == ETileType.Entrance || path[i] == ETileType.Exit) // if the current Tile is straight, continue in the same current direction for the next Tile
                    {
                        if (path[i] == ETileType.Entrance)
                        {
                            orientationValue = 0;
                        }
                        else if (path[i] == ETileType.Exit)
                        {
                            orientationValue = (int)direction + 2;
                            if (orientationValue >= 4)
                            {
                                orientationValue -= 4;
                            }
                        }
                        else
                        {
                            orientationValue = (int)direction;
                        }
                        switch (direction)
                        {
                            case ETileJointDirection.North:
                                {
                                    nextTile.y += 1;
                                    //if (path[i] == ETileType.Entrance)
                                    //{
                                    //    newTile.SetNorthSide(ETileJointType.TileToTile);
                                    //    newTile.SetSouthSide(ETileJointType.Entrance);
                                    //}
                                    //else if (path[i] == ETileType.Exit)
                                    //{
                                    //    newTile.SetNorthSide(ETileJointType.Exit);
                                    //    newTile.SetSouthSide(ETileJointType.TileToTile);
                                    //}
                                    //else
                                    //{
                                    //    newTile.SetNorthSide(ETileJointType.TileToTile);
                                    //    newTile.SetSouthSide(ETileJointType.TileToTile);
                                    //}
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

                        criticalPath2[i] = direction; // store the direction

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
                                Debug.Log("ERROR in checking directions, contact Hogan, something went wrong");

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
                                criticalPath2[i] = direction; // store the direction
                                posIsFree = true;
                                // orientationValue = determin from this and previous direction
                                LevelTile newTileUntilIFigureOutAnotherWayToDoThisTODORemoveThis = new LevelTile();
                                //mainPathTiles.Add(new Vector3Int(nextTile.x, nextTile.y, newTileUntilIFigureOutAnotherWayToDoThisTODORemoveThis.CalculateConerOrientation(direction, criticalPath[i-1])));
                                orientationValue = newTileUntilIFigureOutAnotherWayToDoThisTODORemoveThis.CalculateConerOrientation(direction, criticalPath2[i - 1]);
                                break;
                            }
                        }

                        if (posIsFree == false)
                        {
                            success = false;
                        }
                        mainPathTiles.Add(new Vector3Int(nextTile.x, nextTile.y, orientationValue));

                    }




                    //LevelTile newTile = new LevelTile();// = TileSelector.ChooseLevelTile(path[i], (int)direction);

                    //newTile.SetTileType(path[i], (int)criticalPath[i]);

                    //level.AddTile(nextTile.x, nextTile.y, newTile);
                    //newTile.SetOrientation();


                    //level.Tiles.Add(newTile);

                    //level.AddTile(nextTile.x, nextTile.y, newTile);




                }


            } while (success == false);


            List<Vector3Int> branchPositions = new List<Vector3Int>(); // x = mapXPos, y = mapZPos, z = orientation




            // create branches
            for (int i = 0; i < branchPath.Length; i++)
            {

                if (branchPath[i] == true) // generate a branch at the given location
                {
                    int tileToCheck = i;
                    int sideToCheck = 1;
                    if (i < branchPath.Length / 2)
                    {
                        sideToCheck = 1;
                    }
                    else
                    {
                        sideToCheck = 2;
                        tileToCheck -= (branchPath.Length / 2);
                    }
                    Vector2Int position = new Vector2Int(level.Tiles[tileToCheck + 1].GetMapXPos(), level.Tiles[tileToCheck + 1].GetMapZPos());

                    if (position.x < 0 || position.y < 0)
                    {
                        int temp_bp = 0;
                        temp_bp++;
                    }

                    ETileJointDirection dirToCheck = level.Tiles[tileToCheck + 1].GetOpenJoint(sideToCheck);

                    ETileJointDirection reverseDirection = ETileJointDirection.ERROR;

                    Vector2Int positionBranchedFrom = position;

                    switch (dirToCheck)
                    {
                        case ETileJointDirection.North:
                            {
                                position.y += 1;
                                reverseDirection = ETileJointDirection.South;
                                break;
                            }
                        case ETileJointDirection.East:
                            {
                                position.x += 1;
                                reverseDirection = ETileJointDirection.West;
                                break;
                            }
                        case ETileJointDirection.South:
                            {
                                position.y -= 1;
                                reverseDirection = ETileJointDirection.North;
                                break;
                            }
                        case ETileJointDirection.West:
                            {
                                position.x -= 1;
                                reverseDirection = ETileJointDirection.East;
                                break;
                            }
                        default:
                            {
                                branchesGeneratedSuccessfully = false;
                                break;
                            }
                    }

                    if (level.CheckPosition(position.x, position.y) && branchesGeneratedSuccessfully) // if branchesGeneratedSuccessfully is false, don't bother checking the position
                    {
                        //LevelTile newTile = TileSelector.ChooseLevelTilePrefab(ETileType.DeadEnd, (int)dirToCheck).GetComponent<LevelTile>();
                        //newTile.SetOrientation((int)dirToCheck);

                        //newTile.SetSide(reverseDirection, ETileJointType.TileToTile);

                        branchPositions.Add(new Vector3Int(position.x, position.y, (int)dirToCheck));

                        level.CachePosition(position.x, position.y);
                        level.Tiles[tileToCheck + 1].SetSide(reverseDirection, ETileJointType.TileToTile);
                        //level.AddTile(position.x, position.y, newTile);
                    }

                }




            }





            branchGenerationIterations++;
        } while (branchesGeneratedSuccessfully == false);











        */



        //if (temp_fixedExitTile)
        //{
        //    path[length - 1] = ETileType.Exit;
        //}


        // instantiate Tiles
        Vector2Int pos = new Vector2Int((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2); // start position on map
        //LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();

        if (TileSelector == null)
        {
            return 3;
        }

        TileSelector.SetLevel(level);

        for (int i = 0; i < criticalPath.tiles.Count; i++)
        {
            level.AddTile(criticalPath.tiles[i].GetMapXPos(), criticalPath.tiles[i].GetMapZPos(), criticalPath.tiles[i]);
        }



        //for (int i = 0; i < m_numberOfTiles; i++)
        //{





        /*
            int orientation = 0; // initialize orientation
            ETileJointDirection lastDirection = ETileJointDirection.North; // initialize last direction
            if (i == 0)
            {
                lastDirection = ETileJointDirection.North;
            }
            else
            {
                lastDirection = criticalPath2[i - 1]; // determine last direction
            }

            if (path[i] == ETileType.Straight || path[i] == ETileType.Entrance || path[i] == ETileType.Exit)
            {
                orientation = (int)criticalPath2[i];
            }
            else
            {
                switch (lastDirection)
                {
                    case ETileJointDirection.North:
                        {
                            if (criticalPath2[i] == ETileJointDirection.East) // bottom right turn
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
                            if (criticalPath2[i] == ETileJointDirection.North) // top left turn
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
                            if (criticalPath2[i] == ETileJointDirection.East) // top right turn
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
                            if (criticalPath2[i] == ETileJointDirection.North) // top right turn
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



            LevelTile newTile = TileSelector.ChooseLevelTile(path[i], orientation);
            newTile.SetOrientation(orientation);
            */
        //if (i == 0) // first tile
        //{
        //    newTile.SetSouthSide(ETileJointType.Entrance);
        //    newTile.SetNorthSide(ETileJointType.TileToTile);
        //}
        //else if (i == m_numberOfTiles - 1) // last tile
        //{
        //    switch (criticalPath[i])
        //    {
        //        case ETileJointDirection.North:
        //            {
        //                newTile.SetNorthSide(ETileJointType.Exit);
        //                newTile.SetSouthSide(ETileJointType.TileToTile);
        //                break;
        //            }
        //        case ETileJointDirection.East:
        //            {
        //                newTile.SetEastSide(ETileJointType.Exit);
        //                newTile.SetWestSide(ETileJointType.TileToTile);

        //                break;
        //            }
        //        case ETileJointDirection.South:
        //            {
        //                newTile.SetSouthSide(ETileJointType.Exit);
        //                newTile.SetNorthSide(ETileJointType.TileToTile);
        //                break;
        //            }
        //        case ETileJointDirection.West:
        //            {
        //                newTile.SetWestSide(ETileJointType.Exit);
        //                newTile.SetEastSide(ETileJointType.TileToTile);
        //                break;
        //            }
        //    }
        //}
        //else // any tile along the way
        //{
        //    switch (criticalPath[i - 1])
        //    {
        //        case ETileJointDirection.North:
        //            {
        //                newTile.SetSide(ETileJointDirection.South, ETileJointType.TileToTile);
        //                break;
        //            }
        //        case ETileJointDirection.East:
        //            {
        //                newTile.SetSide(ETileJointDirection.West, ETileJointType.TileToTile);
        //                break;
        //            }
        //        case ETileJointDirection.South:
        //            {
        //                newTile.SetSide(ETileJointDirection.North, ETileJointType.TileToTile);
        //                break;
        //            }
        //        case ETileJointDirection.West:
        //            {
        //                newTile.SetSide(ETileJointDirection.East, ETileJointType.TileToTile);
        //                break;
        //            }
        //    }
        //    newTile.SetSide(criticalPath[i], ETileJointType.TileToTile);
        //}



        //level.AddTile(pos.x, pos.y,/* i,*/ newTile);
        ////mainPathTiles[i].x, mainPathTiles[i].y
        //switch (criticalPath2[i])
        //{
        //    case ETileJointDirection.North:
        //        {
        //            pos.y += 1;
        //            break;
        //        }
        //    case ETileJointDirection.East:
        //        {
        //            pos.x += 1;
        //            break;
        //        }
        //    case ETileJointDirection.South:
        //        {
        //            pos.y -= 1;
        //            break;
        //        }
        //    case ETileJointDirection.West:
        //        {
        //            pos.x -= 1;
        //            break;
        //        }
        //}

        //}






        //// Generate branches
        ////==============================================================================================================================================

        //bool branchesGeneratedSuccessfully = true;

        //int branchGenerationIterations = 0;

        //bool[] branchPath = new bool[(path.Length - 2) * 2]; // two bools for each tile along the critical path

        //do
        //{
        //    branchesGeneratedSuccessfully = true;

        //    for (int i = 0; i < branchPath.Length; i++) // reset and initialize branch locations
        //    {
        //        branchPath[i] = false;
        //    }

        //    int branchableTiles = m_numberOfTiles - 2;

        //    int maxBranches = (int)Mathf.Clamp(m_maxBranchCount, m_minBranchCount, branchableTiles);

        //    m_numberOfBranches = (int)Random.Range(m_minBranchCount, maxBranches);


        //    // simulate a deck of cards with total cards equal to branchableTiles, branchTiles equal to number of branches, and the rest as nonBranchTiles
        //    int nonBranchTiles = branchableTiles - m_numberOfBranches;
        //    int branchTiles = m_numberOfBranches;

        //    for (int i = 0; i < branchableTiles; i++)
        //    {
        //        if (nonBranchTiles == 0) // all remainging "cards" are branch tiles, set the tile to have a branch, decrease branch tile count, and continue
        //        {
        //            branchPath[i] = true;
        //            branchTiles--;
        //            continue;
        //        }
        //        if (branchTiles == 0) // all remainging "cards" are non branch tiles, set the tile to have a branch, decrease branch tile count, and continue
        //        {
        //            branchPath[i] = false;
        //            nonBranchTiles--;
        //            continue;
        //        }

        //        float branchOdds = branchTiles * 100 / (nonBranchTiles + branchTiles); // "draw" a "card" from the "deck"

        //        float branchRand = Random.Range(0, 100);

        //        if (branchRand <= branchOdds) // is a branch
        //        {
        //            branchPath[i] = true;
        //            branchTiles--;
        //        }
        //        else // is not a branch
        //        {
        //            branchPath[i] = false;
        //            nonBranchTiles--;
        //        }
        //    }

        //    // branch locations have been decided

        //    // levelTile.getOpenJoint(int position[first, second, third, or fourth])

        //    // create branches
        //    for (int i = 0; i < branchPath.Length; i++)
        //    {

        //        if (branchPath[i] == true) // generate a branch at the given location
        //        {
        //            int sideToCheck = 1;
        //            if (i < branchPath.Length / 2)
        //            {
        //                sideToCheck = 1;
        //            }
        //            else
        //            {
        //                sideToCheck = 2;
        //            }
        //            Vector2Int position = new Vector2Int(level.Tiles[i + 1].GetMapXPos(), level.Tiles[i + 1].GetMapZPos());

        //            if (position.x < 0 || position.y < 0)
        //            {
        //                int temp_bp = 0;
        //                temp_bp++;
        //            }

        //            ETileJointDirection dirToCheck = level.Tiles[i + 1].GetOpenJoint(sideToCheck);

        //            ETileJointDirection reverseDirection = ETileJointDirection.ERROR;

        //            switch (dirToCheck)
        //            {
        //                case ETileJointDirection.North:
        //                    {
        //                        position.y += 1;
        //                        reverseDirection = ETileJointDirection.South;
        //                        break;
        //                    }
        //                case ETileJointDirection.East:
        //                    {
        //                        position.x += 1;
        //                        reverseDirection = ETileJointDirection.West;
        //                        break;
        //                    }
        //                case ETileJointDirection.South:
        //                    {
        //                        position.y -= 1;
        //                        reverseDirection = ETileJointDirection.North;
        //                        break;
        //                    }
        //                case ETileJointDirection.West:
        //                    {
        //                        position.x -= 1;
        //                        reverseDirection = ETileJointDirection.East;
        //                        break;
        //                    }
        //                default:
        //                    {
        //                        branchesGeneratedSuccessfully = false;
        //                        break;
        //                    }
        //            }

        //            if (level.CheckPosition(position.x, position.y) && branchesGeneratedSuccessfully) // if branchesGeneratedSuccessfully is false, don't bother checking the position
        //            {

        //                LevelTile newTile = TileSelector.ChooseLevelTilePrefab(ETileType.DeadEnd, (int)dirToCheck).GetComponent<LevelTile>();
        //                newTile.SetOrientation((int)dirToCheck);

        //                newTile.SetSide(reverseDirection, ETileJointType.TileToTile);



        //                level.CachePosition(position.x, position.y);
        //                level.Tiles[i + 1].SetSide(reverseDirection, ETileJointType.TileToTile);
        //                level.AddTile(position.x, position.y, newTile);
        //            }


        //        }




        //    }





        //    branchGenerationIterations++;
        //} while (branchesGeneratedSuccessfully == false);



        // catches illegal scales
        if (m_tileScale <= 0)
        {
            m_tileScale = 1.0f;
        }

        for (int i = 0; i < level.Tiles.Count; i++)
        {
            level.Tiles[i].CorrectTileType();
            level.Tiles[i] = TileSelector.ChooseLevelTilePrefab(level.Tiles[i]).GetComponent<LevelTile>();
        }

        // ensure Tiles are in the correct world positions
        level.PositionTiles(this, m_tileScale);

        level.BakeNavMesh();

        Debug.Log("Level length: " + m_numberOfTiles);
        Debug.Log("Number of turns on critical path: " + m_numberOfTurns);
        Debug.Log("yeah");
        Debug.Log("yup");
        for (int i = 0; i < level.Tiles.Count; i++)
        {
            Debug.Log("Tile at position " + (i + 1) + ": ----------------------------------------------------------------------------------------------------");

            switch (level.Tiles[i].GetTileType())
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
                case ETileType.TJunction:
                    {
                        Debug.Log("Type: TJunction");
                        break;
                    }
                case ETileType.Cross:
                    {
                        Debug.Log("Type: Cross");
                        break;
                    }
                case ETileType.DeadEnd:
                    {
                        Debug.Log("Type: DeadEnd");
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

            /*

            Debug.Log("Position; x:" + level.Tiles[i].GetMapXPos() + ", y:" + level.Tiles[i].GetMapZPos());

            if (i < criticalPath2.Length)
            {
                switch (criticalPath2[i])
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
        */
        }



        return 0;
    }


    void ShuffleTurnDeck(ref Branch branch, int numTurns, int numStraights)
    {
        if (branch.turns == null)
        {
            branch.turns = new List<bool>();
        }
        int total = numTurns + numStraights;
        //branch.turns.Add(false); // represents the entrance tile
        for (int i = 0; i < total; i++) // determine order of straight and corner Tiles
        {
            //if (temp_fixedExitTile && i == length - 1) // if the exit Tile is fixed, set it as exit Tile at end of loop
            //{
            //    path[i] = ETileType.Exit;
            //    continue;
            //}
            if (numTurns == 0)
            {
                branch.turns.Add(false);
                numStraights--;
                continue;
            }
            if (numStraights == 0)
            {
                branch.turns.Add(true);
                numTurns--;
                continue;
            }
            float turnOdds = numTurns * 100.0f / (numTurns + numStraights);

            float turnRand = Random.Range(1, 100);

            if (turnRand <= turnOdds)
            {
                branch.turns.Add(true);
                numTurns--;
            }
            else
            {
                branch.turns.Add(false);
                numStraights--;
            }
        }
        //branch.turns.Add(false); // represents the exit tile
    }

    public void CacheCriticalPath(ref Level level, ref Branch branch, ETileJointDirection initialDirection = ETileJointDirection.North/*, bool isCriticalPath = false*/)
    {
        // int branchOffPosition, Branch parentBranch
        bool success = false;
        do // create a level layout that does not overlap with itself
        {
            level.Tiles.Clear();
            branch.tiles.Clear();

            ETileJointDirection direction = initialDirection;
            success = true; // bool must be reset each attempt

            level.InitializeLevel(m_numberOfTiles);
            Vector2Int nextTile = new Vector2Int((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2);
            level.CachePosition(nextTile.x, nextTile.y); // first position is fixed as center of map
            IncrementTile(ref nextTile, direction);

            ETileJointDirection lastDirection = direction;

            LevelTile entranceTile = new LevelTile();
            entranceTile.SetMapXPos(nextTile.x);
            entranceTile.SetMapZPos(nextTile.y);
            entranceTile.SetSide(direction, ETileJointType.TileToTile);
            entranceTile.SetSide(GetReverseDirection(lastDirection), ETileJointType.Entrance);
            branch.tiles.Add(entranceTile);

            IncrementTile(ref nextTile, direction);

            for (int i = 0; i < m_numberOfTiles; i++) // attempt to generate a level
            {
                //int orientationValue = 5;
                bool posIsFree = true;

                lastDirection = direction;


                LevelTile newTile = new LevelTile();

                newTile.SetMapXPos(nextTile.x);
                newTile.SetMapZPos(nextTile.y);
                //newTile.SetSide(direction, ETileJointType.TileToTile);



                if (branch.turns[i] == false) // is a straight tile
                {
                    //orientationValue = (int)direction;
                    if (level.CheckPosition(nextTile.x, nextTile.y, direction))
                    {
                        level.CachePosition(nextTile.x, nextTile.y);
                        IncrementTile(ref nextTile, direction);
                    }
                    else
                    {
                        posIsFree = false;
                    }
                }
                else // is a turning tile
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
                            Debug.Log("ERROR in checking directions, contact Hogan, something went wrong");

                        }
                        if (level.CheckPosition(nextTile.x, nextTile.y, dirToCheck)) // check the Tile in the designated direction
                        {
                            level.CachePosition(nextTile.x, nextTile.y);
                            IncrementTile(ref nextTile, dirToCheck);
                            posIsFree = true;
                            direction = dirToCheck;
                        }
                        else
                        {
                            posIsFree = false;
                        }
                    }


                    if (posIsFree) // ensure that Tile in front of Tile is safe
                    {
                        //level.CachePosition(nextTile.x, nextTile.y); // mark that Tile as occupied
                        //IncrementTile(ref nextTile, dirToCheck);
                        //lastDirection = GetReverseDirection(direction);
                        direction = dirToCheck;
                        //posIsFree = true;
                    }
                    else // straight line leads to collision, generate path again
                    {
                        success = false;
                        break;
                    }


                    //criticalPath2[i] = direction; // store the direction
                    //// orientationValue = determin from this and previous direction
                    //LevelTile newTileUntilIFigureOutAnotherWayToDoThisTODORemoveThis = new LevelTile();
                    ////mainPathTiles.Add(new Vector3Int(nextTile.x, nextTile.y, newTileUntilIFigureOutAnotherWayToDoThisTODORemoveThis.CalculateConerOrientation(direction, criticalPath[i-1])));
                    //orientationValue = newTileUntilIFigureOutAnotherWayToDoThisTODORemoveThis.CalculateConerOrientation(direction, criticalPath2[i - 1]);
                    //break;
                }


                //LevelTile newTile = new LevelTile();

                //newTile.SetMapXPos(nextTile.x);
                //newTile.SetMapZPos(nextTile.y);
                ////newTile.SetSide(direction, ETileJointType.TileToTile);

                //newTile.SetSide(direction, ETileJointType.TileToTile);
                //newTile.SetSide(GetReverseDirection(lastDirection), ETileJointType.TileToTile);

                ////if (i != 0)
                ////{
                ////    branch.tiles[i - 1].SetSide(GetReverseDirection(lastDirection), ETileJointType.TileToTile);
                ////}
                ////newTile.SetSide(direction, ETileJointType.TileToTile);
                ////newTile.SetSide(GetReverseDirection(lastDirection), ETileJointType.TileToTile);
                //branch.tiles.Add(newTile);


                newTile.SetSide(direction, ETileJointType.TileToTile);
                newTile.SetSide(GetReverseDirection(lastDirection), ETileJointType.TileToTile);

                //if (i != 0)
                //{
                //    branch.tiles[i - 1].SetSide(GetReverseDirection(lastDirection), ETileJointType.TileToTile);
                //}
                //newTile.SetSide(direction, ETileJointType.TileToTile);
                //newTile.SetSide(GetReverseDirection(lastDirection), ETileJointType.TileToTile);
                branch.tiles.Add(newTile);


            }

            // create the exit tile
            //IncrementTile(ref nextTile, direction);
            if (level.CheckPosition(nextTile.x, nextTile.y))
            {
                level.CachePosition(nextTile.x, nextTile.y);
                LevelTile exitTile = new LevelTile();

                exitTile.SetMapXPos(nextTile.x);
                exitTile.SetMapZPos(nextTile.y);
                exitTile.SetSide(direction, ETileJointType.Exit);
                exitTile.SetSide(GetReverseDirection(direction), ETileJointType.TileToTile);
                //branch.tiles[m_numberOfTiles - 1].SetSide(direction, ETileJointType.TileToTile);
                branch.tiles.Add(exitTile);
            }
            else
            {
                success = false;
            }
        } while (success == false);

    }


    public void IncrementTile(ref Vector2Int startTile, ETileJointDirection direction)
    {
        switch (direction)
        {
            case ETileJointDirection.North:
                {
                    startTile.y += 1;
                    break;
                }
            case ETileJointDirection.East:
                {
                    startTile.x += 1;
                    break;
                }
            case ETileJointDirection.South:
                {
                    startTile.y -= 1;
                    break;
                }
            case ETileJointDirection.West:
                {
                    startTile.x -= 1;
                    break;
                }
        }
    }

    public ETileJointDirection GetReverseDirection(ETileJointDirection initialDirection)
    {
        //switch (initialDirection)
        //{
        //    case ETileJointDirection.North:
        //        {
        //            return ETileJointDirection.South;
        //        }
        //    case ETileJointDirection.East:
        //        {
        //            return ETileJointDirection.West;
        //        }
        //    case ETileJointDirection.South:
        //        {
        //            return ETileJointDirection.North;
        //        }
        //    case ETileJointDirection.West:
        //        {
        //            return ETileJointDirection.East;
        //        }
        //}


        int directionValue = (int)initialDirection;

        directionValue += 2;
        if(directionValue >= 4)
        {
            directionValue -= 4;
        }
        return (ETileJointDirection)directionValue;
        Assert.IsTrue(false); // I don't know how to do an assert
        return ETileJointDirection.ERROR;
    }


}
