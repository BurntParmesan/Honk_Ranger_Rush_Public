using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using static Unity.Collections.AllocatorManager;

// File Created: 25/09/22
// Author: Filipe Botelho
// This file will generate level blocks and fill them with eviroment assets.
//
// Ver. 0.01
// 25/09/22: Filipe B
// + set size of block
// + randomly set rocks on level block
//
// Ver. 0.02
// 25/09/23: Filipe B
// + created an area for where the enviroment will generate
// + created easy biome switch for diffrent assests and textures
//
// Ver. 0.03
// 25/09/25: Filipe B
// ~ Changed terrain to plane because of rotation problems
// + Added Rocks
// + Added a check between objects to not overlap
//
// Ver. 0.04
// 25/09/27: Filipe B
// + added Boundary generation
//
// Ver. 0.05
// 25/09/27: Filipe B
// + BoundaryData will hold all the boundary info 
// + probability added for what type of boundary spawns and what interrupts  the boundary
// + currently working fence and broken fance
// + fixed distance calculation between boundary assests
//
// Ver. 0.06
// 25/09/29: Filipe B
// ~ Code cleanup 
// + bool ForceMatchingMainBoundary to have the boundaries match if needed
// + added some logic for angled splines
//
// Ver. 0.07
// 25/09/30: Filipe B
// ~ gave end boundaries to have more leway to place the assest
//
// Ver. 0.08: 02/10/2025: Samuel Hogan
// + changed file name from "PlaneLevelBlockGenerator" to "PlaneLevelTileGenerator"
// + replaced all instances of "block" with "tile"
//
// Ver. 0.09
// 25/10/03: Filipe B
// ~ bugfix for 0 interrupt prefabs
//
// Ver. 0.1
// 25/10/09: Filipe B
// + added SO data for tile generation
//

//TODO generate path textures
//TODO switch between biomes textures and assests
[System.Serializable]
public struct STileData
{
    [SerializeField] public EBiome biome;
    [SerializeField] public PlaneLevelTileScriptableObject tileScriptableObject;
}
[System.Serializable]
public struct SEnviromentData
{
    [SerializeField] public GameObject enviromentPrefab;
    [Range(0, 10)]
    [SerializeField] public int minSpawnNumber;
    [Range(0, 10)]
    [SerializeField] public int maxSpawnNumber;
    [Range(1, 10)]
    [SerializeField] public float minScale;
    [Range(1, 10)]
    [SerializeField] public float maxScale;
}
[System.Serializable]
public struct SBoundaryData
{
    [SerializeField] public GameObject mainBoundaryPrefab;
    [Range(0, 100)]
    [SerializeField] public int mainBoundaryProbabilityWeight;
    [Range(0, 100)]
    [SerializeField] public int interruptProbabilityWeight;
    [SerializeField] public List<GameObject> interruptPrefab;
}
[System.Serializable]
public struct SBoundarySplines
{
    [SerializeField] public SplineContainer boundarySplineContainer;
    [SerializeField] public List<SBoundaryData> boundaryData;
}
public struct SEnviromentArea
{ 
    public Vector3 bottomFrontLeftCorner { get; set; }
    public Vector3 bottomFrontRightCorner { get; set; }
    public Vector3 bottomBackLeftCorner { get; set; }
    public Vector3 bottomBackRightCorner { get; set; }
}


public class PlaneLevelTileGenerator : MonoBehaviour
{
    [Header("Biome Settings")]
    EBiome currentBiome = EBiome.Forest;
    [Range(0, 10)]
    [SerializeField] float distanceBetweenObjects = 1f;

    [Header("Enviroment Settings")]
    [SerializeField] public List<STileData> tileDataList = new List<STileData>();
    List<SEnviromentData> enviromentDataList = new List<SEnviromentData>();
    List<SEnviromentArea> envAreaList;
    SEnviromentArea envArea;

    [Header("Boundary Settings")]
    [SerializeField] bool ForceMatchingMainBoundary = false;
    List<SBoundarySplines> boundarySplinesList = new List<SBoundarySplines>();

    int terrainPathIndex;
    int terrainEnviromentIndex;
    List<GameObject> placedObjectList;
    PlaneLevelTileScriptableObject SelectLevelTileScriptableObject(EBiome biome)
    {
        PlaneLevelTileScriptableObject returnData = new PlaneLevelTileScriptableObject();
        foreach (var data in tileDataList)
        {
            if (data.biome == biome)
            {
                returnData = data.tileScriptableObject;
                break;
            }
        }
        return returnData;
    }
    public bool GenerateLevelTile(EBiome biome)
    {
        currentBiome = biome;
        //SwitchBiome(currentBiome);
        InitilizeTerrain(biome);
        
        GeneratePath();
        GenerateBoundary();
        GenerateEnviroment();
        ChangeTerrainTexture();
        return true;
    }
    //public void SwitchBiome(EBiome biome)
    //{
    //    currentBiome = biome;
    //    switch (biome)
    //    {
    //        case EBiome.Forest:
    //            terrainPathIndex = 1;
    //            terrainEnviromentIndex = 0;
    //            break;
    //        case EBiome.Tundra:
    //            terrainPathIndex = 3;
    //            terrainEnviromentIndex = 2;
    //            break;
    //        case EBiome.StJohn:
    //            break;
    //        case EBiome.MAX:
    //            break;
    //    }
    //}

