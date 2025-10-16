
using UnityEngine;

[CreateAssetMenu(fileName = "[NodeType]_LevelData", menuName = "Scriptable Objects/Level/LevelData")]

public class LevelData : ScriptableObject
{
    public uint minTileCount = 7;
    public uint maxTileCount = 15;

    public uint minTurnCount = 0;
    public uint maxTurnCount = 10;

    public uint minBranchCount = 0;
    public uint maxBranchCount = 3;

    public uint minBranchLength = 2;
    public uint maxBranchLength = 5;

    public uint minBranchDepth = 0; // the minimum number of times a branch can subdivide
    public uint maxBranchDepth = 2; // the maximum number of times a branch can subdivide

}