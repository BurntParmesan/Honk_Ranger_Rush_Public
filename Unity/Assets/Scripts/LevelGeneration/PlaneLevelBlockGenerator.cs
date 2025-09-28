using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using static Unity.Collections.AllocatorManager;
using static UnityEditor.PlayerSettings;

// File Created: 25/09/22
// Author: Filipe Botelho
// This file will generate level blocks and fill them with eviroment assets.
//
// Ver. 0.01
// 25/09/12: Filipe B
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
// 27/09/25: Filipe B
// + added Boundary generation
//
// Ver. 0.05
// 27/09/25: Filipe B
// + BoundaryData will hold all the boundary info 
// + probability added for what type of boundary spawns and what interrupts  the boundary
// + currently working fence and broken fance
// + fixed distance calculation between boundary assests
//
//TODO add wall and broken walls to boundary
//TODO generate path textures
//TODO switch between biomes textures and assests
//TODO set path boundries for the player, enemies and items
//TODO add more assests
[System.Serializable]
public struct BoundaryData
{
    [SerializeField] public GameObject mainBoundaryPrefab;
    [Range(0, 100)]
    [SerializeField] public int mainBoundaryProbabilityWeight;
    [SerializeField] public List<GameObject> interruptPrefab;
    [Range(0, 100)]
    [SerializeField] public int interruptProbabilityWeight;
}
public struct SEnviromentArea2
{ 
    //public Vector2 startPoint {  get; set; }
    //public Vector2 endPoint { get; set; }

    public Vector3 bottomFrontLeftCorner { get; set; }
    public Vector3 bottomFrontRightCorner { get; set; }
    public Vector3 bottomBackLeftCorner { get; set; }
    public Vector3 bottomBackRightCorner { get; set; }
}

public enum EBiome2
{ 
    Forest,
    Winter,
    StJohn,
    None,
    MAX
}
public class PlaneLevelBlockGenerator : MonoBehaviour
{
    [Header("Biome Settings")]
    [SerializeField] EBiome currentBiome = EBiome.Forest;
    [Range(0, 10)]
    [SerializeField] float distanceBetweenObjects = 1f;

    [Header("Tree Settings")]
    [Range(0, 10)]
    [SerializeField] int minNumbTrees = 0;
    [Range(0, 10)]
    [SerializeField] int maxNumbTrees = 3;
    [Range(1, 10)]
    [SerializeField] float treeMinSize = 1f;
    [Range(1, 10)]
    [SerializeField] float treeMaxSize = 10f;
    [SerializeField] GameObject treePrefab;

    [Header("Rock Settings")]
    [Range(0, 10)]
    [SerializeField] int minNumbRocks = 0;
    [Range(0, 10)]
    [SerializeField] int maxNumbRocks = 3;
    [Range(1, 10)]
    [SerializeField] float rockMinSize = 1f;
    [Range(1, 10)]
    [SerializeField] float rockMaxSize = 10f;
    [SerializeField] List<GameObject> rockPrefabList;

    [Header("Boundary Settings")]
    [SerializeField] List<SplineContainer> boundarySplineContainerList;
    //[SerializeField] List<SplineContainer> boundarySplines;
    [SerializeField] List<BoundaryData> boundaryData = new List<BoundaryData>();
    //private Dictionary<SplineContainer, bool> myActualDictionary = new Dictionary<SplineContainer, bool>();
    //[Range(0, 100)]
    //[SerializeField] int fenceVSWallProbability = 80;
    //[SerializeField] GameObject fencePrefab;
    //[Range(0,100)]
    //[SerializeField] int fenceProbability = 80;
    //[SerializeField] GameObject brokenFencePrefab;
    //[Range(0, 100)]
    //[SerializeField] int brokenFenceProbability = 20;
    //[SerializeField] GameObject wallPrefab;
    //[Range(0, 100)]
    //[SerializeField] int wallProbability = 50;
    //[SerializeField] GameObject brokenWallPrefab;
    //[Range(0, 100)]
    //[SerializeField] int brokenWallProbability = 50;

    

