// File Created: 05/10/2025
// Author: Samuel Hogna
// Stores the parameter data for level genreation
//
// Ver. 0.01: 08/10/2025: Filipe B
// + Hooked up levelGenerator to use ScriptableObject
//
// Ver. 0.02: 17/10/2025: Samuel Hogan
// + added min and max BranchTurnCount variables
//
// Ver. 0.0.6 10/27/2025: Filipe Botelho
// +Added tileScale
//

using UnityEngine;

[CreateAssetMenu(fileName = "[NodeType]_LevelData", menuName = "Scriptable Objects/Level/LevelData")]

public class LevelData : ScriptableObject
{
    public Vector3 tileScale;

    public uint minTileCount = 7;
    public uint maxTileCount = 15;

    public uint minTurnCount = 0;
    public uint maxTurnCount = 10;

    public uint minBranchCount = 0;
    public uint maxBranchCount = 3;

    public uint minBranchLength = 2;
    public uint maxBranchLength = 5;

    public uint minBranchTurnCount = 0;
    public uint maxBranchTurnCount = 2;

    public uint minBranchDepth = 0; // the minimum number of times a branch can subdivide
    public uint maxBranchDepth = 2; // the maximum number of times a branch can subdivide

    public GameObject levelTerrain;
}