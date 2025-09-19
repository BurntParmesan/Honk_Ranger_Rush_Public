using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script will be responsible for randomly choosing a tile of a given type
// among a set of modular blocks and rotate it appropriately
//
// Ver 0.01: 12/09/2025: Samuel Hogan
// + basic architecture in place, no real functionality yet

public class LevelBlockSelector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public LevelBlock ChooseLevelBlock(EBlockType blockType, int orientation = 0) // NOT YET IMPLEMENTED
    {
        LevelBlock levelBlock = new LevelBlock();

        levelBlock.SetBlockType(blockType);

        return levelBlock;
    }

}
