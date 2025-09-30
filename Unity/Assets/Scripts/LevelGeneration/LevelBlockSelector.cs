
using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script will be responsible for randomly choosing a tile of a given type
// among a set of modular blocks and rotate it appropriately
//
// Ver 0.01: 12/09/2025: Samuel Hogan
// + basic architecture in place, no real functionality yet
//
// Ver 0.02: 25/09/22: Filipe Botelho
// + call to GenerateLevelBlock  to generate blocks
//
//
// Ver 0.03: 26/09/2025: Samuel Hogan
// + Added level member variable
// + Blocks now instantiate as a child of Level
//
// Ver 0.04: 25/09/27: Filipe Botelho
// ~ switched rotation from prefab to gameobject
//
public class LevelBlockSelector : MonoBehaviour
{

    public GameObject TestStraightBlock;
    public GameObject TestCornerBlock;
    public GameObject TestExitBlock;

    Level level;
    public void SetLevel (Level level) {  this.level = level; }
    public Level GetLevel () { return level; }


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

    public GameObject ChooseLevelBlockPrefab(EBlockType blockType, int orientation = 0) // current chooses the only level block available at the moment, in future will choose algorythmically
    {
        GameObject levelBlockPrefab = null;
        switch (blockType)
        {
            case EBlockType.Straight:
                {
                    levelBlockPrefab = TestStraightBlock;
                    break;
                }
            case EBlockType.Corner:
                {
                    levelBlockPrefab = TestCornerBlock;
                    break;
                }
            case EBlockType.Exit:
                { 
                    levelBlockPrefab = TestExitBlock;
                    break;
                }
                
        }

        GameObject levelBlock = Instantiate(levelBlockPrefab, level.transform);

        PlaneLevelBlockGenerator plbg;
        if (levelBlock.TryGetComponent<PlaneLevelBlockGenerator>(out plbg))
        {
            plbg.GenerateLevelBlock();
        }

        levelBlock.transform.Rotate(new Vector3(0, 1, 0), orientation * 90);

        return levelBlock;
    }
}