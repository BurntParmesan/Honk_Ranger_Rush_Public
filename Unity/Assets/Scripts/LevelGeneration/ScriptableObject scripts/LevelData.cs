// File Created: 10/05/2025
// Author: Samuel Hogan
// Contains level generation parameters
//
// Ver. 1.1.1: 10/05/2025: Samuel Hogan
// +Changed level generation to generate based on a range, preparting for Scriptable...
//
// Ver. 1.1.2: 17/10/2025: Samuel Hogan
// + added min and max BranchTurnCount variables
//
// Ver. 1.1.3: 10/06/2025: Samuel Hogan
// +Added scriptable object checking to level generator
//
// Ver. 1.1.4: 10/07/2025: Felipe Botelho
// +map SO, TileGeneration SO, load new maps on boss defeat
// +added min and max BranchTurnCount variables
//
// Ver. 1.1.5: 10/08/2025: Felipe Botelho
// +SO level gen
//
// Ver. 1.1.6: 10/22/2025: Michael Vogl
// +Added all the header stuff you see above based on Git commit messages
// +Unified menuName with other scriptable objects
//
// Ver. 1.1.7 10/27/2025: Filipe Botelho
// +Added tileScale
//
// Ver. 1.1.8: 04/11/2025: Samuel Hogan
// + added min and max values for MidLevelRoomCount, RoomWidth, and RoomLength
//
// Ver. 1.1.9: 15/01/2026: Samuel Hogan
// + changed version history from 0.#edit number# to #version#.#feature#.#fix#
//
using UnityEngine;

[CreateAssetMenu(fileName = "[NodeType]_LevelData", menuName = "Game Data/Level Generation/Level Data")]

public class LevelData : ScriptableObject
{
    [Header("Critical Path Settings")]
    public Vector3 tileScale;

    public uint minTileCount = 7;
    public uint maxTileCount = 15;

    public uint minTurnCount = 0;
    public uint maxTurnCount = 10;
    [Header("Branching Path Settings")]
    public uint minBranchCount = 0;
    public uint maxBranchCount = 3;

    public uint minBranchLength = 2;
    public uint maxBranchLength = 5;

    public uint minBranchTurnCount = 0;
    public uint maxBranchTurnCount = 2;

    public uint minBranchDepth = 0; // the minimum number of times a branch can subdivide
    public uint maxBranchDepth = 2; // the maximum number of times a branch can subdivide
    [Header("Room Settings")]
    public uint minMidLevelRoomCount = 0;
    public uint maxMidLevelRoomCount = 0;

    public uint minRoomWidth = 1;
    public uint maxRoomWidth = 4;

    public uint minRoomLength = 1;
    public uint maxRoomLength = 4;
}