using UnityEngine;

public class LevelGenerator : MonoBehaviour
{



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

        LevelBlock startBlock = new LevelBlock();
        startBlock.SetMapXPos((length + 1) / 2);
        startBlock.SetMapZPos(0);


        //LevelBlock StartBlock = new LevelBlock();
        //StartBlock.SetBlockType(EBlockType.Straight);
        //Blocks.SetValue(StartBlock, 0);


        // generate centre tiles
        for (int i = 1; i < length - 1; i++)
        {


        }
        // generate exit tile
    }

}
