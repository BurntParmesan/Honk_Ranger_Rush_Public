using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Timeline;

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

    public bool temp_fixedExitBlock = true;

    public Level level = null;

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
        level = new Level();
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
        if (turnCount > length || length <= 1 || turnCount < 0) // ensure no illegal paramaters are in play
        {
            return false;
        }

        int corners = turnCount; // set turn number
        int straights = length - turnCount; // set straight number
        if (temp_fixedExitBlock)
        {
            straights--;
        }


        EBlockType[] path = new EBlockType[length];
        EBlockJointDirection[] criticalPath = new EBlockJointDirection[length];

        for (int i = 0; i < length; i++) // determine order of straight and corner blocks
        {
            if (temp_fixedExitBlock && i == 0)
            {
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

        EBlockJointDirection direction = EBlockJointDirection.North;


        // create a new level
        level = new Level();

        bool success = true;

        do // create a level layout that does not overlap with itself
        {
            success = true;

            level.InitializeLevel(length);

            level.CachePosition((length + 1) / 2, (length + 1) / 2);
            Vector2Int nextBlock = new Vector2Int((length + 1) / 2, (length + 1) / 2);



            for (int i = 0; i < length; i++)
            {
                EBlockType lastBlockType = path[i];
                if (lastBlockType == EBlockType.Straight)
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

                    if (level.CheckPosition(nextBlock.x, nextBlock.y))
                    {
                        level.CachePosition(nextBlock.x, nextBlock.y);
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
                    EBlockJointDirection dirToCheck = EBlockJointDirection.North;

                    bool checkLeftFirst = Random.Range(0, 100) % 2 == 0;

                    bool posIsFree = false;
                    for (int dir = 0; dir < 1; dir++)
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

                        if (level.CheckPosition(nextBlock.x, nextBlock.y, dirToCheck))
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

        path[length - 1] = EBlockType.Exit;


        // instantiate blocks
        Vector2Int pos = new Vector2Int((length + 1) / 2, (length + 1) / 2);
        LevelBlockSelector blockSelector = GetComponent<LevelBlockSelector>();

        for (int i = 0; i < length; i++)
        {
            int orientation = 0;

            EBlockJointDirection lastDirection = EBlockJointDirection.North;
            if (i == 0)
            {
                lastDirection = EBlockJointDirection.North;
            }
            else
            {
                lastDirection = criticalPath[i - 1];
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

        return true;
    }
}
