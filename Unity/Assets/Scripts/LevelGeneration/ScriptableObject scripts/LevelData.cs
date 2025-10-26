// File Created: 10/05/2025
// Author: Samuel Hogan
// Contains level generation parameters
//
// Ver. 0.0.1: 10/05/2025: Samuel Hogan
// +Changed level generation to generate based on a range, preparting for Scriptable...
//
// Ver. 0.0.2: 10/06/2025: Samuel Hogan
// +Added scriptable object checking to level generator
//
// Ver. 0.0.3: 10/07/2025: Felipe Botelho
// +map SO, TileGeneration SO, load new maps on boss defeat
// +added min and max BranchTurnCount variables
//
// Ver. 0.0.4 10/08/2025: Felipe Botelho
// +SO level gen
//
// Ver. 0.0.5 10/22/2025: Michael Vogl
// +Added all the header stuff you see above based on Git commit messages
// +Unified menuName with other scriptable objects

using UnityEngine;

[CreateAssetMenu(fileName = "[NodeType]_LevelData", menuName = "Game Data/Level Generation/Level Data")]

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

    public uint minBranchTurnCount = 0;
    public uint maxBranchTurnCount = 2;

    public uint minBranchDepth = 0; // the minimum number of times a branch can subdivide
    public uint maxBranchDepth = 2; // the maximum number of times a branch can subdivide

    public GameObject levelTerrain;
}