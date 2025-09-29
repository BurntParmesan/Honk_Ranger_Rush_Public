using Unity.AI.Navigation;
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
//
// Ver 0.03: 19/09/2025: Samuel Hogan
// + Added XOffset formula to move blocks to 0 on X axis
//
// Ver 0.04: 21/09/2025: Samuel Hogan
// + added CheckPosition and CachePosition functions for purposes of not making overlapping paths
// + added orientation functionality
//
// Ver 0.05: 26/09/2025: Samuel Hogan
// + Changed level from acting as a standalone script to a script on a GameObject
// + Added BakeMesh function


public class Level : MonoBehaviour
{
    public LevelBlock[] Blocks;

    bool[] BlockSpaceCache;

    //public float blockScale = 1.0f;

    //int blockSize = 6;

    public void InitializeLevel(int BlockCount)
    {
        Blocks = new LevelBlock[BlockCount];
        BlockSpaceCache = new bool[(Blocks.Length + 1) * (Blocks.Length + 1) * 4];
        for (int i = 0; i < BlockSpaceCache.Length; i++)
        {
            BlockSpaceCache[i] = false;
        }
    }

    public bool AddBlock(int mapXPos, int mapZPos, int BlockIndex, LevelBlock Block)
    {

        if (BlockIndex > Blocks.Length)
        {
            // LEVEL IS FULL
            return false;
        }
        Block.SetMapXPos(mapXPos + (int)(Blocks.Length / 2));
        Block.SetMapZPos(mapZPos + (int)(Blocks.Length / 2));


        Blocks.SetValue(Block, BlockIndex);


        return true;
    }

    public void PositionBlocks(LevelGenerator origin, float blockScale = 1.0f)
    {
        float Offset = Blocks[0].BlockSize * Blocks.Length * blockScale; // truncating is intentional
        foreach (var block in Blocks)
        {
            //block.transform.position = 


            Vector3 worldPos = Vector3.zero;

            worldPos = origin.transform.position;
            worldPos.x = worldPos.x + (block.GetMapXPos() * block.BlockSize * blockScale) - Offset;
            worldPos.z = worldPos.z + (block.GetMapZPos() * block.BlockSize * blockScale) - Offset;

            block.transform.localScale = new Vector3(blockScale, blockScale, blockScale);
            block.transform.rotation = Quaternion.Euler(0, block.GetOrientation() * 90.0f, 0);
            block.transform.position = worldPos;
        }
    }

    public void BakeNavMesh()
    {
        NavMeshSurface navMeshSurface = GetComponent<NavMeshSurface>();
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
            navMeshSurface.tag = 
        }
    }



    public bool CheckPosition(int x, int y)
    {
        return !BlockSpaceCache[(y + (int)(Blocks.Length / 2)) * Blocks.Length + x + (int)(Blocks.Length / 2)];
    }
    public bool CheckPosition(int x, int y, EBlockJointDirection direction)
    {
        switch(direction)
        {
            case EBlockJointDirection.North:
                {
                    return CheckPosition(x, y + 1);
                }
                case EBlockJointDirection.East:
                { 
                    return CheckPosition(x + 1, y);
                }
                case EBlockJointDirection.South:
                {
                    return CheckPosition(x, y - 1);
                }
                case EBlockJointDirection.West:
                {
                    return CheckPosition(x - 1, y);
                }
        }

        return false;
    }
    public bool CachePosition(int x, int y)
    {
        if (BlockSpaceCache[(y + (int)(Blocks.Length / 2)) * Blocks.Length + x + (int)(Blocks.Length / 2)]) // the location is already occupied, this should never be true
        {
            return false;
        }
        BlockSpaceCache[(y + (int)(Blocks.Length / 2)) * Blocks.Length + x + (int)(Blocks.Length / 2)] = true;

        return true;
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
