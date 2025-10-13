using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Splines;
using Random = UnityEngine.Random;
using Spline = UnityEngine.Splines.Spline;

// File Created: 25/10/10
// Author: Filipe Botelho
// This file will generate a room tile, create a boundary and fill them with eviroment assets.

// Ver. 0.01
// 13/10/22: Filipe B
// + CheckDistanceBetweenObjectAndBoundaries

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
    MAX
}
[System.Serializable]
public struct SBoundaryData
{
    public GameObject mainBoundaryPrefab;
    public int mainBoundaryProbabilityWeight;
    public int interruptProbabilityWeight;
    public List<GameObject> interruptPrefab;
}
public struct SBoundarySplines
{
    public SplineContainer boundarySplineContainer;
    public List<SBoundaryData> boundaryData;
}
public struct SRoomTileBoundaryData
{
    public GameObject tile;
    public Dictionary<ERoomTileCardinal, SBoundarySplines> roomTileBoundaryDictionary;
}
[System.Serializable]
public struct SEnviromentData
{
    public GameObject enviromentPrefab;
    public int minSpawnNumber;
    public int maxSpawnNumber;
    public float minScale;
    public float maxScale;
}
public class RoomTileGenerator : MonoBehaviour
{
    
    struct SEnviromentArea
    {
        public Vector3 bottomFrontLeftCorner { get; set; }
        public Vector3 bottomFrontRightCorner { get; set; }
        public Vector3 bottomBackLeftCorner { get; set; }
        public Vector3 bottomBackRightCorner { get; set; }
    }
    List<List<SRoomTileBoundaryData>> roomTilesDataList = new List<List<SRoomTileBoundaryData>>();
    [SerializeField] public GameObject roomPlanePrefab;
    [Header("Enviroment Settings")]
    [Range(0, 10)]
    [SerializeField] float distanceBetweenObjects = 1f;
    [SerializeField] public List<SRoomTileData> roomDataList = new List<SRoomTileData>();
    List<GameObject> placedObjectList = new List<GameObject>();
    List<SEnviromentArea> envAreaList = new List<SEnviromentArea>();
    
