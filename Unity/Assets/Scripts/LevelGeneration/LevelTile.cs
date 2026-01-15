using System.Collections.Generic;
using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for defining and storing the characteristics of a given block in
// a level, it will assist  in level generation and seperate path making
// 
// Ver. 1.1.1: 12/09/2025: Samuel Hogan
// + added block joint direction, block joint type, and block type enums
// + added block side struct
// + some getters and setters in place
//
// Ver. 1.1.2: 21/09/2025: Samuel Hogan
// + added Orientation member variable
//
// Ver. 2.1.1: 02/10/2025: Samuel Hogan
// + file name changed from "LevelBlock" to "LevelTile"
// + changed all instances of "block" to "tile"
//
// Ver. 2.1.2: 03/10/2025: Samuel Hogan
// + added Entrance tile type
//
// Ver. 2.1.3: 07/10/2025: Samuel Hogan
// + Added CorrectTileType which correctly sets tile types based on their joints
//
// Ver. 2.1.4: 12/10/2025: Samuel Hogan
// + Added GetOpenJoint method for branching level purposes
//
// Ver. 2.1.5: 13/10/2025: Filipe Botelho
// + added corner,exit,entrance and deadend in the switch case in SetTileType
// + CreateTileBoundary will create the data needed for generating a tile
// + added boundaryData.tileScale = tileScale; to CreateTileBoundary
//
// Ver. 2.1.6: 15/10/2025: Samuel Hogan
// + Added CalculateConerOrientation function
//
// Ver. 2.1.7: 15/10/2025: Filipe Botelho
// + added get set to biome variable
// + added more condition checks for CreateTileBoundary
//
// Ver. 2.2.1: 20/10/2025: Samuel Hogan
// + Added TileToRoom, RoomToRoom, and RoomToTile TileJointTypes
//
// Ver. 2.3.1: 27/10/2025: Samuel Hogan
// + Changed NorthSide, EastSide, SouthSide, and WestSide from TileSide to ETileJointType, since JointType was the only value being used
//
// Ver. 2.3.2: 29/10/2025: Samuel Hogan
// - removed TileSide struct, it was not used
//
// Ver. 2.3.3: 27/10/2025: Filipe Botelho
// + added TileScale, and changed TileSize to get,set
//
// Ver. 2.3.4: 06/11/2025: Samuel Hogan
// + Added getters for North, East, South, and WestSide
// + North, East, South, and WestSide are all currently public for debugging purposes, they will be made private
//
// Ver. 2.4.1: 07/11/2025: Samuel Hogan
// + Added MapYPos and associated architecture
//
// Ver. 2.4.2: 10/11/2025: Samuel Hogan
// - removed some unneeded comments
//
// Ver. 2.4.3: 30/11/2025: Samuel Hogan
// + added Undefined to ETileJointType
// + changed side defaults from None to Undefined
// + added correction in CorrectTileType to set all undefined sides to be None
//
// Ver. 2.4.4: 30/11/2025: Samuel Hogan
// - removed all instances of Undefined ETileJointType, as it should not actually be needed
//
// Ver. 2.4.5: 15/01/2026: Samuel Hogan
// + changed version history from 0.#edit number# to #version#.#feature#.#fix#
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
    RoomToTile//,
    //Undefined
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

public class LevelTile : MonoBehaviour
{

    //public float TileSize = 20;
    public float TileSize { get; set; }
    public Vector3 TileScale { get; set; }

    public ETileJointType NorthSide = ETileJointType.None;
    public ETileJointType EastSide = ETileJointType.None;
    public ETileJointType SouthSide = ETileJointType.None;
    public ETileJointType WestSide = ETileJointType.None;

    public ETileJointType GetNorthSide() { return NorthSide; }
    public ETileJointType GetEastSide() { return EastSide; }
    public ETileJointType GetSouthSide() { return SouthSide; }
    public ETileJointType GetWestSide() { return WestSide; }

    public void SetNorthSide(ETileJointType type)
    {
        NorthSide = type;
    }
    public void SetEastSide(ETileJointType type)
    {
        EastSide = type;
    }
    public void SetSouthSide(ETileJointType type)
    {
        SouthSide = type;
    }
    public void SetWestSide(ETileJointType type)
    {
        WestSide = type;
    }


    public ETileType TileType;

