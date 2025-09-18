using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    LevelBlockSelector levelBlockSelector;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

        Level newLevel = new Level();

        newLevel.InitializeLevel(length);




        // generate entrance tile

        LevelBlock startBlock = levelBlockSelector.ChooseLevelBlock(EBlockType.Straight);
        startBlock.SetSouthSide(EBlockJointType.Entrance);


        newLevel.AddBlock((length + 1) / 2, 0, 0, startBlock);

        //LevelBlock StartBlock = new LevelBlock();
        //StartBlock.SetBlockType(EBlockType.Straight);
        //Blocks.SetValue(StartBlock, 0);


        // generate centre tiles
        for (int i = 1; i < length - 1; i++)
        {
            newLevel.AddBlock(startBlock.GetMapXPos(), i, i, levelBlockSelector.ChooseLevelBlock(EBlockType.Straight));
        }


        // generate exit tile

        LevelBlock endBlock = levelBlockSelector.ChooseLevelBlock(EBlockType.Straight);
        endBlock.SetNorthSide(EBlockJointType.Exit);

        newLevel.AddBlock((length + 1) / 2, length - 1, length - 1, endBlock);

    }

}
