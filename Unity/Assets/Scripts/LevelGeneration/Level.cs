using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for storing the modular blocks in a single level
// 
// 
// Ver 0.01: 12/09/2025: Samuel Hogan
// + barebones level architecture
//
// Ver 0.02: 18/09/2025: Samuel Hogan
// + added PositionBlocks method to move blocks into world space based on their map coordinates


public class Level : MonoBehaviour
{
    public LevelBlock[] Blocks;

    bool[] BlockSpaceCache;

    //int blockSize = 6;

    public void InitializeLevel(int BlockCount)
    {
        Blocks = new LevelBlock[BlockCount];
        BlockSpaceCache = new bool[Blocks.Length * Blocks.Length];
    }

    public bool AddBlock(int mapXPos, int mapZPos, int BlockIndex, LevelBlock Block)
    {

        if(BlockIndex > Blocks.Length)
        {
            // LEVEL IS FULL
            return false;
        }
        Block.SetMapXPos(mapXPos);
        Block.SetMapZPos(mapZPos);


        Blocks.SetValue(Block, BlockIndex);


        return true;
    }

    public void PositionBlocks(LevelGenerator origin)
    {
        foreach(var block in Blocks)
        {
            //block.transform.position = 

            Vector3 worldPos = Vector3.zero;

            worldPos = origin.transform.position;
            worldPos.x = worldPos.x + (block.GetMapXPos() * block.BlockSize);
            worldPos.z = worldPos.z + (block.GetMapZPos() * block.BlockSize);

            block.transform.position = worldPos;

        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
