using UnityEngine;

public class Level : MonoBehaviour
{
    public LevelBlock[] Blocks;

    bool[] BlockSpaceCache;

    public void InitializeLevel(int BlockCount)
    {
        Blocks = new LevelBlock[BlockCount];
        BlockSpaceCache = new bool[Blocks.Length * Blocks.Length];
    }

    public bool AddBlock(int xPos, int zPos, int BlockIndex, LevelBlock Block)
    {

        if(BlockIndex > Blocks.Length)
        {
            // LEVEL IS FULL
            return false;
        }

        Blocks.SetValue(Block, BlockIndex);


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
