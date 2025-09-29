using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for creating the level by algorythmically generating the blocks
// of which the level will consist
// 
// Ver 0.01: 12/09/2025: Samuel Hogan
// + barebones level generation architecture
//
// Ver 0.02: 18/09/2025: Samuel Hogan
// + Straight block prefab is in place and can now generate a straight line level of any length (within reason)
//
// Ver 0.03: 19/09/2025: Samuel Hogan
// + added numberOfBlocks public int to test different level lengths more quickly
// + added block scale options
//
// Ver 0.04: 20/09/2025: Samuel Hogan
// - removed StraightBlockPrefab
// + reworked prefab to use a LevelBlockSelector component, the intent was to make the prefab less clunky
//
// Ver 0.05: 21/09/2025: Samuel Hogan
// + added "snake" level generation
//
// Ver 0.06: 22/09/2025: Samuel Hogan
// + fixed straight line generation due to changes to functionality while making snake level generator
//
// Ver 0.07: 22/09/2025: Samuel Hogan
// + fixed rotation on Exit block
//
// Ver 0.08: 23/09/2025: Samuel Hogan
// + added level as member variable
// + added comments for clarity
// + fixed exit rotation
//
// Ver 0.09: 26/09/2025: Samuel Hogan
// + Modified level bahaviour to instantiate a gameobject as opposed to a member variable
// + Added NavMesh baking functionality
// + Added error catch for LevelBlockSelector in case it's empty
//
// Ver 0.10: 29/09/2025: Samuel Hogan
// + Added FavourNorth member variable to make the level generally generate in the northern direction (positive z)

public class LevelGenerator : MonoBehaviour
{
    //LevelBlockSelector levelBlockSelector;

    //public GameObject StraightBlockPrefab;

    public int numberOfBlocks = 5;

    public float blockScale = 1.0f;

    public bool generateStraightLevelOnStart = false;
    public bool generateSnakeLevelOnStart = false;


    public int temp_SnakeLength = 10;
    public int temp_SnakeTurns = 4;

    public bool temp_fixedExitBlock = true; // if true, turns cannot be greater than OR equal to length

    public float FavourNorth = 0.5f; // value from 0 to 1, represents the percent chance of a corner turning to the north

    public GameObject levelPrefab;

    //public Level level = null;

