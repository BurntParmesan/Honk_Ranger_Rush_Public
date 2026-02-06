using UnityEngine;

public class LevelTileInterpreter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetTileType(ref LevelTile tile, ETileType type, int orientation = 0)
    {
        tile.TileType = type;

        tile.SetOrientation(orientation);

        switch (type)
        {
            case ETileType.Straight:
                {
                    if (orientation % 2 == 0)
                    {
                        tile.NorthSide = ETileJointType.TileToTile;
                        tile.EastSide = ETileJointType.None;
                        tile.SouthSide = ETileJointType.TileToTile;
                        tile.WestSide = ETileJointType.None;
                    }
                    else
                    {
                        tile.NorthSide = ETileJointType.None;
                        tile.EastSide = ETileJointType.TileToTile;
                        tile.SouthSide = ETileJointType.None;
                        tile.WestSide = ETileJointType.TileToTile;
                    }
                    break;
                }
            case ETileType.Corner:
                {
                    if (orientation < 2)
                    {
                        tile.NorthSide = ETileJointType.None;
                        tile.SouthSide = ETileJointType.TileToTile;
                    }
                    else
                    {
                        tile.NorthSide = ETileJointType.TileToTile;
                        tile.SouthSide = ETileJointType.None;
                    }
                    if ((orientation % 2) + orientation == 2)
                    {
                        tile.EastSide = ETileJointType.None;
                        tile.WestSide = ETileJointType.TileToTile;
                    }
                    else
                    {
                        tile.EastSide = ETileJointType.TileToTile;
                        tile.WestSide = ETileJointType.None;
                    }
                    break;
                }
            case ETileType.TJunction:
                {
                    tile.NorthSide = ETileJointType.TileToTile;
                    tile.EastSide = ETileJointType.TileToTile;
                    tile.SouthSide = ETileJointType.TileToTile;
                    tile.WestSide = ETileJointType.TileToTile;
                    tile.SetSide((ETileJointDirection)orientation, ETileJointType.None);
                    break;
                }
            case ETileType.Cross:
                {
                    tile.NorthSide = ETileJointType.TileToTile;
                    tile.EastSide = ETileJointType.TileToTile;
                    tile.SouthSide = ETileJointType.TileToTile;
                    tile.WestSide = ETileJointType.TileToTile;
                    break;
                }
            case ETileType.DeadEnd:
                {
                    tile.NorthSide = ETileJointType.None;
                    tile.EastSide = ETileJointType.None;
                    tile.SouthSide = ETileJointType.None;
                    tile.WestSide = ETileJointType.None;
                    tile.SetSide((ETileJointDirection)orientation, ETileJointType.TileToTile);
                    break;
                }
            case ETileType.Entrance:
                {
                    if (orientation % 2 == 0)
                    {
                        tile.EastSide = ETileJointType.None;
                        tile.WestSide = ETileJointType.None;
                    }
                    else
                    {
                        tile.NorthSide = ETileJointType.None;
                        tile.SouthSide = ETileJointType.None;
                    }
                    tile.SetSide((ETileJointDirection)orientation, ETileJointType.TileToTile);
                    int entranceSide = orientation + 2;
                    if (entranceSide > 3)
                    {
                        entranceSide -= 4;
                    }
                    tile.SetSide((ETileJointDirection)entranceSide, ETileJointType.Entrance);
                    break;
                }
            case ETileType.Exit:
                {
                    if (orientation % 2 == 0)
                    {
                        tile.EastSide = ETileJointType.None;
                        tile.WestSide = ETileJointType.None;
                    }
                    else
                    {
                        tile.NorthSide = ETileJointType.None;
                        tile.SouthSide = ETileJointType.None;
                    }
                    tile.SetSide((ETileJointDirection)orientation, ETileJointType.Exit);
                    int connectionSide = orientation + 2;
                    if (connectionSide > 3)
                    {
                        connectionSide -= 4;
                    }
                    tile.SetSide((ETileJointDirection)connectionSide, ETileJointType.TileToTile);
                    break;
                }
            default:
                {
                    break;
                }
        }

    }
}
