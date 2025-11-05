using StatList;
using UnityEngine;

[CreateAssetMenu(fileName = "Difficulty Definition", menuName = "Game Data/")]
public class DifficultyDefinition : ScriptableObject
{
    //Overworld
    public float GooseWallSpeed;
    public float RestLevelFrequency;
    public float ElieteLevelFrequency;

    //Level generation
    public float LevelLength;
    public float LevelBranchFrequency;
    //public float 
}