    int MapXPos;
    float MapYPos;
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
                        NorthSide = ETileJointType.TileToTile;
                        EastSide = ETileJointType.None;
                        SouthSide = ETileJointType.TileToTile;
                        WestSide = ETileJointType.None;
                    }
                    else
                    {
                        NorthSide = ETileJointType.None;
                        EastSide = ETileJointType.TileToTile;
                        SouthSide = ETileJointType.None;
                        WestSide = ETileJointType.TileToTile;
                    }
                    break;
                }
            case ETileType.Corner:
                {
                    if (orientation < 2)
                    {
                        NorthSide = ETileJointType.None;
                        SouthSide = ETileJointType.TileToTile;
                    }
                    else
                    {
                        NorthSide = ETileJointType.TileToTile;
                        SouthSide = ETileJointType.None;
                    }
                    if ((orientation % 2) + orientation == 2)
                    {
                        EastSide = ETileJointType.None;
                        WestSide = ETileJointType.TileToTile;
                    }
                    else
                    {
                        EastSide = ETileJointType.TileToTile;
                        WestSide = ETileJointType.None;
                    }
                    break;
                }
            case ETileType.TJunction:
                {
                    NorthSide = ETileJointType.TileToTile;
                    EastSide = ETileJointType.TileToTile;
                    SouthSide = ETileJointType.TileToTile;
                    WestSide = ETileJointType.TileToTile;
                    SetSide((ETileJointDirection)orientation, ETileJointType.None);
                    break;
                }
            case ETileType.Cross:
                {
                    NorthSide = ETileJointType.TileToTile;
                    EastSide = ETileJointType.TileToTile;
                    SouthSide = ETileJointType.TileToTile;
                    WestSide = ETileJointType.TileToTile;
                    break;
                }
            case ETileType.DeadEnd:
                {
                    NorthSide = ETileJointType.None;
                    EastSide = ETileJointType.None;
                    SouthSide = ETileJointType.None;
                    WestSide = ETileJointType.None;
                    SetSide((ETileJointDirection)orientation, ETileJointType.TileToTile);
                    break;
                }
            case ETileType.Entrance:
                {
                    if (orientation % 2 == 0)
                    {
                        EastSide = ETileJointType.None;
                        WestSide = ETileJointType.None;
                    }
                    else
                    {
                        NorthSide = ETileJointType.None;
                        SouthSide = ETileJointType.None;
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
                        EastSide = ETileJointType.None;
                        WestSide = ETileJointType.None;
                    }
                    else
                    {
                        NorthSide = ETileJointType.None;
                        SouthSide = ETileJointType.None;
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
    public void SetMapYPos(float y) { MapYPos = y; }
    public float GetMapYPos() { return MapYPos; }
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
        //// if any sides are still marked as undefined, set them to be None
        //if(NorthSide == ETileJointType.Undefined)
        //{
        //    NorthSide = ETileJointType.None;
        //}
        //if(EastSide == ETileJointType.Undefined)
        //{
        //    EastSide = ETileJointType.None;
        //}
        //if (SouthSide == ETileJointType.Undefined)
        //{
        //    SouthSide = ETileJointType.None;
        //}
        //if (WestSide == ETileJointType.Undefined)
        //{
        //    WestSide = ETileJointType.None;
        //}

        if (NorthSide == ETileJointType.RoomToRoom || NorthSide == ETileJointType.RoomToTile ||
            EastSide == ETileJointType.RoomToRoom || EastSide == ETileJointType.RoomToTile ||
            SouthSide == ETileJointType.RoomToRoom || SouthSide == ETileJointType.RoomToTile ||
            WestSide == ETileJointType.RoomToRoom || WestSide == ETileJointType.RoomToTile)
        {
            Orientation = 0;
            return ETileType.Room;
        }


        int jointsID = 0; // each side that has a TileToTile joint will increase the jointsID by its corresponding value
        if (NorthSide == ETileJointType.TileToTile)
        {
            jointsID += 2;
        }
        if (EastSide == ETileJointType.TileToTile)
        {
            jointsID += 4;
        }
        if (SouthSide == ETileJointType.TileToTile)
        {
            jointsID += 8;
        }
        if (WestSide == ETileJointType.TileToTile)
        {
            jointsID += 16;
        }

        JointID = jointsID;

        // if has an entrance or exit node
        if (NorthSide == ETileJointType.Entrance ||
            EastSide == ETileJointType.Entrance ||
            SouthSide == ETileJointType.Entrance ||
            WestSide == ETileJointType.Entrance)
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
        if (NorthSide == ETileJointType.Exit ||
            EastSide == ETileJointType.Exit ||
            SouthSide == ETileJointType.Exit ||
            WestSide == ETileJointType.Exit)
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
                    NorthSide = type;
                    break;
                }
            case ETileJointDirection.East:
                {
                    EastSide = type;
                    break;
                }
            case ETileJointDirection.South:
                {
                    SouthSide = type;
                    break;
                }
            case ETileJointDirection.West:
                {
                    WestSide = type;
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
        if (NorthSide == ETileJointType.None)
        {
            if (position == openJointIndex)
            {
                return ETileJointDirection.North;
            }
            openJointIndex++;
        }

        if (EastSide == ETileJointType.None)
        {
            if (position == openJointIndex)
            {
                return ETileJointDirection.East;
            }
            openJointIndex++;
        }

        if (SouthSide == ETileJointType.None)
        {
            if (position == openJointIndex)
            {
                return ETileJointDirection.South;
            }
            openJointIndex++;
        }

        if (WestSide == ETileJointType.None)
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
        MapYPos = tile.GetMapYPos();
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
        if (SouthSide == ETileJointType.None || SouthSide == ETileJointType.Entrance || SouthSide == ETileJointType.Exit)
        {
            boundaryData.tileBoundaryDictionary.Add(ETileBoundaryCardinal.South, new SBoundarySplines());
        }
        if (EastSide == ETileJointType.None || EastSide == ETileJointType.Entrance || EastSide == ETileJointType.Exit)
        {
            boundaryData.tileBoundaryDictionary.Add(ETileBoundaryCardinal.East, new SBoundarySplines());
        }
        if (WestSide == ETileJointType.None || WestSide == ETileJointType.Entrance || WestSide == ETileJointType.Exit)
        {
            boundaryData.tileBoundaryDictionary.Add(ETileBoundaryCardinal.West, new SBoundarySplines());
        }
        return boundaryData;
    }
}
