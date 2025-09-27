using NUnit.Framework.Internal;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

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

//TODO generate path textures
//TODO switch between biomes textures and assests
//TODO set path boundries for the player, enemies and items
//TODO add more assests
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
    [Range(0, 10)]
    [SerializeField] int numberOfBoundary = 2;
    [Range(0, 100)]
    [SerializeField] int fenceVSWallProbability = 80;
    [SerializeField] GameObject fencePrefab;
    [Range(0,100)]
    [SerializeField] int fenceProbability = 80;
    [SerializeField] GameObject brokenFencePrefab;
    [Range(0, 100)]
    [SerializeField] int brokenFenceProbability = 20;
    [SerializeField] GameObject wallPrefab;
    [Range(0, 100)]
    [SerializeField] int wallProbability = 50;
    [SerializeField] GameObject brokenWallPrefab;
    [Range(0, 100)]
    [SerializeField] int brokenWallProbability = 50;

    [Header("Biome Settings")]
    [SerializeField] EBiome currentBiome = EBiome.Forest;
    [Range(0, 10)]
    [SerializeField] float distanceBetweenObjects = 1f;

    int terrainPathIndex;
    int terrainEnviromentIndex;
    List<SEnviromentArea2> envAreaList;
    SEnviromentArea2 envArea;
    List<GameObject> placedTreesList;
    List<GameObject> placedRocksList;
    List<GameObject> placedObjectList;
    private void Awake()
    {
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
            if (maxNumbTrees > 0)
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
            if (maxNumbRocks > 0)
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
                    placedRocksList[^1].transform.localScale = Vector3.one * Random.Range(treeMinSize, treeMaxSize);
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
        //if i need the size of the plane
        //MeshFilter meshFilter = GetComponent<MeshFilter>();
        //Mesh planeMesh = meshFilter.mesh;
        //Bounds bounds = planeMesh.bounds;
        //Vector3 unscaledMeshSize = bounds.size;
        //Vector3 planeLocalScale = transform.localScale;
        //Vector3 worldSize = Vector3.Scale(unscaledMeshSize, planeLocalScale);
        //float blockSizeX = worldSize.x;
        //float blockSizeZ = worldSize.z;

        //loop both sides
        for (int i = 0; i < envAreaList.Count; i++)
        {
            //TODO if envAreaList[i].startPoint.x != envAreaList[i].endPoint.x it's an angle
            float x = envAreaList[i].startPoint.x;
            
            if (Random.Range(0, 100) <= fenceVSWallProbability)
            {
                //spawn fence
                Vector3 fenceSize = CalculatePrefabSize(fencePrefab);
                //loop along the z axis
                for (float z = envAreaList[i].startPoint.y; z< envAreaList[i].endPoint.y; z++)
                {
                    if (Random.Range(0, 100) <= fenceProbability)
                    {   
                        //normal fence
                        Vector3 worldPos = new Vector3(x, transform.position.y, z);
                        placedObjectList.Add(Instantiate(fencePrefab, worldPos, Quaternion.identity, transform));
                        z += fenceSize.z;
                    }
                    else
                    {
                        //broken fence
                        Vector3 worldPos = new Vector3(x, transform.position.y, z);
                        placedObjectList.Add(Instantiate(brokenFencePrefab, worldPos, Quaternion.identity, transform));
                        z += fenceSize.z;
                    }
                }
            }
            else
            {
                //spawn wall
                Vector3 wallSize = CalculatePrefabSize(wallPrefab);
                //loop along the z axis
                for (float z = envAreaList[i].startPoint.y; z < envAreaList[i].endPoint.y; z++)
                {
                    if (Random.Range(0, 100) <= fenceProbability)
                    {
                        //normal fence
                        Vector3 worldPos = new Vector3(x, transform.position.y, z);
                        placedObjectList.Add(Instantiate(fencePrefab, worldPos, Quaternion.identity, transform));
                        z += wallSize.z;
                    }
                    else
                    {
                        //broken fence
                        Vector3 worldPos = new Vector3(x, transform.position.y, z);
                        placedObjectList.Add(Instantiate(brokenFencePrefab, worldPos, Quaternion.identity, transform));
                        z += wallSize.z;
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
        GameObject tempGO = Instantiate(objectToCalc);
        Renderer prefabRenderer = tempGO.GetComponentInChildren<Renderer>();
        size = prefabRenderer.bounds.size;
        Destroy(tempGO);
        return size;
    }
}
