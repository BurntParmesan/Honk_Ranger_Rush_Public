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
// Ver 0.04: 19/09/2025: Filipe B
// + added exitBlockPrefab
//


public class LevelGenerator : MonoBehaviour
{
    LevelBlockSelector levelBlockSelector;

    public GameObject StraightBlockPrefab;

    public GameObject exitBlockPrefab;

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

        // create and initialize a new level
        Level newLevel = new Level();
        newLevel.InitializeLevel(length);


        // generate entrance tile
        GameObject startBlockGO = Instantiate(StraightBlockPrefab, Vector3.zero, Quaternion.identity);
            //levelBlockSelector.ChooseLevelBlock(EBlockType.Straight); // TODO: implement random block of type selector

        LevelBlock startBlock = startBlockGO.GetComponent<LevelBlock>();

        // create the entrance joint (functionality to be implemented)
        startBlock.SetSouthSide(EBlockJointType.Entrance);

        newLevel.AddBlock((length + 1) / 2, 0, 0, startBlock);

        // generate centre tiles
        for (int i = 1; i < length - 1; i++)
        {
            GameObject levelBlock = Instantiate(StraightBlockPrefab, Vector3.zero, Quaternion.identity);

            LevelBlock levelBlockMesh = levelBlock.GetComponent<LevelBlock>();

            newLevel.AddBlock(startBlock.GetMapXPos(), i, i, /*levelBlockSelector.ChooseLevelBlock(EBlockType.Straight)*/levelBlockMesh); // TODO: implement random block of type selector
        }


        // generate exit tile
        GameObject endBlockGO = Instantiate(exitBlockPrefab, Vector3.zero, Quaternion.identity);
        //levelBlockSelector.ChooseLevelBlock(EBlockType.Straight); // TODO: implement random block of type selector

        LevelBlock endBlock = endBlockGO.GetComponent<LevelBlock>();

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
