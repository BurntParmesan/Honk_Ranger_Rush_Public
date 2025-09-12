using UnityEngine;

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
    BlockSide NorthSide = new BlockSide { Direction = EBlockJointDirection.North };
    BlockSide EastSide = new BlockSide { Direction = EBlockJointDirection.East };
    BlockSide SouthSide = new BlockSide { Direction = EBlockJointDirection.South };
    BlockSide WestSide = new BlockSide { Direction = EBlockJointDirection.West };




    EBlockType BlockType;

    int MapXPos;
    int MapZPos;

    public void SetBlockType(EBlockType type)
    {
        this.BlockType = type;
    }
    public EBlockType GetBlockType()
    {
        return this.BlockType;
    }

    public void SetMapXPos(int x) { MapXPos = x; }
    public int GetMapXPos() { return MapXPos; }
    public void SetMapZPos(int z) { MapZPos = z; }
    public int GetMapZPos() { return MapZPos; }



    public void CreateBlock(EBlockType type, EBlockJointType pathPosition, int orientation = 0)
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
