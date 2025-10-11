using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Splines;
using Random = UnityEngine.Random;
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
public struct SRoomTileBoundaryData
{
    public GameObject tile;
    public Dictionary<ERoomTileCardinal, SBoundarySplines> roomTileBoundaryDictionary;
}
public class RoomTileGenerator : MonoBehaviour
{

    List<List<SRoomTileBoundaryData>> roomTilesDataList = new List<List<SRoomTileBoundaryData>>();
    List<List<Plane>> roomTiles2DList = new List<List<Plane>>();
    [SerializeField] public GameObject roomPlanePrefab;
    [Header("Enviroment Settings")]
    [SerializeField] public List<SRoomTileData>roomDataList = new List<SRoomTileData>();
    List<GameObject> placedObjectList = new List<GameObject>();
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
        
        GenerateRoomTile(startingPOS);
        foreach (var tile in roomTilesDataList)
        {
            foreach (var roomTileBoundaryData in tile)
            {
                GenerateBoundary(roomTileBoundaryData);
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
        Vector3 startingPOS = new Vector3(0, 0, 0);
        //TODO for testing **REMOVE****************************//
        roomTilesDataList.Add(new List<SRoomTileBoundaryData>());
        roomTilesDataList.Add(new List<SRoomTileBoundaryData>());
        roomTilesDataList.Add(new List<SRoomTileBoundaryData>());

        SRoomTileBoundaryData temp = new SRoomTileBoundaryData();
        temp.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        temp.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        temp.roomTileBoundaryDictionary.Add(ERoomTileCardinal.West, new SBoundarySplines());
        roomTilesDataList[0].Add(temp);

        SRoomTileBoundaryData temp2 = new SRoomTileBoundaryData();
        //temp2.roomTileBoundaryData = new List<ERoomTileCardinal>();
        //temp2.boundarySplinesList = new List<SBoundarySplines>();
        temp2.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        temp2.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        temp2.roomTileBoundaryDictionary.Add(ERoomTileCardinal.South, new SBoundarySplines());
        temp2.roomTileBoundaryDictionary.Add(ERoomTileCardinal.East, new SBoundarySplines());
        //temp2.roomTileBoundaryData.Add(ERoomTileCardinal.South);
        //temp2.roomTileBoundaryData.Add(ERoomTileCardinal.East);
        roomTilesDataList[0].Add(temp2);

        SRoomTileBoundaryData temp3 = new SRoomTileBoundaryData();
        //temp3.roomTileBoundaryData = new List<ERoomTileCardinal>();
        //temp3.boundarySplinesList = new List<SBoundarySplines>();
        temp3.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        temp3.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        temp3.roomTileBoundaryDictionary.Add(ERoomTileCardinal.West, new SBoundarySplines());
        temp3.roomTileBoundaryDictionary.Add(ERoomTileCardinal.North, new SBoundarySplines());
        //temp3.roomTileBoundaryData.Add(ERoomTileCardinal.North);
        //temp3.roomTileBoundaryData.Add(ERoomTileCardinal.West);
        roomTilesDataList[1].Add(temp3);

        SRoomTileBoundaryData temp4 = new SRoomTileBoundaryData();
        //temp4.roomTileBoundaryData = new List<ERoomTileCardinal>();
        //temp4.boundarySplinesList = new List<SBoundarySplines>();
        temp4.roomTileBoundaryDictionary = new Dictionary<ERoomTileCardinal, SBoundarySplines>();
        temp4.tile = Instantiate(roomPlanePrefab, startingPOS, Quaternion.identity);
        temp4.roomTileBoundaryDictionary.Add(ERoomTileCardinal.East, new SBoundarySplines());
        //temp4.roomTileBoundaryData.Add(ERoomTileCardinal.East);
        roomTilesDataList[1].Add(temp4);
        //***************************************************//
        Init(EBiome.Forest, startingPOS, roomTilesDataList);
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
    void CreateBoundarySpline(SRoomTileBoundaryData data, Vector3 size/*Dictionary<ERoomTileCardinal, ERoomTileBoundaryTypes> data,Vector3 centerPOS, Vector3 size*/)
    {
        float edgeDistanceX = ((size.x * 0.25f));
        float edgeDistanceZ = ((size.z * 0.25f));

        float smallEdgeDistanceX = ((edgeDistanceX * 0.9f));
        float smallEdgeDistanceZ = ((edgeDistanceZ * 0.9f));
        List<ERoomTileCardinal> directionList = data.roomTileBoundaryDictionary.Keys.ToList();
        foreach (var direction in directionList)
        {
            switch (direction)
            {
                case ERoomTileCardinal.North:
                    { 
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = edgeDistanceZ;
                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        CreateSpline(data, ERoomTileCardinal.North, startPOS, endPOS);
                    }
                    break;
                case ERoomTileCardinal.South:
                    {
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = -edgeDistanceZ;
                        CreateSpline(data, ERoomTileCardinal.South, startPOS, endPOS);
                    }                    
                    break;
                case ERoomTileCardinal.East:
                    {
                        Vector3 startPOS = new Vector3();
                        startPOS.x = edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        CreateSpline(data, ERoomTileCardinal.East, startPOS, endPOS);
                    }
                    break;
                case ERoomTileCardinal.West:
                    {
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        Vector3 endPOS = new Vector3();
                        endPOS.x = -edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        CreateSpline(data, ERoomTileCardinal.West,startPOS, endPOS);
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

    void CreateSpline(SRoomTileBoundaryData data, ERoomTileCardinal direction, Vector3 startPOS,Vector3 endPOS)
    {
        SplineContainer container;
        container = data.tile.GetComponent<SplineContainer>();
        Spline spline = container.AddSpline();
        spline.Add(new BezierKnot(startPOS));
        spline.Add(new BezierKnot(endPOS));
        SBoundarySplines boundSpline = new SBoundarySplines();
        boundSpline.boundarySplineContainer = container;
        boundSpline.boundaryData = boundaryDataList;
        data.roomTileBoundaryDictionary[direction] = boundSpline;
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
                case ERoomTileCardinal.None:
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
