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



public struct LevelParamaters
{
    public int minTileCount;
    public int maxTileCount;





}





public class LevelGenerator : MonoBehaviour
{
    //LevelTileSelector levelTileSelector;

    //public GameObject StraightTilePrefab;

    public int numberOfTiles = 5;

    public float tileScale = 1.0f;

    public bool generateStraightLevelOnStart = false;
    public bool generateSnakeLevelOnStart = false;


    public int temp_SnakeLength = 10;
    public int temp_SnakeTurns = 4;

    public bool temp_fixedExitTile = true; // if true, turns cannot be greater than OR equal to length

    public float favourNorth = 0.5f; // value from 0 to 1, represents the percent chance of a corner turning to the north

    public GameObject levelPrefab;

    //public Level level = null;

    bool isGenerated = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // for now we will generate a level straight away
        if (generateStraightLevelOnStart)
        {
            GenerateStraightLevel(numberOfTiles);
        }

        if (generateSnakeLevelOnStart)
        {
            bool temp_succ = GenerateSnakeLevel(temp_SnakeLength, temp_SnakeTurns);
            if (temp_succ == false)
            {
                int bp = 5;
                bp += 4;
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (!isGenerated)
        {
            Debug.Log("Level Generator");
            EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();
            if (enemyManager != null)
            {
                enemyManager.SpawnEnemies();
                isGenerated = true;
            }
        }
    }


    public bool GenerateStraightLevel(int length = 5)
    {
        if (length <= 1)
        {
            // levels with a length of 1 are invalid at this point
            return false;
        }

        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
        if (TileSelector == null)
        {
            // something went wrong, LevelTileSelector does not exist when it should
            int bp = 5;
            bp += 3;
            return false;
        }

        // create and initialize a new level

        GameObject levelGO = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        if (level == null)
        {
            return false;
        }
        level.InitializeLevel(length);


        // generate entrance tile
        //GameObject startTileGO = Instantiate(TileSelector.ChooseLevelTilePrefab(ETileType.Straight), Vector3.zero, Quaternion.identity);
        //levelTileSelector.ChooseLevelTile(ETileType.Straight); // TODO: implement random Tile of type selector

        LevelTile startTile = TileSelector.ChooseLevelTilePrefab(ETileType.Straight).GetComponent<LevelTile>();

        // create the entrance joint (functionality to be implemented)
        startTile.SetSouthSide(ETileJointType.Entrance);

        level.AddTile((length + 1) / 2, (length + 1) / 2, 0, startTile);

        // generate centre tiles
        for (int i = 1; i < length - 1; i++)
        {
            LevelTile midTile = TileSelector.ChooseLevelTilePrefab(ETileType.Straight).GetComponent<LevelTile>();

            //GameObject levelTile = Instantiate(TileSelector.ChooseLevelTilePrefab(ETileType.Straight), Vector3.zero, Quaternion.identity);

            //LevelTile levelTileMesh = levelTile.GetComponent<LevelTile>();

            level.AddTile((length + 1) / 2, (length + 1) / 2 + i, i, midTile);
        }


        // generate exit tile
        LevelTile endTile = TileSelector.ChooseLevelTilePrefab(ETileType.Exit).GetComponent<LevelTile>();

        // create the exit joint (functionality to be implemented)
        endTile.SetNorthSide(ETileJointType.Exit);

        level.AddTile((length + 1) / 2, (length + 1) / 2 + length - 1, length - 1, endTile);

        // catches illegal scales
        if (tileScale <= 0)
        {
            tileScale = 1.0f;
        }

        // ensure Tiles are in the correct world positions
        level.PositionTiles(this, tileScale);
        return true;
    }

    public bool GenerateSnakeLevel(int length, int turnCount)
    {
        if (turnCount > length || length <= 1 || turnCount < 0 || (temp_fixedExitTile && turnCount >= length)) // ensure no illegal paramaters are in play
        {
            return false;
        }

        int corners = turnCount; // set turn number
        int straights = length - turnCount; // set straight number
        if (temp_fixedExitTile) // if the last Tile is fixed as an exit, remove one straight Tile from the "deck"
        {
            straights--;
        }


        ETileType[] path = new ETileType[length];
        ETileJointDirection[] criticalPath = new ETileJointDirection[length];

        for (int i = 0; i < length; i++) // determine order of straight and corner Tiles
        {
            if (temp_fixedExitTile && i == length - 1) // if the exit Tile is fixed, set it as exit Tile at end of loop
            {
                path[i] = ETileType.Exit;
                continue;
            }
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


        // generate a path that does not overlap with itself

        ETileJointDirection direction = ETileJointDirection.North; // start in the north direction because player "enters" from south


        // create a new level
        GameObject levelGO = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        if (level == null)
        {
            return false;
        }

        bool success = true;

        do // create a level layout that does not overlap with itself
        {
            direction = ETileJointDirection.North;
            success = true; // bool must be reset each attempt

            level.InitializeLevel(length);
            level.CachePosition((length + 1) / 2, (length + 1) / 2); // first position is fixed as center of map
            Vector2Int nextTile = new Vector2Int((length + 1) / 2, (length + 1) / 2);


            for (int i = 0; i < length; i++) // attempt to generate a level
            {

                if (path[i] == ETileType.Straight || path[i] == ETileType.Exit) // if the current Tile is straight, continue in the same current direction for the next Tile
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

        if (temp_fixedExitTile)
        {
            path[length - 1] = ETileType.Exit;
        }


        // instantiate Tiles
        Vector2Int pos = new Vector2Int((length + 1) / 2, (length + 1) / 2); // start position on map
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();

        if (TileSelector == null)
        {
            return false;
        }

        TileSelector.SetLevel(level);

        for (int i = 0; i < length; i++)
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

            if (path[i] == ETileType.Straight || path[i] == ETileType.Exit)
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



            LevelTile newTile = TileSelector.ChooseLevelTilePrefab(path[i], orientation).GetComponent<LevelTile>();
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

            if (i == length)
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
        if (tileScale <= 0)
        {
            tileScale = 1.0f;
        }

        // ensure Tiles are in the correct world positions
        level.PositionTiles(this, tileScale);

        level.BakeNavMesh();


        return true;
    }

}
