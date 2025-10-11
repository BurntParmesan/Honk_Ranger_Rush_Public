using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Splines;
using Spline = UnityEngine.Splines.Spline;
[System.Serializable]
public struct SRoomTileData
{
    [SerializeField] public EBiome biome;
    [SerializeField] public RoomTileScriptableObject roomScriptableObject;
}
public enum ERoomTileCardinal
{ 
    North,
    South,
    East,
    West,
    None,
    MAX
}
public enum ERoomTileBoundaryTypes
{
    Boundary,
    Opening,
    None,
    MAX
}
public struct SRoomTileBoundaryData
{
    public GameObject tile;
    public Dictionary<ERoomTileCardinal, ERoomTileBoundaryTypes> roomTileBoundaryData;
}
public class RoomTileGenerator : MonoBehaviour
{
    List<List<SRoomTileBoundaryData>> roomTilesDataList = new List<List<SRoomTileBoundaryData>>();
    List<List<Plane>> roomTiles2DList = new List<List<Plane>>();
    [SerializeField] public GameObject roomPlanePrefab;
    [Header("Enviroment Settings")]
    [SerializeField] public List<SRoomTileData>roomDataList = new List<SRoomTileData>();
    public void Init(EBiome biome, Vector3 startingPOS, List<List<SRoomTileBoundaryData>> roomTilesInfo)
    {
        RoomTileScriptableObject data = SelectRoomTileScriptableObject(biome);
        if (data == null)
        {
            Debug.Log("RoomTileGenerator did not find RoomTileScriptableObject");
            return;
        }
       
    }

    private RoomTileScriptableObject SelectRoomTileScriptableObject(EBiome biome)
    {
        foreach (var data in roomDataList)
        {
            if (data.biome == biome)
            {
                return data.roomScriptableObject;
            }
        }
        return null;
    }

    private void Start()
    {
        Vector3 startingPOS = new Vector3(0, 0, 0);
        roomTilesDataList.Add(new List<SRoomTileBoundaryData>());
        roomTilesDataList.Add(new List<SRoomTileBoundaryData>());
        roomTilesDataList.Add(new List<SRoomTileBoundaryData>());

        SRoomTileBoundaryData temp = new SRoomTileBoundaryData();
        temp.roomTileBoundaryData = new Dictionary<ERoomTileCardinal, ERoomTileBoundaryTypes>();

        temp.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp.roomTileBoundaryData.Add(ERoomTileCardinal.South,ERoomTileBoundaryTypes.Opening);
        //temp.roomTileBoundaryData.Add(ERoomTileCardinal.West, ERoomTileBoundaryTypes.Boundary);
        //temp.roomTileBoundaryData.Add(ERoomTileCardinal.North, ERoomTileBoundaryTypes.Boundary);
        roomTilesDataList[0].Add(temp);
        SRoomTileBoundaryData temp2 = new SRoomTileBoundaryData();
        temp2.roomTileBoundaryData = new Dictionary<ERoomTileCardinal, ERoomTileBoundaryTypes>();
  
        temp2.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        temp2.roomTileBoundaryData.Add(ERoomTileCardinal.South, ERoomTileBoundaryTypes.Boundary);
        temp2.roomTileBoundaryData.Add(ERoomTileCardinal.East, ERoomTileBoundaryTypes.Boundary);

        roomTilesDataList[0].Add(temp2);
        SRoomTileBoundaryData temp3 = new SRoomTileBoundaryData();
        temp3.roomTileBoundaryData = new Dictionary<ERoomTileCardinal, ERoomTileBoundaryTypes>();
     
        temp3.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        temp3.roomTileBoundaryData.Add(ERoomTileCardinal.North, ERoomTileBoundaryTypes.Boundary);
        temp3.roomTileBoundaryData.Add(ERoomTileCardinal.West, ERoomTileBoundaryTypes.Boundary);

        roomTilesDataList[1].Add(temp3);
        SRoomTileBoundaryData temp4 = new SRoomTileBoundaryData();
        temp4.roomTileBoundaryData = new Dictionary<ERoomTileCardinal, ERoomTileBoundaryTypes>();
   
        temp4.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        temp4.roomTileBoundaryData.Add(ERoomTileCardinal.East, ERoomTileBoundaryTypes.Boundary);
        temp4.roomTileBoundaryData.Add(ERoomTileCardinal.North, ERoomTileBoundaryTypes.Opening);

        roomTilesDataList[1].Add(temp4);

        GenerateRoomTile(startingPOS);
    }

