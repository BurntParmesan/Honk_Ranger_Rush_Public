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


public class LevelGenerator : MonoBehaviour
{
    //LevelBlockSelector levelBlockSelector;

    //public GameObject StraightBlockPrefab;

    public int numberOfBlocks = 5;

    public float blockScale = 1.0f;

    public bool generateStraightLevelOnStart = false;
    public bool generateSnakeLevelOnStart = false;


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
            GenerateSnakeLevel(11, 4);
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
        if (blockSelector != null)
        {
            // something went wrong, LevelBlockSelector does not exist when it should
            int bp = 5;
            bp += 3;
            return false;
        }

        // create and initialize a new level
        Level newLevel = new Level();
        newLevel.InitializeLevel(length);


        // generate entrance tile
        //GameObject startBlockGO = Instantiate(blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight), Vector3.zero, Quaternion.identity);
        //levelBlockSelector.ChooseLevelBlock(EBlockType.Straight); // TODO: implement random block of type selector

        LevelBlock startBlock = blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight).GetComponent<LevelBlock>();

        // create the entrance joint (functionality to be implemented)
        startBlock.SetSouthSide(EBlockJointType.Entrance);

        newLevel.AddBlock((length + 1) / 2, 0, 0, startBlock);

        // generate centre tiles
        for (int i = 1; i < length - 1; i++)
        {
            LevelBlock midBlock = blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight).GetComponent<LevelBlock>();

            //GameObject levelBlock = Instantiate(blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight), Vector3.zero, Quaternion.identity);

            //LevelBlock levelBlockMesh = levelBlock.GetComponent<LevelBlock>();

            newLevel.AddBlock(startBlock.GetMapXPos(), i, i, midBlock);
        }


        // generate exit tile
        LevelBlock endBlock = blockSelector.ChooseLevelBlockPrefab(EBlockType.Straight).GetComponent<LevelBlock>();

        // create the exit joint (functionality to be implemented)
        endBlock.SetNorthSide(EBlockJointType.Exit);

        newLevel.AddBlock((length + 1) / 2, length - 1, length - 1, endBlock);

        // catches illegal scales
        if (blockScale <= 0)
        {
            blockScale = 1.0f;
        }

        // ensure blocks are in the correct world positions
        newLevel.PositionBlocks(this, blockScale);

        return true;
    }

    public bool GenerateSnakeLevel(int length, int turnCount)
    {
        if (turnCount > length || length <= 1 || turnCount < 0)
        {
            return false;
        }

        int corners = turnCount;
        int straights = length - turnCount;


        EBlockType[] path = new EBlockType[length];


        for (int i = 0; i < length; i++) // determin order of straight and corner blocks
        {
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
        Level newLevel = new Level();

        bool success = true;

        do // create a level layout that does not overlap with itself
        {
            success = true;

            newLevel.InitializeLevel(length);

            newLevel.CachePosition((length + 1) / 2, (length + 1) / 2);
            Vector2Int nextBlock = new Vector2Int((length + 1) / 2, (length + 1) / 2);


            EBlockType lastBlockType = path[0];

            for (int i = 0; i < length; i++)
            {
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

                    if (newLevel.CheckPosition(nextBlock.x, nextBlock.y))
                    {
                        newLevel.CachePosition(nextBlock.x, nextBlock.y);
                    }
                    else // straight line leads to collision, generate path again
                    {
                        success = false;
                        break;
                    }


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

                        if (newLevel.CheckPosition(nextBlock.x, nextBlock.y, dirToCheck))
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
                            newLevel.CachePosition(nextBlock.x, nextBlock.y);
                            direction = dirToCheck;
                            posIsFree = true;
                            break;
                        }
                    }

                    if (posIsFree == false)
                    {
                        success = false;
                    }

                    //bool checkLeftFirst = Random.Range(0, 1) == 0;
                    //for (int dir = 0; dir <= 1; dir++)
                    //{
                    //    switch (direction)
                    //    {
                    //        case EBlockJointDirection.North:
                    //            {
                    //                if (dir == 0)
                    //                {
                    //                    if (checkLeftFirst && newLevel.CheckPosition(nextBlock.x - 1, nextBlock.y)) // check "left" (west) direction
                    //                    {
                    //                        newLevel.CachePosition(nextBlock.x - 1, nextBlock.y); // west position is valid
                    //                        nextBlock = new Vector2Int(nextBlock.x - 1, nextBlock.y);
                    //                        continue;
                    //                    }
                    //                    else if (!checkLeftFirst && newLevel.CheckPosition(nextBlock.x + 1, nextBlock.y)) // check "right" (east) direction
                    //                    {
                    //                        newLevel.CachePosition(nextBlock.x + 1, nextBlock.y); // east position is valid
                    //                        nextBlock = new Vector2Int(nextBlock.x + 1, nextBlock.y);
                    //                        continue;
                    //                    }
                    //                }
                    //                else
                    //                {
                    //                    if(checkLeftFirst && newLevel.CheckPosition(nextBlock.x + 1, nextBlock.y)) // check "right" (east) direction
                    //                    {
                    //                        newLevel.CachePosition(nextBlock.x + 1, nextBlock.y); // east position is valid
                    //                        nextBlock = new Vector2Int(nextBlock.x + 1, nextBlock.y);
                    //                        continue;
                    //                    }
                    //                    else if (!checkLeftFirst && newLevel.CheckPosition(nextBlock.x - 1, nextBlock.y)) // check "left" (west) direction
                    //                    {
                    //                        newLevel.CachePosition(nextBlock.x - 1, nextBlock.y); // west position is valid
                    //                        nextBlock = new Vector2Int(nextBlock.x - 1, nextBlock.y);
                    //                        continue;
                    //                    }
                    //                }
                    //                success = false;
                    //                break;
                    //            }
                    //        case EBlockJointDirection.East:
                    //            {
                    //                break;
                    //            }
                    //        case EBlockJointDirection.South:
                    //            {
                    //                break;
                    //            }
                    //        case EBlockJointDirection.West:
                    //            {
                    //                break;
                    //            }
                    //    }
                    //}
                }








            }


        } while (success == false);


        return true;
    }

}
