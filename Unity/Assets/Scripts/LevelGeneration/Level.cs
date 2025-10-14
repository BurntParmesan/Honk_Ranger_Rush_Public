using Unity.AI.Navigation;
using UnityEngine;

// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for storing the modular blocks in a single level
// 
// 
// Ver. 0.01: 12/09/2025: Samuel Hogan
// + barebones level architecture
//
// Ver. 0.02: 18/09/2025: Samuel Hogan
// + added PositionBlocks method to move blocks into world space based on their map coordinates
//
// Ver. 0.03: 19/09/2025: Samuel Hogan
// + Added XOffset formula to move blocks to 0 on X axis
//
// Ver. 0.04: 21/09/2025: Samuel Hogan
// + added CheckPosition and CachePosition functions for purposes of not making overlapping paths
// + added orientation functionality
//
// Ver. 0.05: 26/09/2025: Samuel Hogan
// + Changed level from acting as a standalone script to a script on a GameObject
// + Added BakeMesh function
//
// Ver. 0.06: 02/10/2025: Samuel Hogan
// + replaced all instances of "block" with "tile"
//
// Ver. 0.07: 13/10/2025: Filipe Botelho
// - removed rotation on tile, LevelTile will haddle Orientation
// + DEBUG_LOAD_TEST_LEVEL used to load test tiles and rotate them
//
public class Level : MonoBehaviour
{
    [SerializeField] bool DEBUG_LOAD_TEST_LEVEL = false;
    public LevelTile[] Tiles;

    bool[] TileSpaceCache;

    //public float tileScale = 1.0f;

    //int tileSize = 6;

    public void InitializeLevel(int tileCount)
    {
        Tiles = new LevelTile[tileCount];
        TileSpaceCache = new bool[(Tiles.Length + 1) * (Tiles.Length + 1) * 4];
        for (int i = 0; i < TileSpaceCache.Length; i++)
        {
            TileSpaceCache[i] = false;
        }
    }

    public bool AddTile(int mapXPos, int mapZPos, int tileIndex, LevelTile tile)
    {

        if (tileIndex > Tiles.Length)
        {
            // LEVEL IS FULL
            return false;
        }
        tile.SetMapXPos(mapXPos + (int)(Tiles.Length / 2));
        tile.SetMapZPos(mapZPos + (int)(Tiles.Length / 2));


        Tiles.SetValue(tile, tileIndex);


        return true;
    }

    public void PositionTiles(LevelGenerator origin, float tileScale = 1.0f)
    {
        float Offset = Tiles[0].TileSize * Tiles.Length * tileScale; // truncating is intentional
        foreach (var Tile in Tiles)
        {
            //Tile.transform.position = 


            Vector3 worldPos = Vector3.zero;

            worldPos = origin.transform.position;
            worldPos.x = worldPos.x + (Tile.GetMapXPos() * Tile.TileSize * tileScale) - Offset;
            worldPos.z = worldPos.z + (Tile.GetMapZPos() * Tile.TileSize * tileScale) - Offset;

            Tile.transform.localScale = new Vector3(tileScale, tileScale, tileScale);
            if(DEBUG_LOAD_TEST_LEVEL)
                Tile.transform.rotation = Quaternion.Euler(0, Tile.GetOrientation() * 90.0f, 0);
            Tile.transform.position = worldPos;
        }
    }

    public void BakeNavMesh()
    {
        NavMeshSurface navMeshSurface = GetComponent<NavMeshSurface>();
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }
    }



    public bool CheckPosition(int x, int y)
    {
        return !TileSpaceCache[(y + (int)(Tiles.Length / 2)) * Tiles.Length + x + (int)(Tiles.Length / 2)];
    }
    public bool CheckPosition(int x, int y, ETileJointDirection direction)
    {
        switch(direction)
        {
            case ETileJointDirection.North:
                {
                    return CheckPosition(x, y + 1);
                }
                case ETileJointDirection.East:
                { 
                    return CheckPosition(x + 1, y);
                }
                case ETileJointDirection.South:
                {
                    return CheckPosition(x, y - 1);
                }
                case ETileJointDirection.West:
                {
                    return CheckPosition(x - 1, y);
                }
        }

        return false;
    }
    public bool CachePosition(int x, int y)
    {
        if (TileSpaceCache[(y + (int)(Tiles.Length / 2)) * Tiles.Length + x + (int)(Tiles.Length / 2)]) // the location is already occupied, this should never be true
        {
            return false;
        }
        TileSpaceCache[(y + (int)(Tiles.Length / 2)) * Tiles.Length + x + (int)(Tiles.Length / 2)] = true;

        return true;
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