    void GenerateRoomTile(Vector3 startingPOS)
    {
        Vector3 size = CalculatePrefabSize(roomPlanePrefab);
        for (int i = 0; i < roomTilesDataList.Count; i++) 
        {
            Vector3 spawnPOS = startingPOS;
            spawnPOS.z = i * size.z;
            foreach (var tile in roomTilesDataList[i])
            {
                tile.tile.transform.position = spawnPOS;
                CreateBoundary(tile, size);
                spawnPOS.x += size.x;
            }
        }
    }
    void CreateBoundary(SRoomTileBoundaryData data, Vector3 size/*Dictionary<ERoomTileCardinal, ERoomTileBoundaryTypes> data,Vector3 centerPOS, Vector3 size*/)
    {
        float edgeDistanceX = ((size.x * 0.25f));
        float edgeDistanceZ = ((size.z * 0.25f));
        foreach (var (direction,boundaryType) in data.roomTileBoundaryData)
        {
            switch (direction)
            {
                case ERoomTileCardinal.North:
                    switch (boundaryType)
                    {
                        case ERoomTileBoundaryTypes.Boundary:
                            Vector3 startPOS = new Vector3();
                            startPOS.x = edgeDistanceX;
                            startPOS.z = -edgeDistanceZ;
                            Vector3 endPOS = new Vector3();
                            endPOS.x = -edgeDistanceX;
                            endPOS.z = -edgeDistanceZ;
                            CreateSpline(data.tile, startPOS, endPOS);
                            break;
                        case ERoomTileBoundaryTypes.Opening:

                            break;
                        default:
                            break;
                    }
                    break;
                case ERoomTileCardinal.South:
                    switch (boundaryType)
                    {
                        case ERoomTileBoundaryTypes.Boundary:
                            Vector3 startPOS = new Vector3();
                            startPOS.x = edgeDistanceX;
                            startPOS.z = edgeDistanceZ;
                            Vector3 endPOS = new Vector3();
                            endPOS.x = -edgeDistanceX;
                            endPOS.z = edgeDistanceZ;
                            CreateSpline(data.tile, startPOS, endPOS);
                            break;
                        case ERoomTileBoundaryTypes.Opening:

                            break;
                        default:
                            break;
                    }
                    break;
                case ERoomTileCardinal.East:
                    switch (boundaryType)
                    {
                        case ERoomTileBoundaryTypes.Boundary:
                            Vector3 startPOS = new Vector3();
                            startPOS.x = -edgeDistanceX;
                            startPOS.z = -edgeDistanceZ;
                            Vector3 endPOS = new Vector3();
                            endPOS.x = -edgeDistanceX;
                            endPOS.z = edgeDistanceZ;
                            CreateSpline(data.tile, startPOS, endPOS);
                            break;
                        case ERoomTileBoundaryTypes.Opening:

                            break;
                        default:
                            break;
                    }
                    break;
                case ERoomTileCardinal.West:
                    switch (boundaryType)
                    {
                        case ERoomTileBoundaryTypes.Boundary:
                            Vector3 startPOS = new Vector3();
                            startPOS.x = edgeDistanceX;
                            startPOS.z = edgeDistanceZ;
                            Vector3 endPOS = new Vector3();
                            endPOS.x = edgeDistanceX;
                            endPOS.z = -edgeDistanceZ;
                            CreateSpline(data.tile, startPOS, endPOS);
                            break;
                        case ERoomTileBoundaryTypes.Opening:

                            break;
                        default:
                            break;
                    }
                    break;
                case ERoomTileCardinal.None:
                    break;
                case ERoomTileCardinal.MAX:
                    break;
                default:
                    break;
            }
        }
    }

    void CreateSpline(GameObject tile, Vector3 startPOS,Vector3 endPOS)
    {
        SplineContainer container;
        container = tile.GetComponent<SplineContainer>();
        //Spline spline;
        //if (container == null)
        //{
        //    container = tile.AddComponent<SplineContainer>();
        //    spline = container.Spline;
        //}
        //else 
        //{
        //    spline = container.AddSpline();
        //}
        Spline spline = container.AddSpline();




        spline.Add(new BezierKnot(startPOS));
        spline.Add(new BezierKnot(endPOS));
    }
    Vector3 GetPlaneSize(GameObject plane)
    {
        MeshFilter meshFilter = plane.GetComponent<MeshFilter>();
        Bounds boundsJamesBounds = meshFilter.mesh.bounds;
        Vector3 planeScale = plane.transform.localScale;
        return Vector3.Scale(boundsJamesBounds.size, planeScale);
    }

    Vector3 CalculatePrefabSize(GameObject objectToCalc)
    {
        Vector3 size = new Vector3();
        GameObject tempGO = Instantiate(objectToCalc, transform.position, objectToCalc.transform.rotation, transform);
        Vector3 newScale = new Vector3
            (
                (1 / transform.localScale.x) * tempGO.transform.localScale.x,
                (1 / transform.localScale.y) * tempGO.transform.localScale.y,
                (1 / transform.localScale.z) * tempGO.transform.localScale.z
            );

        tempGO.transform.localScale = newScale;
        Renderer prefabRenderer = tempGO.GetComponentInChildren<Renderer>();
        size = prefabRenderer.bounds.size;
        Destroy(tempGO);
        return size;
    }

}