    void InitilizeTerrain(EBiome biome)
    {

        PlaneLevelTileScriptableObject data = SelectLevelTileScriptableObject(biome);
        if (data == null)
        {
            Debug.Log("PlaneLevelTileGenerator did not find PlaneLevelTileScriptableObject");
            return;
        }

        enviromentDataList = data.enviromentData;

        SplineContainer[] splineCont = this.GetComponentsInChildren<SplineContainer>();
        foreach (var spline in splineCont)
        {
            SBoundarySplines boundSpline = new SBoundarySplines();
            boundSpline.boundarySplineContainer = spline;
            boundSpline.boundaryData = data.boundaryData;
            boundarySplinesList.Add(boundSpline);
        }
        envAreaList = new List<SEnviromentArea>();
        placedObjectList = new List<GameObject>();
        //use box colliders to create an area to spawn the enviroment assests
        BoxCollider[] boxList = GetComponents<BoxCollider>();
        foreach (var box in boxList)
        {
            Vector3 minPOS = box.center - box.size * 0.5f;
            Vector3 maxPOS = box.center + box.size * 0.5f;

            envArea.bottomFrontLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, minPOS.z));
            envArea.bottomFrontRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, minPOS.z));
            envArea.bottomBackLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, maxPOS.z));
            envArea.bottomBackRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, maxPOS.z));
            
            envAreaList.Add(envArea);
        }
    }
    void GenerateEnviroment()
    {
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
                        xPOS = Random.Range(0,transform.position.x);
                        ZPOS = Random.Range(0,transform.position.z);
                    }
                    worldPos = new Vector3(xPOS, transform.position.y, ZPOS);
                    positionIsValid = CheckDistanceBetween(worldPos);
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

    void GeneratePath()
    {
        //TODO
    }

    void GenerateBoundary()
    {
        if (boundarySplinesList.Count<=0)
            return;
        SBoundaryData mainBoundary = new SBoundaryData();
        int mainBourdayIndex = 0;
        foreach (var boundarySplinesData in boundarySplinesList)
        {
            float splineLength = boundarySplinesData.boundarySplineContainer.CalculateLength();
            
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
                    if (boundarySplinesData.boundarySplineContainer.Spline[1].Position.x != 0 && boundarySplinesData.boundarySplineContainer.Spline[1].Position.z !=0)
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
                for (float z = 0; z < splineLength; )
                {
                    forLoopFailSafe = z;
                    if (Random.Range(0, 100) >= mainBoundary.interruptProbabilityWeight || mainBoundary.interruptPrefab.Count <=0)
                    {
                        //normal Boundary 
                        if (z + mainBoundaryPrefabSize.x > (splineLength+0.5))
                        {
                            break;
                        }

                        float evalPOS = z / splineLength;
                        Vector3 pos = boundarySplinesData.boundarySplineContainer.EvaluatePosition(evalPOS);
                        z += mainBoundaryPrefabSize.x;
                        
                        Quaternion newRot = boundarySplinesData.boundarySplineContainer.Spline[0].Rotation;
                        float yRot = newRot.eulerAngles.y;
                        if (yRot != 0) //used for corner Tiles
                        {
                            Spline spline = boundarySplinesData.boundarySplineContainer.Spline;

                            newRot = Quaternion.Euler(0, -90, 0);
                            
                            if(yRot>300)
                            {
                                newRot = Quaternion.Euler(0, 0, 0);
                            }

                            placedObjectList.Add(Instantiate(mainBoundary.mainBoundaryPrefab, pos, newRot, transform));
                        }
                        else
                        {
                            placedObjectList.Add(Instantiate(mainBoundary.mainBoundaryPrefab, pos, Quaternion.Euler(0, 0, 0), transform));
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
                        Vector3 pos = boundarySplinesData.boundarySplineContainer.EvaluatePosition(evalPOS);
                        z += interruptBoundaryPrefabSize.x;
                        Quaternion newRot = boundarySplinesData.boundarySplineContainer.Spline[0].Rotation;
                        float yRot = newRot.eulerAngles.y;
                        if (yRot != 0) //used for corner Tiles
                        {
                            newRot = Quaternion.Euler(0, -90, 0);
                            placedObjectList.Add(Instantiate(interuptPrefab, pos, newRot, transform));
                        }
                        else
                        {
                            placedObjectList.Add(Instantiate(interuptPrefab, pos, Quaternion.Euler(0, 0, 0), transform));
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
        }
    }

    void ChangeTerrainTexture()
    {
        //TODO
    }

    bool CheckDistanceBetween(Vector3 objectToCheckPOS)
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
