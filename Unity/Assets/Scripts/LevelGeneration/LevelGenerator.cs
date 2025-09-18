using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    LevelBlockSelector levelBlockSelector;

    public GameObject StraightBlockPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        // for now we will generate a level straight away
        GenerateStraightLevel();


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




        GameObject startBlockGO = Instantiate(StraightBlockPrefab, Vector3.zero, Quaternion.identity);
            //levelBlockSelector.ChooseLevelBlock(EBlockType.Straight);

        LevelBlock startBlock = startBlockGO.GetComponent<LevelBlock>();

        startBlock.SetSouthSide(EBlockJointType.Entrance);


        newLevel.AddBlock((length + 1) / 2, 0, 0, startBlock);

        //LevelBlock StartBlock = new LevelBlock();
        //StartBlock.SetBlockType(EBlockType.Straight);
        //Blocks.SetValue(StartBlock, 0);


        // generate centre tiles
        for (int i = 1; i < length - 1; i++)
        {
            GameObject levelBlock = Instantiate(StraightBlockPrefab, Vector3.zero, Quaternion.identity);

            LevelBlock levelBlockMesh = levelBlock.GetComponent<LevelBlock>();

            newLevel.AddBlock(startBlock.GetMapXPos(), i, i, /*levelBlockSelector.ChooseLevelBlock(EBlockType.Straight)*/levelBlockMesh);
        }


        // generate exit tile

        GameObject endBlockGO = Instantiate(StraightBlockPrefab, Vector3.zero, Quaternion.identity);
        //levelBlockSelector.ChooseLevelBlock(EBlockType.Straight);

        LevelBlock endBlock = endBlockGO.GetComponent<LevelBlock>();

        endBlock.SetNorthSide(EBlockJointType.Exit);

        newLevel.AddBlock((length + 1) / 2, length - 1, length - 1, endBlock);


        newLevel.PositionBlocks(this);


    }

}