    int terrainPathIndex;
    int terrainEnviromentIndex;
    List<SEnviromentArea2> envAreaList;
    SEnviromentArea2 envArea;
    List<GameObject> placedTreesList;
    List<GameObject> placedRocksList;
    List<GameObject> placedObjectList;
    private void Awake()
    {
        //foreach (var kvp in mySerializableList)
        //{
        //    myActualDictionary[kvp.splineContainer] = kvp.forceFence;
        //}
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void LateUpdate()
    {
    }
    public bool GenerateLevelBlock()
    {
        SwitchBiome(currentBiome);
        InitilizeTerrain();
        
        GeneratePath();
        GenerateBoundary();
        GenerateEnviroment();
        ChangeTerrainTexture();
        return true;
    }
    public void SwitchBiome(EBiome biome)
    {
        currentBiome = biome;
        switch (biome)
        {
            case EBiome.Forest:
                terrainPathIndex = 1;
                terrainEnviromentIndex = 0;
                break;
            case EBiome.Winter:
                terrainPathIndex = 3;
                terrainEnviromentIndex = 2;
                break;
            case EBiome.StJohn:
                break;
            case EBiome.None:
                break;
            case EBiome.MAX:
                break;
        }
    }

    void InitilizeTerrain()
    {
        envAreaList = new List<SEnviromentArea2>();
        placedObjectList = new List<GameObject>();
        //use box colliders to create an area to spawn the enviroment assests
        BoxCollider[] boxList = GetComponents<BoxCollider>();
        foreach (var box in boxList)
        {
            Vector3 minPOS = box.center - box.size * 0.5f;
            Vector3 maxPOS = box.center + box.size * 0.5f;

            //Vector3 leftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, minPOS.z));
            //envArea.startPoint = new Vector2(leftCorner.x, leftCorner.z);
            envArea.bottomFrontLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, minPOS.z));
            envArea.bottomFrontRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, minPOS.z));
            //Vector3 rightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, maxPOS.z));
            //envArea.endPoint = new Vector2(rightCorner.x, rightCorner.z);
            envArea.bottomBackLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, maxPOS.z));
            envArea.bottomBackRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, maxPOS.z));
            
            envAreaList.Add(envArea);
        }
    }
    void GenerateEnviroment()
    {
        //Trees
        {
            if (maxNumbTrees > 0 && treePrefab!=null)
            {
                placedTreesList = new List<GameObject>();
                int numbTrees = Random.Range(minNumbTrees, maxNumbTrees + 1);
                bool positionIsValid=false;
                int maxAttempts = 25;
                for (int i=0;i<numbTrees ;i++)
                {
                    float xPOS=0, ZPOS=0;
                    Vector3 worldTreePos;
                    int attempts = 0;
                    do
                    {
                        int pickedList = Random.Range(0, envAreaList.Count);
                        xPOS = Random.Range(envAreaList[pickedList].bottomFrontLeftCorner.x, envAreaList[pickedList].bottomBackRightCorner.x);
                        ZPOS = Random.Range(envAreaList[pickedList].bottomFrontLeftCorner.z, envAreaList[pickedList].bottomBackRightCorner.z);
                        worldTreePos = new Vector3(xPOS, transform.position.y, ZPOS);
                        positionIsValid = CheckDistanceBetween(worldTreePos);
                        attempts++;
                    } while (!positionIsValid && attempts < maxAttempts);
                    placedTreesList.Add(Instantiate(treePrefab, worldTreePos, Quaternion.identity, transform));
                    placedTreesList[^1].transform.localScale = Vector3.one * Random.Range(treeMinSize, treeMaxSize);
                    placedTreesList[^1].transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
                    placedObjectList.Add(placedTreesList[^1]);
                }
            } 
        }
        //Rocks
        {
            if (maxNumbRocks > 0 && !rockPrefabList.Any(rock => rock == null))
            {
                placedRocksList = new List<GameObject>();
                int numbRocks = Random.Range(minNumbRocks, maxNumbRocks + 1);
                bool positionIsValid = false;
                int maxAttempts = 25;
                for (int i = 0; i < numbRocks; i++)
                {
                    float xPOS = 0, ZPOS = 0;
                    Vector3 worldRockPos;
                    int attempts = 0;
                    do
                    {
                        int pickedList = Random.Range(0, envAreaList.Count);
                        xPOS = Random.Range(envAreaList[pickedList].bottomFrontLeftCorner.x, envAreaList[pickedList].bottomBackRightCorner.x);
                        ZPOS = Random.Range(envAreaList[pickedList].bottomFrontLeftCorner.z, envAreaList[pickedList].bottomBackRightCorner.z);
                        worldRockPos = new Vector3(xPOS, transform.position.y, ZPOS);
                        positionIsValid = CheckDistanceBetween(worldRockPos);
                        attempts++;
                    } while (!positionIsValid && attempts < maxAttempts);
                    int randRock = Random.Range(0, rockPrefabList.Count);
                    placedRocksList.Add(Instantiate(rockPrefabList[randRock], worldRockPos, Quaternion.identity, transform));
                    placedRocksList[^1].transform.localScale = Vector3.one * Random.Range(rockMinSize, rockMaxSize);
                    placedRocksList[^1].transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
                    placedObjectList.Add(placedRocksList[^1]);
                }
            }
        }
    }

    void GeneratePath()
    {
        //TODO
    }

    void GenerateBoundary()
    {
        if (boundaryData.Count<=0 || boundarySplineContainerList.Any(spline => spline == null))
            return;
        //ver1
        {
            //loop both sides
            //for (int i = 0; i < boundaryData.Count; i++)
            //{
            //    float splineLength = boundaryData[i].splineContainer.CalculateLength();

            //    if (Random.Range(0, 100) <= boundaryData[i].fenceVSWallProbability)
            //    {
            //        //spawn fence
            //        Vector3 boundaryPrefabSize = CalculatePrefabSize(fencePrefab);
            //        int numbOfBoundarys = Mathf.FloorToInt(splineLength / boundaryPrefabSize.x);
            //        //loop along the spline
            //        for (float z = 0; z< numbOfBoundarys; z++)
            //        {
            //            if (Random.Range(0, 100) <= boundaryData[i].fenceNormalVsBrokenProbability)
            //            {
            //                //normal fence 
            //                float evalPOS = (float)z * boundaryPrefabSize.x / splineLength;
            //                Vector3 pos = boundaryData[i].splineContainer.EvaluatePosition(evalPOS);
            //                placedObjectList.Add(Instantiate(fencePrefab, pos, Quaternion.Euler(0, 0, 0), transform));
            //                Vector3 newScale = new Vector3
            //                    (
            //                        (1 / transform.localScale.x) * placedObjectList[^1].transform.localScale.x,
            //                        (1 / transform.localScale.y) * placedObjectList[^1].transform.localScale.y,
            //                        (1 / transform.localScale.z) * placedObjectList[^1].transform.localScale.z
            //                    );
            //                placedObjectList[^1].transform.localScale = newScale;
            //            }
            //            else
            //            {
            //                //broken fence  
            //                float evalPOS = (float)z * boundaryPrefabSize.x / splineLength;
            //                Vector3 pos = boundaryData[i].splineContainer.EvaluatePosition(evalPOS);
            //                placedObjectList.Add(Instantiate(brokenFencePrefab, pos, Quaternion.Euler(0, 180, 0), transform));
            //                Vector3 newScale = new Vector3
            //                    (
            //                        (1 / transform.localScale.x) * placedObjectList[^1].transform.localScale.x,
            //                        (1 / transform.localScale.y) * placedObjectList[^1].transform.localScale.y,
            //                        (1 / transform.localScale.z) * placedObjectList[^1].transform.localScale.z
            //                    );
            //                placedObjectList[^1].transform.localScale = newScale;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        //spawn wall
            //        Vector3 boundaryPrefabSize = CalculatePrefabSize(wallPrefab);
            //        int numbOfBoundarys = Mathf.FloorToInt(splineLength / boundaryPrefabSize.x);
            //        //loop along the spline
            //        for (float z = 0; z < numbOfBoundarys; z++)
            //        {
            //            if (Random.Range(0, 100) <= boundaryData[i].wallNormalVsBrokenProbability)
            //            {
            //                //normal wall
            //                float evalPOS = (float)z * boundaryPrefabSize.x / splineLength;
            //                Vector3 pos = boundaryData[i].splineContainer.EvaluatePosition(evalPOS);
            //                placedObjectList.Add(Instantiate(wallPrefab, pos, Quaternion.Euler(0, 0, 0), transform));
            //                //placedObjectList[^1].transform.localScale = new Vector3(.5f, .5f, .5f);//TODO dont hardcode
            //            }
            //            else
            //            {
            //                //broken wall
            //                float evalPOS = (float)z * boundaryPrefabSize.x / splineLength;
            //                Vector3 pos = boundaryData[i].splineContainer.EvaluatePosition(evalPOS);
            //                placedObjectList.Add(Instantiate(brokenWallPrefab, pos, Quaternion.Euler(0, 0, 0), transform));
            //                //placedObjectList[^1].transform.localScale = new Vector3(.5f, .5f, .5f);//TODO dont hardcode
            //            }
            //        }
            //    }
            //}
        }
        
        foreach (var splineContainer in boundarySplineContainerList)
        {
            float splineLength = splineContainer.CalculateLength();
            BoundaryData mainBoundary = new BoundaryData();
            //logic to pick a main boundary
            {
                int totalMainboundaryWeights = 0;
                Dictionary<BoundaryData, int> boundaryWeight = new Dictionary<BoundaryData, int>();
                foreach (var boudndary in boundaryData)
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
                }
            }

            {
                Vector3 mainBoundaryPrefabSize = CalculatePrefabSize(mainBoundary.mainBoundaryPrefab);
                //loop along the spline
                for (float z = 0; z < splineLength; )
                {
                    if (Random.Range(0, 100) >= mainBoundary.interruptProbabilityWeight || z <= 0 || z >= (mainBoundaryPrefabSize.x + mainBoundaryPrefabSize.x)) //force the first and last 2 to be main boundary
                    {
                        //normal Boundary 
                        if (z + mainBoundaryPrefabSize.x > splineLength)
                        {
                            break;
                        }

                        float evalPOS = z / splineLength;
                        Vector3 pos = splineContainer.EvaluatePosition(evalPOS);
                        z += mainBoundaryPrefabSize.x;
                        placedObjectList.Add(Instantiate(mainBoundary.mainBoundaryPrefab, pos, Quaternion.Euler(0, 0, 0), transform));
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
                        if (z + interruptBoundaryPrefabSize.x > splineLength)
                        {
                            break;
                        }
                        float evalPOS = z / splineLength;
                        Vector3 pos = splineContainer.EvaluatePosition(evalPOS);
                        z += interruptBoundaryPrefabSize.x;
                        placedObjectList.Add(Instantiate(interuptPrefab, pos, Quaternion.Euler(0, 0, 0), transform));//TODO 180 because temp fence assest has the wrong pivot point...remove in future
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
