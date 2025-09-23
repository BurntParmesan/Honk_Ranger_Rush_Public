using System.Collections;
using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for defining and storing the characteristics of a given block in
// a level, it will assist  in level generation and seperate path making
// 
// Ver 0.01: 12/09/2025: Samuel Hogan
// + added block joint direction, block joint type, and block type enums
// + added block side struct
// + some getters and setters in place
//
// Ver 0.02: 21/09/2025: Samuel Hogan
// + added Orientation member variable


public enum EBlockJointDirection : int
{
    North = 0, // positive Z
    East, // positive X
    South, // negative Z
    West // negative X
}
public enum EBlockJointType : int
{
    None = 0,
    BlockToBlock,
    Entrance,
    Exit
}

public enum EBlockType : int
{
    Straight = 0,
    Corner,
    TJunction,
    Cross,
    Exit,
    DeadEnd
}

public struct BlockSide
{
    public EBlockJointDirection Direction;
    public EBlockJointType JointType;

    LevelBlock BlockThisConnectsTo;
}

public class LevelBlock : MonoBehaviour
{

    public float BlockSize = 6;

    BlockSide NorthSide = new BlockSide { Direction = EBlockJointDirection.North };
    BlockSide EastSide = new BlockSide { Direction = EBlockJointDirection.East };
    BlockSide SouthSide = new BlockSide { Direction = EBlockJointDirection.South };
    BlockSide WestSide = new BlockSide { Direction = EBlockJointDirection.West };

    bool SpawnsEnemies = true;
    public void SetNorthSide(EBlockJointType type)
    {
        NorthSide.JointType = type;
    }
    public void SetEastSide(EBlockJointType type)
    {
        EastSide.JointType = type;
    }
    public void SetSouthSide(EBlockJointType type)
    {
        SouthSide.JointType = type;
    }
    public void SetWestSide(EBlockJointType type)
    {
        WestSide.JointType = type;
    }


    EBlockType BlockType;

    int MapXPos;
    int MapZPos;

    int Orientation;

    public void SetBlockType(EBlockType type, int orientation = 0)
    {
        this.BlockType = type;

        this.Orientation = orientation;

        switch (type)
        {
            case EBlockType.Straight:
                {
                    if (orientation % 2 == 0)
                    {
                        NorthSide.JointType = EBlockJointType.BlockToBlock;
                        EastSide.JointType = EBlockJointType.None;
                        SouthSide.JointType = EBlockJointType.BlockToBlock;
                        WestSide.JointType = EBlockJointType.None;
                    }
                    else
                    {
                        NorthSide.JointType = EBlockJointType.None;
                        EastSide.JointType = EBlockJointType.BlockToBlock;
                        SouthSide.JointType = EBlockJointType.None;
                        WestSide.JointType = EBlockJointType.BlockToBlock;
                    }
                        break;
                }
            default:
                {
                    break;
                }
        }

    }
    public EBlockType GetBlockType()
    {
        return this.BlockType;
    }

    public void SetMapXPos(int x) { MapXPos = x; }
    public int GetMapXPos() { return MapXPos; }
    public void SetMapZPos(int z) { MapZPos = z; }
    public int GetMapZPos() { return MapZPos; }

    public void SetOrientation(int value) { this.Orientation = value; }
    public int GetOrientation() { return this.Orientation; }

    public void CreateBlock(EBlockType type, EBlockJointType pathPosition, int orientation = 0) // If the block is the entrance block, pass in Enterance, same for exit, if it is in between, pass in BlockToBlock
    {
        
        switch (pathPosition)
        {
            case EBlockJointType.Entrance: // block is the entrance block
                {
                    this.SouthSide.JointType = EBlockJointType.Entrance; // always enter from the south
                    break;
                }
            case EBlockJointType.Exit:
                {
                    this.NorthSide.JointType = EBlockJointType.Exit; // always exit to the north
                    break;
                }
            default:
                {
                    break;
                }
        }

        switch (type)
        {
            case EBlockType.Straight:
                {

                    break;
                }
            default:
                {
                    break;
                }
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
