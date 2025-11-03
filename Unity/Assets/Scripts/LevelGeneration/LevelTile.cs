using System.Collections.Generic;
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
//
// Ver. 0.05: 07/10/2025: Samuel Hogan
// + Added CorrectTileType which correctly sets tile types based on their joints
//
// Ver. 0.06: 12/10/2025: Samuel Hogan
// + Added GetOpenJoint method for branching level purposes
//
// Ver. 0.07: 13/10/2025: Filipe Botelho
// + added corner,exit,entrance and deadend in the switch case in SetTileType
// + CreateTileBoundary will create the data needed for generating a tile
// + added boundaryData.tileScale = tileScale; to CreateTileBoundary
//
// Ver. 0.08: 15/10/2025: Samuel Hogan
// + Added CalculateConerOrientation function
//
// Ver. 0.09: 15/10/2025: Filipe Botelho
// + added get set to biome variable
// + added more condition checks for CreateTileBoundary
//
// Ver. 0.10: 20/10/2025: Samuel Hogan
// + Added TileToRoom, RoomToRoom, and RoomToTile TileJointTypes
//
// Ver. 0.11: 27/10/2025: Samuel Hogan
// + Changed NorthSide, EastSide, SouthSide, and WestSide from TileSide to ETileJointType, since JointType was the only value being used
//
// Ver. 0.12: 29/10/2025: Samuel Hogan
// - removed TileSide struct, it was not used
//
// Ver. 0.13: 27/10/2025: Filipe Botelho
// + added TileScale, and changed TileSize to get,set
//
public enum ETileJointDirection : int
{
    North = 0, // positive Z
    East, // positive X
    South, // negative Z
    West, // negative X
    ERROR
}
public enum ETileJointType : int
{
    None = 0,
    TileToTile,
    Entrance,
    Exit,
    TileToRoom,
    RoomToRoom,
    RoomToTile
}

public enum ETileType : int
{
    Straight = 0,
    Corner,
    TJunction,
    Cross,
    DeadEnd,
    Entrance,
    Exit,
    Room
}

//public struct TileSide
//{
//    public ETileJointDirection Direction;
//    public ETileJointType JointType;

//    LevelTile TileThisConnectsTo;
//}

public class LevelTile : MonoBehaviour
{

    //public float TileSize = 20;
    public float TileSize { get; set; }
    public Vector3 TileScale { get; set; }

    //TileSide NorthSide = new TileSide { Direction = ETileJointDirection.North, JointType = ETileJointType.None };
    //TileSide EastSide = new TileSide { Direction = ETileJointDirection.East, JointType = ETileJointType.None };
    //TileSide SouthSide = new TileSide { Direction = ETileJointDirection.South, JointType = ETileJointType.None };
    //TileSide WestSide = new TileSide { Direction = ETileJointDirection.West, JointType = ETileJointType.None };


    ETileJointType NorthSide = ETileJointType.None;
    ETileJointType EastSide = ETileJointType.None;
    ETileJointType SouthSide = ETileJointType.None;
    ETileJointType WestSide = ETileJointType.None;



    bool SpawnsEnemies = true;
    public void SetNorthSide(ETileJointType type)
    {
        NorthSide/*.JointType*/ = type;
    }
    public void SetEastSide(ETileJointType type)
    {
        EastSide/*.JointType*/ = type;
    }
    public void SetSouthSide(ETileJointType type)
    {
        SouthSide/*.JointType*/ = type;
    }
    public void SetWestSide(ETileJointType type)
    {
        WestSide/*.JointType*/ = type;
    }


    ETileType TileType;

    int MapXPos;
    int MapZPos;

    int Orientation;

    public EBiome biome { get; set; }

    private int JointID;