    bool isGenerated = true;//TODO switch to false // I don't know who put this here, you need to add yourself to the header comment

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // for now we will generate a level straight away
        if (generateStraightLevelOnStart)
        {
            GenerateStraightLevel(numberOfBlocks);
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
            enemyManager.SpawnEnemies();
            isGenerated = true;
        }
    }


    public bool GenerateStraightLevel(int length = 5)
    {
        if (length <= 1)
        {
            // levels with a length of 1 are invalid at this point
            return false;
        }

        LevelBlockSelector blockSelector = GetComponent<LevelBlockSelector>();
        if (blockSelector == null)
        {
            // something went wrong, LevelBlockSelector does not exist when it should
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
        //GameObject startBlockGO = Instantiate(blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight), Vector3.zero, Quaternion.identity);
        //levelBlockSelector.ChooseLevelBlock(EBlockType.Straight); // TODO: implement random block of type selector

        LevelBlock startBlock = blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight).GetComponent<LevelBlock>();

        // create the entrance joint (functionality to be implemented)
        startBlock.SetSouthSide(EBlockJointType.Entrance);

        level.AddBlock((length + 1) / 2, (length + 1) / 2, 0, startBlock);

        // generate centre tiles
        for (int i = 1; i < length - 1; i++)
        {
            LevelBlock midBlock = blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight).GetComponent<LevelBlock>();

            //GameObject levelBlock = Instantiate(blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight), Vector3.zero, Quaternion.identity);

            //LevelBlock levelBlockMesh = levelBlock.GetComponent<LevelBlock>();

            level.AddBlock((length + 1) / 2, (length + 1) / 2 + i, i, midBlock);
        }


        // generate exit tile
        LevelBlock endBlock = blockSelector.ChooseLevelBlockPrefab(EBlockType.Exit).GetComponent<LevelBlock>();

        // create the exit joint (functionality to be implemented)
        endBlock.SetNorthSide(EBlockJointType.Exit);

        level.AddBlock((length + 1) / 2, (length + 1) / 2 + length - 1, length - 1, endBlock);

        // catches illegal scales
        if (blockScale <= 0)
        {
            blockScale = 1.0f;
        }

        // ensure blocks are in the correct world positions
        level.PositionBlocks(this, blockScale);
        return true;
    }

    public bool GenerateSnakeLevel(int length, int turnCount)
    {
        if (turnCount > length || length <= 1 || turnCount < 0 || (temp_fixedExitBlock && turnCount >= length)) // ensure no illegal paramaters are in play
        {
            return false;
        }

        int corners = turnCount; // set turn number
        int straights = length - turnCount; // set straight number
        if (temp_fixedExitBlock) // if the last block is fixed as an exit, remove one straight block from the "deck"
        {
            straights--;
        }


        EBlockType[] path = new EBlockType[length];
        EBlockJointDirection[] criticalPath = new EBlockJointDirection[length];

        for (int i = 0; i < length; i++) // determine order of straight and corner blocks
        {
            if (temp_fixedExitBlock && i == length - 1) // if the exit block is fixed, set it as exit block at end of loop
            {
                path[i] = EBlockType.Exit;
                continue;
            }
            if (corners == 0)
            {
                path[i] = EBlockType.Straight;
                straights--;
                continue;
            }
            if (straights == 0)
            {
                path[i] = EBlockType.Corner;
                corners--;
                continue;
            }

            float turnRand = Random.Range(1, 100);

            float cornerOdds = corners * 100.0f / (corners + straights);

            if (turnRand <= cornerOdds)
            {
                path[i] = EBlockType.Corner;
                corners--;
            }
            else
            {
                path[i] = EBlockType.Straight;
                straights--;
            }
        }


        // generate a path that does not overlap with itself

        EBlockJointDirection direction = EBlockJointDirection.North; // start in the north direction because player "enters" from south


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
            direction = EBlockJointDirection.North;
            success = true; // bool must be reset each attempt

            level.InitializeLevel(length);
            level.CachePosition((length + 1) / 2, (length + 1) / 2); // first position is fixed as center of map
            Vector2Int nextBlock = new Vector2Int((length + 1) / 2, (length + 1) / 2);


            for (int i = 0; i < length; i++) // attempt to generate a level
            {

                if (path[i] == EBlockType.Straight || path[i] == EBlockType.Exit) // if the current block is straight, continue in the same current direction for the next block
                {
                    switch (direction)
                    {
                        case EBlockJointDirection.North:
                            {
                                nextBlock.y += 1;
                                break;
                            }
                        case EBlockJointDirection.East:
                            {
                                nextBlock.x += 1;
                                break;
                            }
                        case EBlockJointDirection.South:
                            {
                                nextBlock.y -= 1;
                                break;
                            }
                        case EBlockJointDirection.West:
                            {
                                nextBlock.x -= 1;
                                break;
                            }
                    }
                    if (level.CheckPosition(nextBlock.x, nextBlock.y)) // ensure that block in front of block is safe
                    {
                        level.CachePosition(nextBlock.x, nextBlock.y); // mark that block as occupied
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
                    EBlockJointDirection dirToCheck = EBlockJointDirection.North; // initialize direction to check

                    bool checkLeftFirst = true;
                    if (direction == EBlockJointDirection.East || direction == EBlockJointDirection.West)
                    {
                        switch (direction)
                        {
                            case EBlockJointDirection.East:
                                {
                                    float randValue = Random.Range(0.01f, 1.0f);
                                    checkLeftFirst =  randValue <= FavourNorth;
                                    break;
                                }
                            case EBlockJointDirection.West:
                                {
                                    checkLeftFirst = Random.Range(0.01f, 1.0f) > FavourNorth;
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
                                    (direction == EBlockJointDirection.East && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                            || (direction == EBlockJointDirection.West && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check the north direction
                            dirToCheck = EBlockJointDirection.North;
                        }
                        else if (
                                    (direction == EBlockJointDirection.North && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == EBlockJointDirection.South && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check east direction
                            dirToCheck = EBlockJointDirection.East;
                        }
                        else if (
                                    (direction == EBlockJointDirection.East && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == EBlockJointDirection.West && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check south direction
                            dirToCheck = EBlockJointDirection.South;
                        }
                        else if (
                                    (direction == EBlockJointDirection.North && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                                || (direction == EBlockJointDirection.South && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check west direction
                            dirToCheck = EBlockJointDirection.West;
                        }
                        else
                        {
                            // this should never be run
                            int temp_bp = 5;
                            temp_bp += 72;
                        }
                        if (level.CheckPosition(nextBlock.x, nextBlock.y, dirToCheck)) // check the block in the designated direction
                        {
                            switch (dirToCheck)
                            {
                                case EBlockJointDirection.North:
                                    {
                                        nextBlock.y += 1;
                                        break;
                                    }
                                case EBlockJointDirection.East:
                                    {
                                        nextBlock.x += 1;
                                        break;
                                    }
                                case EBlockJointDirection.South:
                                    {
                                        nextBlock.y -= 1;
                                        break;
                                    }
                                case EBlockJointDirection.West:
                                    {
                                        nextBlock.x -= 1;
                                        break;
                                    }
                            }
                            level.CachePosition(nextBlock.x, nextBlock.y);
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

        if (temp_fixedExitBlock)
        {
            path[length - 1] = EBlockType.Exit;
        }


        // instantiate blocks
        Vector2Int pos = new Vector2Int((length + 1) / 2, (length + 1) / 2); // start position on map
        LevelBlockSelector blockSelector = GetComponent<LevelBlockSelector>();

        if (blockSelector == null)
        {
            return false;
        }

        blockSelector.SetLevel(level);

        for (int i = 0; i < length; i++)
        {
            int orientation = 0; // initialize orientation
            EBlockJointDirection lastDirection = EBlockJointDirection.North; // initialize last direction
            if (i == 0)
            {
                lastDirection = EBlockJointDirection.North;
            }
            else
            {
                lastDirection = criticalPath[i - 1]; // determine last direction
            }

            if (path[i] == EBlockType.Straight || path[i] == EBlockType.Exit)
            {
                orientation = (int)criticalPath[i];
            }
            else
            {
                switch (lastDirection)
                {
                    case EBlockJointDirection.North:
                        {
                            if (criticalPath[i] == EBlockJointDirection.East) // bottom right turn
                            {
                                orientation = 0;
                            }
                            else // bottom left turn
                            {
                                orientation = 1;
                            }
                            break;
                        }
                    case EBlockJointDirection.East:
                        {
                            if (criticalPath[i] == EBlockJointDirection.North) // top left turn
                            {
                                orientation = 2;
                            }
                            else // bottom left turn
                            {
                                orientation = 1;
                            }
                            break;
                        }
                    case EBlockJointDirection.South:
                        {
                            if (criticalPath[i] == EBlockJointDirection.East) // top right turn
                            {
                                orientation = 3;
                            }
                            else // top left turn
                            {
                                orientation = 2;
                            }
                            break;
                        }
                    case EBlockJointDirection.West:
                        {
                            if (criticalPath[i] == EBlockJointDirection.North) // top right turn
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



            LevelBlock newBlock = blockSelector.ChooseLevelBlockPrefab(path[i], orientation).GetComponent<LevelBlock>();
            newBlock.SetOrientation(orientation);
            if (i == 0)
            {
                newBlock.SetSouthSide(EBlockJointType.Entrance);
            }

            level.AddBlock(pos.x, pos.y, i, newBlock);

            switch (criticalPath[i])
            {
                case EBlockJointDirection.North:
                    {
                        pos.y += 1;
                        break;
                    }
                case EBlockJointDirection.East:
                    {
                        pos.x += 1;
                        break;
                    }
                case EBlockJointDirection.South:
                    {
                        pos.y -= 1;
                        break;
                    }
                case EBlockJointDirection.West:
                    {
                        pos.x -= 1;
                        break;
                    }
            }

            if (i == length)
            {
                switch (criticalPath[i])
                {
                    case EBlockJointDirection.North:
                        {
                            newBlock.SetNorthSide(EBlockJointType.Exit);
                            break;
                        }
                    case EBlockJointDirection.East:
                        {
                            newBlock.SetEastSide(EBlockJointType.Exit);
                            break;
                        }
                    case EBlockJointDirection.South:
                        {
                            newBlock.SetSouthSide(EBlockJointType.Exit);
                            break;
                        }
                    case EBlockJointDirection.West:
                        {
                            newBlock.SetWestSide(EBlockJointType.Exit);
                            break;
                        }
                }
            }
        }

        // catches illegal scales
        if (blockScale <= 0)
        {
            blockScale = 1.0f;
        }

        // ensure blocks are in the correct world positions
        level.PositionBlocks(this, blockScale);

        level.BakeNavMesh();


        return true;
    }

}
