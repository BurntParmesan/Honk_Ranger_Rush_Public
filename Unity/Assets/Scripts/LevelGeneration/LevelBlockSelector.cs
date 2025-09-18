using UnityEngine;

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
