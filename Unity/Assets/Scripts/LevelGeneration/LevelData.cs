using UnityEngine;

public class LevelData : ScriptableObject
{

    public int minTileCount = 7;
    public int maxTileCount = 15;

    public int minBranchCount = 0;
    public int maxBranchCount = 3;

    public int minBranchDepth = 0; // the minimum number of times a branch can subdivide
    public int maxBranchDepth = 2; // the maximum number of times a branch can subdivide

}