    [Header("Boundary Settings")]
    [SerializeField] bool ForceMatchingMainBoundary = false;
    List<SEnviromentData> enviromentDataList = new List<SEnviromentData>();
    List<SBoundaryData> boundaryDataList = new List<SBoundaryData>();
    public void Init(EBiome biome, Vector3 startingPOS, List<List<SRoomTileBoundaryData>> roomTilesInfo)
    {
        RoomTileScriptableObject data = SelectRoomTileScriptableObject(biome);
        if (data == null)
        {
            Debug.Log("RoomTileGenerator did not find RoomTileScriptableObject");
            return;
        }
        enviromentDataList = data.enviromentData;
        boundaryDataList = data.boundaryData;
        roomTilesDataList = roomTilesInfo;
        GenerateRoomTile(startingPOS);
        foreach (var tile in roomTilesDataList)
        {
            foreach (var roomTileBoundaryData in tile)
            {
                NewGenerateBoundary(roomTileBoundaryData);
                CreateEnviromentBox(roomTileBoundaryData);
                GenerateEnviroment(roomTileBoundaryData);
            }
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
        ////TODO for testing **REMOVE****************************//
        //Vector3 startingPOS = new Vector3(0, 0, 0);
        //roomTilesDataList.Add(new List<SRoomTileBoundaryData>());
        //roomTilesDataList.Add(new List<SRoomTileBoundaryData>());
        //roomTilesDataList.Add(new List<SRoomTileBoundaryData>());

        //SRoomTileBoundaryData temp = new SRoomTileBoundaryData();
        //temp.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp.roomTileBoundaryDictionary.Add(ERoomTileCardinal.West, new SBoundarySplines());
        //temp.roomTileBoundaryDictionary.Add(ERoomTileCardinal.South, new SBoundarySplines());
        //roomTilesDataList[0].Add(temp);

        //SRoomTileBoundaryData temp2 = new SRoomTileBoundaryData();
        //temp2.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp2.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp2.roomTileBoundaryDictionary.Add(ERoomTileCardinal.South, new SBoundarySplines());
        //roomTilesDataList[0].Add(temp2);

        //SRoomTileBoundaryData temp6 = new SRoomTileBoundaryData();
        //temp6.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp6.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp6.roomTileBoundaryDictionary.Add(ERoomTileCardinal.South, new SBoundarySplines());
        //roomTilesDataList[0].Add(temp6);

        //SRoomTileBoundaryData temp7 = new SRoomTileBoundaryData();
        //temp7.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp7.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp7.roomTileBoundaryDictionary.Add(ERoomTileCardinal.South, new SBoundarySplines());
        //temp7.roomTileBoundaryDictionary.Add(ERoomTileCardinal.East, new SBoundarySplines());
        //roomTilesDataList[0].Add(temp7);

        //SRoomTileBoundaryData temp3 = new SRoomTileBoundaryData();
        //temp3.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp3.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp3.roomTileBoundaryDictionary.Add(ERoomTileCardinal.West, new SBoundarySplines());
        //temp3.roomTileBoundaryDictionary.Add(ERoomTileCardinal.North, new SBoundarySplines());
        //roomTilesDataList[1].Add(temp3);

        //SRoomTileBoundaryData temp4 = new SRoomTileBoundaryData();
        //temp4.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp4.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp4.roomTileBoundaryDictionary.Add(ERoomTileCardinal.North, new SBoundarySplines());
        //roomTilesDataList[1].Add(temp4);

        //SRoomTileBoundaryData temp5 = new SRoomTileBoundaryData();
        //temp5.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp5.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //roomTilesDataList[1].Add(temp5);

        //SRoomTileBoundaryData temp8 = new SRoomTileBoundaryData();
        //temp8.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        //temp8.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        //temp8.roomTileBoundaryDictionary.Add(ERoomTileCardinal.North, new SBoundarySplines());
        //temp8.roomTileBoundaryDictionary.Add(ERoomTileCardinal.East, new SBoundarySplines());
        //roomTilesDataList[1].Add(temp8);
        ////***************************************************//
        //Init(EBiome.Forest, startingPOS, roomTilesDataList);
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
                CreateBoundarySpline(tile, size);
                spawnPOS.x += size.x;
            }
        }
    }
    void CreateBoundarySpline(SRoomTileBoundaryData data, Vector3 size)
    {
        float edgeDistanceX = ((size.x * 0.25f));
        float edgeDistanceZ = ((size.z * 0.25f));

        List<ERoomTileCardinal> directionList = data.roomTileBoundaryDictionary.Keys.ToList();
        List<BezierKnot> knotList = new List<BezierKnot>();
        if (directionList.Count == 3)//tiles with 3 boundaries
        {
            if (directionList.Contains(ERoomTileCardinal.North) && directionList.Contains(ERoomTileCardinal.East) && directionList.Contains(ERoomTileCardinal.West))
            {
                //[0] -5,0,-5
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //example knot[1] -3,0,2.2
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.6f);
                topMidPOS.z = (edgeDistanceZ * 0.44f);
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] 0,0,3
                Vector3 midPOS = new Vector3();
                
                midPOS.z = edgeDistanceZ * 0.6f;
                knotList.Add(new BezierKnot(midPOS));

                //example knot[3] 3,0,2.27
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.6f);
                sideMidPOS.z = (edgeDistanceZ * 0.454f);
                knotList.Add(new BezierKnot(sideMidPOS));
                
                //[4] 5,0,-5
                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.North) && directionList.Contains(ERoomTileCardinal.East) && directionList.Contains(ERoomTileCardinal.South))
            {
                //[0] -5,0,5
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //example knot[1] 1,0,4
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX * 0.2f);
                topMidPOS.z = (edgeDistanceZ * 0.8f);
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] 2.76,0,0
                Vector3 midPOS = new Vector3();
                midPOS.x = edgeDistanceX * 0.552f;
                knotList.Add(new BezierKnot(midPOS));

                //example knot[3] 1.8,0,-3
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.36f);
                sideMidPOS.z = -(edgeDistanceZ * 0.6f);
                knotList.Add(new BezierKnot(sideMidPOS));

                //[4] -5,0,-5
                Vector3 endPOS = new Vector3();
                endPOS.x = -edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.North) && directionList.Contains(ERoomTileCardinal.West) && directionList.Contains(ERoomTileCardinal.South))
            {
                //[0] 5,0,5
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //example knot[1] -2.2,0,3
                Vector3 topMidPOS = new Vector3();
                topMidPOS.z = (edgeDistanceZ * 0.6f);
                topMidPOS.x = -(edgeDistanceX * 0.44f);
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] -3,0,0
                Vector3 midPOS = new Vector3();

                midPOS.x = -edgeDistanceX * 0.6f;
                knotList.Add(new BezierKnot(midPOS));

                //example knot[3] -2.27,0,-3
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.z = -(edgeDistanceZ * 0.6f);
                sideMidPOS.x = -(edgeDistanceX * 0.454f);
                knotList.Add(new BezierKnot(sideMidPOS));

                //[4] 5,0,-5
                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.South) && directionList.Contains(ERoomTileCardinal.West) && directionList.Contains(ERoomTileCardinal.East))
            {
                //[0] -5,0,5
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //example knot[1] -3,0,-2.2
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.6f);
                topMidPOS.z = -(edgeDistanceZ * 0.44f);
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] 0,0,-3
                Vector3 midPOS = new Vector3();

                midPOS.z = -edgeDistanceZ * 0.6f;
                knotList.Add(new BezierKnot(midPOS));

                //example knot[3] 3,0,-2.27
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.6f);
                sideMidPOS.z = -(edgeDistanceZ * 0.454f);
                knotList.Add(new BezierKnot(sideMidPOS));

                //[4] 5,0,5
                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));

                CreateSpline(data, knotList, directionList);
            }

        }
        else if (directionList.Count == 2)//tiles with 2 boundaries
        {
            if (directionList.Contains(ERoomTileCardinal.North) && directionList.Contains(ERoomTileCardinal.East))
            {
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //example knot[1] x=-1.5,y=0,z=(random(3, 4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = zVal;
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] x=2.5 z=2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = (edgeDistanceX * 0.5f);
                midPOS.z = edgeDistanceZ * 0.5f;
                knotList.Add(new BezierKnot(midPOS));

                //example knot[3] x=(random(3, 4.5)),y=0,z=-1.5
                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = xVal;
                sideMidPOS.z = -(edgeDistanceZ * 0.3f);
                knotList.Add(new BezierKnot(sideMidPOS));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));
                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.South) && directionList.Contains(ERoomTileCardinal.East))
            {
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = -zVal;
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = (edgeDistanceX * 0.5f);
                midPOS.z = -(edgeDistanceZ * 0.5f);
                knotList.Add(new BezierKnot(midPOS));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = xVal;
                sideMidPOS.z = (edgeDistanceZ * 0.3f);
                knotList.Add(new BezierKnot(sideMidPOS));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));
                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.North) && directionList.Contains(ERoomTileCardinal.West))
            {
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));


                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = zVal;
                knotList.Add(new BezierKnot(topMidPOS));


                Vector3 midPOS = new Vector3();
                midPOS.x = -(edgeDistanceX * 0.5f);
                midPOS.z = edgeDistanceZ * 0.5f;
                knotList.Add(new BezierKnot(midPOS));


                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = -xVal;
                sideMidPOS.z = -(edgeDistanceZ * 0.3f);
                knotList.Add(new BezierKnot(sideMidPOS));

                Vector3 endPOS = new Vector3();
                endPOS.x = -edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));
                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.South) && directionList.Contains(ERoomTileCardinal.West))
            {
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));


                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = -zVal;
                knotList.Add(new BezierKnot(topMidPOS));

                Vector3 midPOS = new Vector3();
                midPOS.x = -(edgeDistanceX * 0.5f);
                midPOS.z = -(edgeDistanceZ * 0.5f);
                knotList.Add(new BezierKnot(midPOS));

                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = -xVal;
                sideMidPOS.z = (edgeDistanceZ * 0.3f);
                knotList.Add(new BezierKnot(sideMidPOS));

                Vector3 endPOS = new Vector3();
                endPOS.x = -edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.South) && directionList.Contains(ERoomTileCardinal.North))
            {
                //north spline
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.5f);
                topMidPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = 0;
                midPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(midPOS));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.5f);
                sideMidPOS.z = (edgeDistanceZ);
                knotList.Add(new BezierKnot(sideMidPOS));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));

                //spline2 south spline
                List<BezierKnot> knotList2 = new List<BezierKnot>();
                Vector3 startPOS2 = new Vector3();
                startPOS2.x = -edgeDistanceX;
                startPOS2.z = -edgeDistanceZ;
                knotList2.Add(new BezierKnot(startPOS2));

                Vector3 topMidPOS2 = new Vector3();
                topMidPOS2.x = -(edgeDistanceX * 0.5f);
                topMidPOS2.z = -edgeDistanceZ;
                knotList2.Add(new BezierKnot(topMidPOS2));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS2 = new Vector3();
                midPOS2.x = 0;
                midPOS2.z = -edgeDistanceZ;
                knotList2.Add(new BezierKnot(midPOS2));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS2 = new Vector3();
                sideMidPOS2.x = (edgeDistanceX * 0.5f);
                sideMidPOS2.z = -(edgeDistanceZ);
                knotList2.Add(new BezierKnot(sideMidPOS2));

                Vector3 endPOS2 = new Vector3();
                endPOS2.x = edgeDistanceX;
                endPOS2.z = -edgeDistanceZ;
                knotList2.Add(new BezierKnot(endPOS2));

                CreateSpline(data, knotList, knotList2, directionList);
            }
            else if (directionList.Contains(ERoomTileCardinal.East) && directionList.Contains(ERoomTileCardinal.West))
            {
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                knotList.Add(new BezierKnot(startPOS));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX);
                topMidPOS.z = -(edgeDistanceZ * 0.5f); ;
                knotList.Add(new BezierKnot(topMidPOS));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = edgeDistanceX;
                midPOS.z = 0;
                knotList.Add(new BezierKnot(midPOS));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX);
                sideMidPOS.z = (edgeDistanceZ * 0.5f);
                knotList.Add(new BezierKnot(sideMidPOS));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                knotList.Add(new BezierKnot(endPOS));

                //spline2 west spline 
                List<BezierKnot> knotList2 = new List<BezierKnot>();
                Vector3 startPOS2 = new Vector3();
                startPOS2.x = -edgeDistanceX;
                startPOS2.z = -edgeDistanceZ;
                knotList2.Add(new BezierKnot(startPOS2));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS2 = new Vector3();
                topMidPOS2.x = -(edgeDistanceX);
                topMidPOS2.z = -(edgeDistanceZ * 0.5f); ;
                knotList2.Add(new BezierKnot(topMidPOS2));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS2 = new Vector3();
                midPOS2.x = -edgeDistanceX;
                midPOS2.z = 0;
                knotList2.Add(new BezierKnot(midPOS2));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS2 = new Vector3();
                sideMidPOS2.x = -(edgeDistanceX);
                sideMidPOS2.z = (edgeDistanceZ * 0.5f);
                knotList2.Add(new BezierKnot(sideMidPOS2));

                Vector3 endPOS2 = new Vector3();
                endPOS2.x = -edgeDistanceX;
                endPOS2.z = edgeDistanceZ;
                knotList2.Add(new BezierKnot(endPOS2));
                CreateSpline(data, knotList, knotList2, directionList);
            }
        }
        else if (directionList.Count == 1)//tiles with 1 boundary
        {
            switch (directionList[0])
            {
                case ERoomTileCardinal.North:
                    {
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = edgeDistanceZ;
                        knotList.Add(new BezierKnot(startPOS));

                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = -(edgeDistanceX * 0.5f);
                        topMidPOS.z = edgeDistanceZ;
                        knotList.Add(new BezierKnot(topMidPOS));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = 0;
                        midPOS.z = edgeDistanceZ;
                        knotList.Add(new BezierKnot(midPOS));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = (edgeDistanceX * 0.5f);
                        sideMidPOS.z = (edgeDistanceZ);
                        knotList.Add(new BezierKnot(sideMidPOS));

                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        knotList.Add(new BezierKnot(endPOS));
                        CreateSpline(data, knotList, directionList);
                    }

                    break;
                case ERoomTileCardinal.South:
                    {
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        knotList.Add(new BezierKnot(startPOS));
                        //if we don't want a straight line
                        {

                            //{
                            //    //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                            //    Vector3 topMidPOS = new Vector3();
                            //    topMidPOS.x = -(edgeDistanceX * 0.5f);

                            //    if (Random.Range(0, 2) == 0)
                            //    {
                            //        topMidPOS.z = -(edgeDistanceZ * 0.494f);
                            //    }
                            //    else
                            //    {
                            //        topMidPOS.z = -(edgeDistanceZ * 0.76f);
                            //    }
                            //    knotList.Add(new BezierKnot(topMidPOS));

                            //    //knot[2] x=2.5 z=-2.5
                            //    Vector3 midPOS = new Vector3();
                            //    midPOS.x = 0;
                            //    midPOS.z = -(edgeDistanceZ * 0.5f);
                            //    knotList.Add(new BezierKnot(midPOS));

                            //    //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                            //    Vector3 sideMidPOS = new Vector3();
                            //    sideMidPOS.x = (edgeDistanceX * 0.5f);
                            //    if (Random.Range(0, 2) == 0)
                            //    {
                            //        sideMidPOS.z = -(edgeDistanceZ * 0.92f);
                            //    }
                            //    else
                            //    {
                            //        sideMidPOS.z = -(edgeDistanceZ * 0.564f);
                            //    }
                            //    knotList.Add(new BezierKnot(sideMidPOS));
                            //}

                        }


                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = -(edgeDistanceX * 0.5f);
                        topMidPOS.z = -edgeDistanceZ;
                        knotList.Add(new BezierKnot(topMidPOS));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = 0;
                        midPOS.z = -edgeDistanceZ;
                        knotList.Add(new BezierKnot(midPOS));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = (edgeDistanceX * 0.5f);
                        sideMidPOS.z = -(edgeDistanceZ);
                        knotList.Add(new BezierKnot(sideMidPOS));



                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = -edgeDistanceZ;
                        knotList.Add(new BezierKnot(endPOS));
                        CreateSpline(data, knotList, directionList);
                    }
                    break;
                case ERoomTileCardinal.East:
                    {
                        Vector3 startPOS = new Vector3();
                        startPOS.x = edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        knotList.Add(new BezierKnot(startPOS));

                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = (edgeDistanceX);
                        topMidPOS.z = -(edgeDistanceZ * 0.5f); ;
                        knotList.Add(new BezierKnot(topMidPOS));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = edgeDistanceX;
                        midPOS.z = 0;
                        knotList.Add(new BezierKnot(midPOS));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = (edgeDistanceX);
                        sideMidPOS.z = (edgeDistanceZ * 0.5f);
                        knotList.Add(new BezierKnot(sideMidPOS));

                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        knotList.Add(new BezierKnot(endPOS));
                        CreateSpline(data, knotList, directionList);
                    }
                    break;
                case ERoomTileCardinal.West:
                    {
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        knotList.Add(new BezierKnot(startPOS));

                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = -(edgeDistanceX);
                        topMidPOS.z = -(edgeDistanceZ * 0.5f); ;
                        knotList.Add(new BezierKnot(topMidPOS));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = -edgeDistanceX;
                        midPOS.z = 0;
                        knotList.Add(new BezierKnot(midPOS));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = -(edgeDistanceX);
                        sideMidPOS.z = (edgeDistanceZ * 0.5f);
                        knotList.Add(new BezierKnot(sideMidPOS));

                        Vector3 endPOS = new Vector3();
                        endPOS.x = -edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        knotList.Add(new BezierKnot(endPOS));
                        CreateSpline(data, knotList, directionList);
                    }
                    break;
                case ERoomTileCardinal.MAX:
                    break;
                default:
                    break;
            }
        }
    }
    void CreateSpline(SRoomTileBoundaryData data,List<BezierKnot> knotList,List<ERoomTileCardinal> directionList)
    {
        SplineContainer container;
        container = data.tile.GetComponent<SplineContainer>();
        Spline spline = container.Spline;
        for (int i = 0; i < knotList.Count(); i++)
        {
            spline.SetKnot(i, knotList[i]);
        }

        spline.SetTangentMode(new SplineRange(0, spline.Count), TangentMode.AutoSmooth);
  
        SBoundarySplines boundSpline = new SBoundarySplines();
        boundSpline.boundarySplineContainer = container;
        boundSpline.boundaryData = boundaryDataList;
        foreach (var direction in directionList)
        {
            data.roomTileBoundaryDictionary[direction] = boundSpline;
        }
    }
    void CreateSpline(SRoomTileBoundaryData data, List<BezierKnot> knotListForSpline1, List<BezierKnot> knotListForSpline2, List<ERoomTileCardinal> directionList)
    {
        SplineContainer container;
        container = data.tile.GetComponent<SplineContainer>();

        Spline spline1 = container.Spline;
        for (int i = 0; i < knotListForSpline1.Count(); i++)
        {
            spline1.SetKnot(i, knotListForSpline1[i]);
        }
        spline1.SetTangentMode(new SplineRange(0, spline1.Count), TangentMode.AutoSmooth);
        
        Spline spline2 = container.AddSpline();
        for (int i = 0; i < knotListForSpline2.Count(); i++)
        {
            spline2.Add(knotListForSpline2[i]);
            
        }
        spline2.SetTangentMode(new SplineRange(0, spline2.Count), TangentMode.AutoSmooth);

        SBoundarySplines boundSpline = new SBoundarySplines();
        boundSpline.boundarySplineContainer = container;
        boundSpline.boundaryData = boundaryDataList;
        foreach (var direction in directionList)
        {
            data.roomTileBoundaryDictionary[direction] = boundSpline;
        }
    }
    void CreateSpline(SRoomTileBoundaryData data, ERoomTileCardinal direction, Vector3 startPOS, Vector3 endPOS)
    {
        SplineContainer container;
        container = data.tile.GetComponent<SplineContainer>();
        //Spline spline = container.AddSpline();
        Spline spline = container.Spline;
        //spline.Add(new BezierKnot(startPOS));

        //spline.Add(new BezierKnot(endPOS));
        var firstKnot = spline[0];
        firstKnot.Position = startPOS;
        spline.SetKnot(0, firstKnot);
        var lastKnot = spline[spline.Count - 1];
        lastKnot.Position = endPOS;
        spline.SetKnot(spline.Count - 1, lastKnot);
        var knotList = new SplineRange(0, spline.Count);
        spline.SetTangentMode(knotList, TangentMode.AutoSmooth);

        SBoundarySplines boundSpline = new SBoundarySplines();
        boundSpline.boundarySplineContainer = container;
        boundSpline.boundaryData = boundaryDataList;
        data.roomTileBoundaryDictionary[direction] = boundSpline;
    }
    void NewGenerateBoundary(SRoomTileBoundaryData tile)
    {
        SBoundaryData mainBoundary = new SBoundaryData();
        foreach (var direction in tile.roomTileBoundaryDictionary.Keys)
        {
            SBoundarySplines boundarySplinesData = tile.roomTileBoundaryDictionary[direction];
            mainBoundary = new SBoundaryData();
            int mainBourdayIndex = 0;

            //logic to pick a main boundary
            {
                if (mainBoundary.mainBoundaryPrefab == null || !ForceMatchingMainBoundary)
                {
                    int totalMainboundaryWeights = 0;
                    Dictionary<SBoundaryData, int> boundaryWeight = new Dictionary<SBoundaryData, int>();
                    foreach (var boudndary in boundarySplinesData.boundaryData)
                    {
                        totalMainboundaryWeights += boudndary.mainBoundaryProbabilityWeight;
                        boundaryWeight.Add(boudndary, totalMainboundaryWeights);
                    }
                    int result = Random.Range(0, totalMainboundaryWeights);
                    foreach (var boudndary in boundaryWeight)
                    {
                        if (result <= boudndary.Value)
                        {
                            mainBoundary = boudndary.Key;
                            break;
                        }
                        mainBourdayIndex++;
                    }
                }
                else //force boundarys to have the same main prefab
                {
                    //check if angled spline
                    //if (boundarySplinesData.boundarySplineContainer.Spline[1].Position.x != 0 && boundarySplinesData.boundarySplineContainer.Spline[1].Position.z != 0)
                    //{
                    //    mainBoundary = boundarySplinesData.boundaryData[mainBourdayIndex];//TODO this assumes the same order as the other boundary, fence[0], wall[1] etc... find a better way in the future
                    //}
                    //else
                    {
                        foreach (var boudndary in boundarySplinesData.boundaryData)
                        {
                            if (boudndary.mainBoundaryPrefab == mainBoundary.mainBoundaryPrefab)
                            {
                                mainBoundary = boudndary;
                                break;
                            }
                        }
                    }

                }
                

            }
            //Put the fence
            {
                SplineInstantiate splineInstantiateComponent = tile.tile.GetComponent<SplineInstantiate>();

                splineInstantiateComponent.itemsToInstantiate = new SplineInstantiate.InstantiableItem[]
                {
                    new SplineInstantiate.InstantiableItem { Prefab = mainBoundary.mainBoundaryPrefab }
                };
                // Set spacing method to SpacingDistance
                Vector3 mainBoundaryPrefabSize = CalculatePrefabSize(mainBoundary.mainBoundaryPrefab);

                splineInstantiateComponent.InstantiateMethod = (SplineInstantiate.Method)2;
                float spacing = MathF.Floor(mainBoundaryPrefabSize.x);
                if (spacing <= 0)
                {
                    spacing = 1;
                }
                splineInstantiateComponent.MinSpacing = spacing;
            }
        }

    }
    void GenerateBoundary(SRoomTileBoundaryData tile)
    {
        SBoundaryData mainBoundary = new SBoundaryData();
        Quaternion boundaryROT = Quaternion.identity;
        int splineIndex = 0;
        foreach (var direction in tile.roomTileBoundaryDictionary.Keys)
        {
            switch (direction)
            {
                case ERoomTileCardinal.North:
                    boundaryROT = Quaternion.Euler(0, 0, 0);
                    break;
                case ERoomTileCardinal.South:
                    boundaryROT = Quaternion.Euler(0, 0, 0);
                    break;
                case ERoomTileCardinal.East:
                    boundaryROT = Quaternion.Euler(0, -90, 0);
                    break;
                case ERoomTileCardinal.West:
                    boundaryROT = Quaternion.Euler(0, -90, 0);
                    break;
                case ERoomTileCardinal.MAX:
                    break;
                default:
                    break;
            }
            SBoundarySplines boundarySplinesData = tile.roomTileBoundaryDictionary[direction];
            mainBoundary = new SBoundaryData();
            int mainBourdayIndex = 0;
            var spline = boundarySplinesData.boundarySplineContainer.Splines[splineIndex];
            float splineLength = SplineUtility.CalculateLength(spline, boundarySplinesData.boundarySplineContainer.transform.localToWorldMatrix);
            
            //logic to pick a main boundary
            {
                if (mainBoundary.mainBoundaryPrefab == null || !ForceMatchingMainBoundary)
                {
                    int totalMainboundaryWeights = 0;
                    Dictionary<SBoundaryData, int> boundaryWeight = new Dictionary<SBoundaryData, int>();
                    foreach (var boudndary in boundarySplinesData.boundaryData)
                    {
                        totalMainboundaryWeights += boudndary.mainBoundaryProbabilityWeight;
                        boundaryWeight.Add(boudndary, totalMainboundaryWeights);
                    }
                    int result = Random.Range(0, totalMainboundaryWeights);
                    foreach (var boudndary in boundaryWeight)
                    {
                        if (result <= boudndary.Value)
                        {
                            mainBoundary = boudndary.Key;
                            break;
                        }
                        mainBourdayIndex++;
                    }
                }
                else //force boundarys to have the same main prefab
                {
                    //check if angled spline
                    if (boundarySplinesData.boundarySplineContainer.Spline[1].Position.x != 0 && boundarySplinesData.boundarySplineContainer.Spline[1].Position.z != 0)
                    {
                        mainBoundary = boundarySplinesData.boundaryData[mainBourdayIndex];//TODO this assumes the same order as the other boundary, fence[0], wall[1] etc... find a better way in the future
                    }
                    else
                    {
                        foreach (var boudndary in boundarySplinesData.boundaryData)
                        {
                            if (boudndary.mainBoundaryPrefab == mainBoundary.mainBoundaryPrefab)
                            {
                                mainBoundary = boudndary;
                                break;
                            }
                        }
                    }

                }
            }
            //spawn boundary logic
            {
                Vector3 mainBoundaryPrefabSize = CalculatePrefabSize(mainBoundary.mainBoundaryPrefab);
                float forLoopFailSafe = 0;
                //loop along the spline
                for (float z = 0; z < splineLength;)
                {
                    forLoopFailSafe = z;
                    if (Random.Range(0, 100) >= mainBoundary.interruptProbabilityWeight || mainBoundary.interruptPrefab.Count <= 0)
                    {
                        //normal Boundary 
                        if (z + mainBoundaryPrefabSize.x > (splineLength + 0.5))
                        {
                            break;
                        }

                        float evalPOS = z / splineLength;
                        Vector3 pos = boundarySplinesData.boundarySplineContainer.EvaluatePosition(splineIndex,evalPOS);
                        z += mainBoundaryPrefabSize.x;

                        //Quaternion newRot = boundarySplinesData.boundarySplineContainer.Spline[0].Rotation;
                        //float yRot = newRot.eulerAngles.y;
                        //if (yRot != 0) //used for corner Tiles
                        //{
                        //    Spline spline = boundarySplinesData.boundarySplineContainer.Spline;

                        //    newRot = Quaternion.Euler(0, -90, 0);

                        //    if (yRot > 300)
                        //    {
                        //        newRot = Quaternion.Euler(0, 0, 0);
                        //    }

                        //    placedObjectList.Add(Instantiate(mainBoundary.mainBoundaryPrefab, pos, newRot, transform));

                        //}
                        //else
                        {

                            GameObject boundary = Instantiate(mainBoundary.mainBoundaryPrefab, pos, boundaryROT, transform);
                            boundary.transform.SetParent(tile.tile.transform);
                            placedObjectList.Add(boundary);
                        }

                        Vector3 newScale = new Vector3
                            (
                                (1 / transform.localScale.x) * placedObjectList[^1].transform.localScale.x,
                                (1 / transform.localScale.y) * placedObjectList[^1].transform.localScale.y,
                                (1 / transform.localScale.z) * placedObjectList[^1].transform.localScale.z
                            );
                        placedObjectList[^1].transform.localScale = newScale;
                    }
                    else
                    {
                        //interrupt Boundary
                        GameObject interuptPrefab = mainBoundary.interruptPrefab[Random.Range(0, mainBoundary.interruptPrefab.Count)];
                        Vector3 interruptBoundaryPrefabSize = CalculatePrefabSize(interuptPrefab);
                        if (z + interruptBoundaryPrefabSize.x > (splineLength + 0.5))
                        {
                            break;
                        }
                        float evalPOS = z / splineLength;
                        Vector3 pos = boundarySplinesData.boundarySplineContainer.EvaluatePosition(splineIndex,evalPOS);
                        z += interruptBoundaryPrefabSize.x;
                        //Quaternion newRot = boundarySplinesData.boundarySplineContainer.Spline[0].Rotation;
                        //float yRot = newRot.eulerAngles.y;
                        //if (yRot != 0) //used for corner Tiles
                        //{
                        //    newRot = Quaternion.Euler(0, -90, 0);
                        //    placedObjectList.Add(Instantiate(interuptPrefab, pos, newRot, transform));
                        //}
                        //else
                        {
                            GameObject boundary = Instantiate(interuptPrefab, pos, boundaryROT, transform);
                            boundary.transform.SetParent(tile.tile.transform);
                            placedObjectList.Add(boundary);
                        }
                        Vector3 newScale = new Vector3
                            (
                                (1 / transform.localScale.x) * placedObjectList[^1].transform.localScale.x,
                                (1 / transform.localScale.y) * placedObjectList[^1].transform.localScale.y,
                                (1 / transform.localScale.z) * placedObjectList[^1].transform.localScale.z
                            );
                        placedObjectList[^1].transform.localScale = newScale;
                    }

                    if (forLoopFailSafe == z)//infinite loop prevention
                    {
                        break;
                    }
                }
            }
            splineIndex++;
        }
    }
    void CreateEnviromentBox(SRoomTileBoundaryData tile)
    {
        Vector3 tileSize = CalculatePrefabSize(tile.tile);
        float edgeDistanceZ = ((tileSize.z * 0.18f));
        float edgeDistanceX = ((tileSize.x * 0.18f));
        foreach (var direction in tile.roomTileBoundaryDictionary.Keys)
        {
            
            Vector3 newSize = new Vector3(2, 2, 2);
            Vector3 newCenter = new Vector3();
            
            switch (direction)
            {
                case ERoomTileCardinal.North:
                    
                    newCenter.z = edgeDistanceZ;
                    newSize.x = (tileSize.x * 0.5f);
                    break;
                case ERoomTileCardinal.South:
                    newCenter.z = -(edgeDistanceZ);
                    newSize.x = (tileSize.x * 0.5f);
                    break;
                case ERoomTileCardinal.East:
                    newCenter.x = (edgeDistanceX);
                    newSize.z = (tileSize.z * 0.5f);
                    break;
                case ERoomTileCardinal.West:
                    newCenter.x = -(edgeDistanceX);
                    newSize.z = (tileSize.z * 0.5f);
                    break;
                case ERoomTileCardinal.MAX:
                    break;
                default:
                    break;
            }
            BoxCollider enviromentBox = tile.tile.AddComponent<BoxCollider>();
            enviromentBox.isTrigger = true;
            enviromentBox.size = newSize;
            enviromentBox.center = newCenter;
        }
            
    }
    void GenerateEnviroment(SRoomTileBoundaryData tile)
    {

        //use box colliders to create an area to spawn the enviroment assests
        BoxCollider[] boxList = tile.tile.GetComponents<BoxCollider>();
        foreach (var box in boxList)
        {
            Vector3 minPOS = box.center - box.size * 0.5f;
            Vector3 maxPOS = box.center + box.size * 0.5f;
            SEnviromentArea envArea = new SEnviromentArea();

            envArea.bottomFrontLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, minPOS.z));
            envArea.bottomFrontRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, minPOS.z));
            envArea.bottomBackLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, maxPOS.z));
            envArea.bottomBackRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, maxPOS.z));

            envAreaList.Add(envArea);
        }
        if (enviromentDataList.Count <= 0)
            return;

        foreach (var envData in enviromentDataList)
        {
            GameObject enviromentPrefab = envData.enviromentPrefab;
            int numbToSpawn = Random.Range(envData.minSpawnNumber, envData.maxSpawnNumber + 1);
            bool positionIsValid = false;
            int maxAttempts = 25;
            for (int i = 0; i < numbToSpawn; i++)
            {
                float xPOS = 0, ZPOS = 0;
                Vector3 worldPos;
                int attempts = 0;

                //loop until it finds a valid place using distanceBetweenObjects or the max attempts reached
                do
                {
                    int pickedList = Random.Range(0, envAreaList.Count);
                    if (envAreaList.Count > 0)
                    {
                        xPOS = Random.Range(envAreaList[pickedList].bottomFrontLeftCorner.x, envAreaList[pickedList].bottomBackRightCorner.x);
                        ZPOS = Random.Range(envAreaList[pickedList].bottomFrontLeftCorner.z, envAreaList[pickedList].bottomBackRightCorner.z);
                    }
                    else
                    {
                        xPOS = Random.Range(0, transform.position.x);
                        ZPOS = Random.Range(0, transform.position.z);
                    }
                    worldPos = new Vector3(xPOS, transform.position.y, ZPOS);
                    positionIsValid = CheckDistanceBetweenObjects(worldPos);
                    if (positionIsValid)
                        positionIsValid = CheckDistanceBetweenObjectAndBoundaries(tile, worldPos);
                    attempts++;
                } while (!positionIsValid && attempts < maxAttempts);

                placedObjectList.Add(Instantiate(enviromentPrefab, worldPos, Quaternion.identity, transform));
                placedObjectList[^1].transform.localScale = Vector3.one * Random.Range(envData.minScale, envData.maxScale);
                placedObjectList[^1].transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);

                //newScale because LevelGenerator is forcing a scale value, this will rescale the object
                Vector3 newScale = new Vector3
                            (
                                (1 / transform.localScale.x) * placedObjectList[^1].transform.localScale.x,
                                (1 / transform.localScale.y) * placedObjectList[^1].transform.localScale.y,
                                (1 / transform.localScale.z) * placedObjectList[^1].transform.localScale.z
                            );
                placedObjectList[^1].transform.localScale = newScale;
            }
        }
    }
    bool CheckDistanceBetweenObjects(Vector3 objectToCheckPOS)
    {
        bool validPOS = true;
        foreach (var obj in placedObjectList)
        {
            if (Vector3.Distance(objectToCheckPOS, obj.transform.position) < distanceBetweenObjects)
            {
                validPOS = false;
                break;
            }
        }
        return validPOS;
    }
    bool CheckDistanceBetweenObjectAndBoundaries(SRoomTileBoundaryData tile, Vector3 objectToCheckPOS)
    {
        //check every spline on tile for room to spawn object
        foreach (var direction in tile.roomTileBoundaryDictionary.Keys)
        {
            SBoundarySplines boundarySplinesData = tile.roomTileBoundaryDictionary[direction];

            for (int i = 0; i < boundarySplinesData.boundarySplineContainer.Splines.Count; i++)
            {
                for (float posToCheck = 0; posToCheck < 1; posToCheck += 0.01f)
                {
                    float3 tangent;
                    float3 up;
                    float3 position;
                    boundarySplinesData.boundarySplineContainer.Evaluate(posToCheck,out position,out tangent, out up);
                    if (Vector3.Distance(objectToCheckPOS, position) < distanceBetweenObjects)
                    {
                        return false;
                    }
                }
            }
        }
        return true;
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
