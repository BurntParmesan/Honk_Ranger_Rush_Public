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


public class LevelGenerator : MonoBehaviour
{
    //LevelBlockSelector levelBlockSelector;

    //public GameObject StraightBlockPrefab;

    public int numberOfBlocks = 5;

    public float blockScale = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // for now we will generate a level straight away
        GenerateStraightLevel(numberOfBlocks);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void GenerateStraightLevel(int length = 5)
    {
        if(length <= 1)
        {
            // levels with a length of 1 are invalid at this point
            return;
        }

        LevelBlockSelector blockSelector = GetComponent<LevelBlockSelector>();
        if(blockSelector != null )
        {
            // something went wrong, LevelBlockSelector does not exist when it should
            int bp = 5;
            bp += 3;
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
        if(blockScale <= 0)
        {
            blockScale = 1.0f;
        }

        // ensure blocks are in the correct world positions
        newLevel.PositionBlocks(this, blockScale);
    }
}
