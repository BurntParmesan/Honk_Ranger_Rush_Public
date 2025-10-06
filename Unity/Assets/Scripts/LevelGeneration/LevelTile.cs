using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for defining and storing the characteristics of a given block in
// a level, it will assist  in level generation and seperate path making
// 
// Ver. 0.01: 12/09/2025: Samuel Hogan
// + added block joint direction, block joint type, and block type enums
// + added block side struct
// + some getters and setters in place
//
// Ver. 0.02: 21/09/2025: Samuel Hogan
// + added Orientation member variable
//
// Ver. 0.03: 02/10/2025: Samuel Hogan
// + file name changed from "LevelBlock" to "LevelTile"
// + changed all instances of "block" to "tile"
//
// Ver. 0.04: 03/10/2025: Samuel Hogan
// + added Entrance tile type


public enum ETileJointDirection : int
{
    North = 0, // positive Z
    East, // positive X
    South, // negative Z
    West // negative X
}
public enum ETileJointType : int
{
    None = 0,
    TileToTile,
    Entrance,
    Exit
}

public enum ETileType : int
{
    Straight = 0,
    Corner,
    TJunction,
    Cross,
    DeadEnd,
    Entrance,
    Exit
}

public struct TileSide
{
    public ETileJointDirection Direction;
    public ETileJointType JointType;

    LevelTile TileThisConnectsTo;
}

public class LevelTile : MonoBehaviour
{

    public float TileSize = 6;

    TileSide NorthSide = new TileSide { Direction = ETileJointDirection.North };
    TileSide EastSide = new TileSide { Direction = ETileJointDirection.East };
    TileSide SouthSide = new TileSide { Direction = ETileJointDirection.South };
    TileSide WestSide = new TileSide { Direction = ETileJointDirection.West };

    bool SpawnsEnemies = true;
    public void SetNorthSide(ETileJointType type)
    {
        NorthSide.JointType = type;
    }
    public void SetEastSide(ETileJointType type)
    {
        EastSide.JointType = type;
    }
    public void SetSouthSide(ETileJointType type)
    {
        SouthSide.JointType = type;
    }
    public void SetWestSide(ETileJointType type)
    {
        WestSide.JointType = type;
    }


    ETileType TileType;

    int MapXPos;
    int MapZPos;

    int Orientation;

    public void SetTileType(ETileType type, int orientation = 0)
    {
        this.TileType = type;

        this.Orientation = orientation;

        switch (type)
        {
            case ETileType.Straight:
                {
                    if (orientation % 2 == 0)
                    {
                        NorthSide.JointType = ETileJointType.TileToTile;
                        EastSide.JointType = ETileJointType.None;
                        SouthSide.JointType = ETileJointType.TileToTile;
                        WestSide.JointType = ETileJointType.None;
                    }
                    else
                    {
                        NorthSide.JointType = ETileJointType.None;
                        EastSide.JointType = ETileJointType.TileToTile;
                        SouthSide.JointType = ETileJointType.None;
                        WestSide.JointType = ETileJointType.TileToTile;
                    }
                        break;
                }
            default:
                {
                    break;
                }
        }

    }
    public ETileType GetTileType()
    {
        return this.TileType;
    }

    public void SetMapXPos(int x) { MapXPos = x; }
    public int GetMapXPos() { return MapXPos; }
    public void SetMapZPos(int z) { MapZPos = z; }
    public int GetMapZPos() { return MapZPos; }

    public void SetOrientation(int value) { this.Orientation = value; }
    public int GetOrientation() { return this.Orientation; }

    public void CreateTile(ETileType type, ETileJointType pathPosition, int orientation = 0) // If the Tile is the entrance Tile, pass in Enterance, same for exit, if it is in between, pass in TileToTile
    {
        
        switch (pathPosition)
        {
            case ETileJointType.Entrance: // Tile is the entrance Tile
                {
                    this.SouthSide.JointType = ETileJointType.Entrance; // always enter from the south
                    break;
                }
            case ETileJointType.Exit:
                {
                    this.NorthSide.JointType = ETileJointType.Exit; // always exit to the north
                    break;
                }
            default:
                {
                    break;
                }
        }

        switch (type)
        {
            case ETileType.Straight:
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