    public int GetJointID() { return JointID; }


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
                        NorthSide/*.JointType*/ = ETileJointType.TileToTile;
                        EastSide/*.JointType*/ = ETileJointType.None;
                        SouthSide/*.JointType*/ = ETileJointType.TileToTile;
                        WestSide/*.JointType*/ = ETileJointType.None;
                    }
                    else
                    {
                        NorthSide/*.JointType*/ = ETileJointType.None;
                        EastSide/*.JointType*/ = ETileJointType.TileToTile;
                        SouthSide/*.JointType*/ = ETileJointType.None;
                        WestSide/*.JointType*/ = ETileJointType.TileToTile;
                    }
                    break;
                }
            case ETileType.Corner:
                {
                    if (orientation < 2)
                    {
                        NorthSide/*.JointType*/ = ETileJointType.None;
                        SouthSide/*.JointType*/ = ETileJointType.TileToTile;
                    }
                    else
                    {
                        NorthSide/*.JointType*/ = ETileJointType.TileToTile;
                        SouthSide/*.JointType*/ = ETileJointType.None;
                    }
                    if ((orientation % 2) + orientation == 2)
                    {
                        EastSide/*.JointType*/ = ETileJointType.None;
                        WestSide/*.JointType*/ = ETileJointType.TileToTile;
                    }
                    else
                    {
                        EastSide/*.JointType*/ = ETileJointType.TileToTile;
                        WestSide/*.JointType*/ = ETileJointType.None;
                    }
                    break;
                }
            case ETileType.TJunction:
                {
                    NorthSide/*.JointType*/ = ETileJointType.TileToTile;
                    EastSide/*.JointType*/ = ETileJointType.TileToTile;
                    SouthSide/*.JointType*/ = ETileJointType.TileToTile;
                    WestSide/*.JointType*/ = ETileJointType.TileToTile;
                    SetSide((ETileJointDirection)orientation, ETileJointType.None);
                    break;
                }
            case ETileType.Cross:
                {
                    NorthSide/*.JointType*/ = ETileJointType.TileToTile;
                    EastSide/*.JointType*/ = ETileJointType.TileToTile;
                    SouthSide/*.JointType*/ = ETileJointType.TileToTile;
                    WestSide/*.JointType*/ = ETileJointType.TileToTile;
                    break;
                }
            case ETileType.DeadEnd:
                {
                    NorthSide/*.JointType*/ = ETileJointType.None;
                    EastSide/*.JointType*/ = ETileJointType.None;
                    SouthSide/*.JointType*/ = ETileJointType.None;
                    WestSide/*.JointType*/ = ETileJointType.None;
                    SetSide((ETileJointDirection)orientation, ETileJointType.TileToTile);
                    break;
                }
            case ETileType.Entrance:
                {
                    if (orientation % 2 == 0)
                    {
                        EastSide/*.JointType*/ = ETileJointType.None;
                        WestSide/*.JointType*/ = ETileJointType.None;
                    }
                    else
                    {
                        NorthSide/*.JointType*/ = ETileJointType.None;
                        SouthSide/*.JointType*/ = ETileJointType.None;
                    }
                    SetSide((ETileJointDirection)orientation, ETileJointType.TileToTile);
                    int entranceSide = orientation + 2;
                    if (entranceSide > 3)
                    {
                        entranceSide -= 4;
                    }
                    SetSide((ETileJointDirection)entranceSide, ETileJointType.Entrance);
                    break;
                }
            case ETileType.Exit:
                {
                    if (orientation % 2 == 0)
                    {
                        EastSide/*.JointType*/ = ETileJointType.None;
                        WestSide/*.JointType*/ = ETileJointType.None;
                    }
                    else
                    {
                        NorthSide/*.JointType*/ = ETileJointType.None;
                        SouthSide/*.JointType*/ = ETileJointType.None;
                    }
                    SetSide((ETileJointDirection)orientation, ETileJointType.Exit);
                    int connectionSide = orientation + 2;
                    if (connectionSide > 3)
                    {
                        connectionSide -= 4;
                    }
                    SetSide((ETileJointDirection)connectionSide, ETileJointType.TileToTile);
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

    //public void CreateTile(ETileType type, ETileJointType pathPosition, int orientation = 0) // If the Tile is the entrance Tile, pass in Enterance, same for exit, if it is in between, pass in TileToTile
    //{

    //    switch (pathPosition)
    //    {
    //        case ETileJointType.Entrance: // Tile is the entrance Tile
    //            {
    //                this.SouthSide.JointType = ETileJointType.Entrance; // always enter from the south
    //                break;
    //            }
    //        case ETileJointType.Exit:
    //            {
    //                this.NorthSide.JointType = ETileJointType.Exit; // always exit to the north
    //                break;
    //            }
    //        default:
    //            {
    //                break;
    //            }
    //    }

    //    switch (type)
    //    {
    //        case ETileType.Straight:
    //            {

    //                break;
    //            }
    //        default:
    //            {
    //                break;
    //            }
    //    }
    //}

    public ETileType CorrectTileType()
    {
        if(NorthSide == ETileJointType.RoomToRoom || NorthSide == ETileJointType.RoomToTile ||
            EastSide == ETileJointType.RoomToRoom || EastSide == ETileJointType.RoomToTile ||
            SouthSide == ETileJointType.RoomToRoom || SouthSide == ETileJointType.RoomToTile ||
            WestSide == ETileJointType.RoomToRoom || WestSide == ETileJointType.RoomToTile ||)
        {
            Orientation = 0;
            return ETileType.Room;
        }


        int jointsID = 0; // each side that has a TileToTile joint will increase the jointsID by its corresponding value
        if (NorthSide/*.JointType*/ == ETileJointType.TileToTile)
        {
            jointsID += 2;
        }
        if (EastSide/*.JointType*/ == ETileJointType.TileToTile)
        {
            jointsID += 4;
        }
        if (SouthSide/*.JointType*/ == ETileJointType.TileToTile)
        {
            jointsID += 8;
        }
        if (WestSide/*.JointType*/ == ETileJointType.TileToTile)
        {
            jointsID += 16;
        }

        JointID = jointsID;

        // if has an entrance or exit node
        if (NorthSide/*.JointType*/ == ETileJointType.Entrance ||
            EastSide/*.JointType*/ == ETileJointType.Entrance ||
            SouthSide/*.JointType*/ == ETileJointType.Entrance ||
            WestSide/*.JointType*/ == ETileJointType.Entrance)
        {
            this.TileType = ETileType.Entrance;

            int logMod = 2;
            for (int i = 0; i < 4; i++) // determine which side the TileToTile joint is on and set the orientation appropriately
            {
                if (logMod == jointsID)
                {
                    Orientation = i;
                    break;
                }
                logMod *= 2;
            }

            return this.TileType;
        }
        if (NorthSide/*.JointType*/ == ETileJointType.Exit ||
            EastSide/*.JointType*/ == ETileJointType.Exit ||
            SouthSide/*.JointType*/ == ETileJointType.Exit ||
            WestSide/*.JointType*/ == ETileJointType.Exit)
        {
            this.TileType = ETileType.Exit;

            int logMod = 2;
            for (int i = 0; i < 4; i++) // determine which side the TileToTile joint is on and set the orientation appropriately
            {
                if (logMod == jointsID)
                {
                    Orientation = (i + 2) % 4;
                    break;
                }
                logMod *= 2;
            }

            return this.TileType;
        }


        if (jointsID == 0)
        {
            // ERROR
            Debug.Log("Level Tile error, piece has no connection points");
        }

        else if (jointsID == 30) // tile is cross
        {
            this.TileType = ETileType.Cross;
            Orientation = 0;
        }
        else if (jointsID % 10 == 0) // tile is straight
        {
            this.TileType = ETileType.Straight;
            Orientation = (jointsID / 10) - 1; // if jointsID == 10, tile is north-south, if jointsID == 20, tile is east-west
        }
        else if (jointsID % 6 == 0) // tile is corner
        {
            this.TileType = ETileType.Corner;

            int or = jointsID / 6;
            if (or == 2) // due to the way orientations are set for corner tiles, conversions need to take place
            {
                Orientation = 0;
            }
            else if (or == 4)
            {
                Orientation = 1;
            }
            else if (or == 3)
            {
                Orientation = 2;
            }
            else if (or == 1)
            {
                Orientation = 3;
            }
        }
        else // tile is either DeadEnd or TJunction
        {

            int logMod = 2;
            for (int i = 0; i <= 4; i++)
            {
                if (logMod == jointsID) // tile has exactly one TileToTile joint, thus is a DeadEnd tile
                {
                    this.TileType = ETileType.DeadEnd;
                    Orientation = (i + 2) % 4;
                    break;
                }
                else if (30 - logMod == jointsID) // tile has exactly three TileToTile joints, thus is a TJunction Tile
                {
                    this.TileType = ETileType.TJunction;
                    Orientation = i;
                    break;
                }
                logMod *= 2;
            }
        }
        return this.TileType;
    }

    public void SetSide(ETileJointDirection direction, ETileJointType type)
    {
        switch (direction)
        {
            case ETileJointDirection.North:
                {
                    NorthSide/*.JointType*/ = type;
                    break;
                }
            case ETileJointDirection.East:
                {
                    EastSide/*.JointType*/ = type;
                    break;
                }
            case ETileJointDirection.South:
                {
                    SouthSide/*.JointType*/ = type;
                    break;
                }
            case ETileJointDirection.West:
                {
                    WestSide/*.JointType*/ = type;
                    break;
                }
        }

    }

    public ETileJointDirection GetOpenJoint(int position)
    {
        if (position <= 0)
        {
            Debug.Log("Illegal value passed into GetOpenJoin, value is below one, specifically, value is: " + position);
            return ETileJointDirection.ERROR;
        }
        if (position > 2)
        {
            Debug.Log("GetOpenJoint was called on a tile and a value of " + position + " was passed in, typically, a value of 1 or 2 will be passed in.");
        }

        int openJointIndex = 1;
        if (NorthSide/*.JointType*/ == ETileJointType.None)
        {
            if (position == openJointIndex)
            {
                return ETileJointDirection.North;
            }
            openJointIndex++;
        }

        if (EastSide/*.JointType*/ == ETileJointType.None)
        {
            if (position == openJointIndex)
            {
                return ETileJointDirection.East;
            }
            openJointIndex++;
        }

        if (SouthSide/*.JointType*/ == ETileJointType.None)
        {
            if (position == openJointIndex)
            {
                return ETileJointDirection.South;
            }
            openJointIndex++;
        }

        if (WestSide/*.JointType*/ == ETileJointType.None)
        {
            if (position == openJointIndex)
            {
                return ETileJointDirection.West;
            }
            openJointIndex++;
        }

        Debug.Log("ERROR when getting OpenJoint on tile, number of open joints: " + openJointIndex + ", position searched for: " + position);
        return ETileJointDirection.ERROR;
    }

    public void SetTile(LevelTile tile)
    {
        TileSize = tile.TileSize;
        NorthSide = tile.NorthSide;
        EastSide = tile.EastSide;
        SouthSide = tile.SouthSide;
        WestSide = tile.WestSide;
        TileScale = tile.TileScale;

        TileType = tile.TileType;

        MapXPos = tile.GetMapXPos();
        MapZPos = tile.GetMapZPos();

        Orientation = tile.GetOrientation();

        JointID = tile.GetJointID();
    }

    public int CalculateConerOrientation(ETileJointDirection first, ETileJointDirection second)
    {
        int returnValue = 5;
        int jointsID = 0; // each side that has a TileToTile joint will increase the jointsID by its corresponding value
        if (first == ETileJointDirection.North || second == ETileJointDirection.North)
        {
            jointsID += 2;
        }
        if (first == ETileJointDirection.East || second == ETileJointDirection.East)
        {
            jointsID += 4;
        }
        if (first == ETileJointDirection.South || second == ETileJointDirection.South)
        {
            jointsID += 8;
        }
        if (first == ETileJointDirection.West || second == ETileJointDirection.West)
        {
            jointsID += 16;
        }

        int or = jointsID / 6;
        if (or == 2) // due to the way orientations are set for corner tiles, conversions need to take place
        {
            returnValue = 0;
        }
        else if (or == 4)
        {
            returnValue = 1;
        }
        else if (or == 3)
        {
            returnValue = 2;
        }
        else if (or == 1)
        {
            returnValue = 3;
        }

        return returnValue;
    }
    public STileBoundaryData CreateTileBoundary(GameObject roomTile)
    {
        STileBoundaryData boundaryData = new STileBoundaryData();
        boundaryData.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        boundaryData.tile = roomTile;
        boundaryData.tileScale = TileScale;
        boundaryData.tileSize = TileSize;
        if (NorthSide == ETileJointType.None || NorthSide == ETileJointType.Entrance || NorthSide == ETileJointType.Exit)
        {
            boundaryData.tileBoundaryDictionary.Add(ETileBoundaryCardinal.North, new SBoundarySplines());
        }
        if (SouthSide/*.JointType*/ == ETileJointType.None || SouthSide/*.JointType*/ == ETileJointType.Entrance || SouthSide/*.JointType*/ == ETileJointType.Exit)
        {
            boundaryData.tileBoundaryDictionary.Add(ETileBoundaryCardinal.South, new SBoundarySplines());
        }
        if (EastSide/*.JointType*/ == ETileJointType.None || EastSide/*.JointType*/ == ETileJointType.Entrance || EastSide/*.JointType*/ == ETileJointType.Exit)
        {
            boundaryData.tileBoundaryDictionary.Add(ETileBoundaryCardinal.East, new SBoundarySplines());
        }
        if (WestSide/*.JointType*/ == ETileJointType.None || WestSide/*.JointType*/ == ETileJointType.Entrance || WestSide/*.JointType*/ == ETileJointType.Exit)
        {
            boundaryData.tileBoundaryDictionary.Add(ETileBoundaryCardinal.West, new SBoundarySplines());
        }
        return boundaryData;
    }
}
