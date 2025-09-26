using System.Collections.Generic;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

// File Created: 25/09/22
// Author: Filipe Botelho
// This file will generate level blocks and fill them with eviroment assets.
//
// Ver. 0.01
// 25/09/12: Filipe B
// + set size of block
// + randomly set trees on level block
//
// Ver. 0.02
// 25/09/23: Filipe B
// + created an area for where the enviroment will generate
// + created easy biome switch for diffrent assests and textures
//
//TODO terrain can't rotate, change prefab to only have box colliders
//TODO set path boundries for the player, enemies and items
//TODO add more assests
public struct SEnviromentArea
{ 
    public Vector2 startPoint {  get; set; }
    public Vector2 endPoint { get; set; }
}

public enum EBiome
{ 
    Forest,
    Winter,
    StJohn,
    None,
    MAX
}
public class LevelBlockGenerator : MonoBehaviour
{
    [SerializeField] Terrain levelTerrain;
    TerrainData terrainData;
    //[Header("Block Settings")]
    //[Range(5, 25)]
    //[SerializeField] float blockWidth = 10f;
    //[Range(5, 25)]
    //[SerializeField] float blockLength = 10f;
    //[SerializeField] float blockHeight = 600f;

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
    [SerializeField] GameObject rockPrefab;

    [Header("Biome Settings")]
    [SerializeField] EBiome currentBiome = EBiome.Forest;

    int terrainPathIndex;
    int terrainEnviromentIndex;
    List<SEnviromentArea2> envAreaList;
    SEnviromentArea2 envArea;

    private void Awake()
    {

        ////levelTerrain = GetComponent<Terrain>();
        //terrainData = levelTerrain.terrainData;
        ////terrainData.size = new Vector3(blockWidth, blockHeight, blockLength);
        //envAreaList = new List<SEnviromentArea2>();

        ////use box colliders to create an area to spawn the enviroment assests and prevent the player from leaving the path
        //BoxCollider[] boxList = GetComponents<BoxCollider>();
        //foreach (var box in boxList)
        //{
        //    Vector3 minPOS = box.center - box.size * 0.5f;
        //    Vector3 maxPOS = box.center + box.size * 0.5f;

        //    Vector3 leftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, minPOS.z));
        //    envArea.startPoint = new Vector2(leftCorner.x, leftCorner.z);

        //    Vector3 rightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, maxPOS.z));
        //    envArea.endPoint = new Vector2(rightCorner.x, rightCorner.z);

        //    envAreaList.Add(envArea);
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
        GenerateEnviroment();
        GeneratePath();
        ChangeTerrainTexture();
        levelTerrain.Flush();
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
        //levelTerrain = GetComponent<Terrain>();
        terrainData = levelTerrain.terrainData;
        //terrainData.size = new Vector3(blockWidth, blockHeight, blockLength);
        envAreaList = new List<SEnviromentArea2>();

        //use box colliders to create an area to spawn the enviroment assests and prevent the player from leaving the path
        BoxCollider[] boxList = GetComponents<BoxCollider>();
        foreach (var box in boxList)
        {
            Vector3 minPOS = box.center - box.size * 0.5f;
            Vector3 maxPOS = box.center + box.size * 0.5f;

            Vector3 leftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, minPOS.z));
            envArea.startPoint = new Vector2(leftCorner.x, leftCorner.z);

            Vector3 rightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, maxPOS.z));
            envArea.endPoint = new Vector2(rightCorner.x, rightCorner.z);

            envAreaList.Add(envArea);
        }
    }
    void GenerateEnviroment()
    {
        //levelTerrain = GetComponent<Terrain>();

        terrainData = levelTerrain.terrainData;


        //Trees
        {
            terrainData.treeInstances = new TreeInstance[0];
            if (maxNumbTrees > 0)
            {
                int numbTrees = Random.Range(minNumbTrees, maxNumbTrees + 1);
                for (int i = 0; i < numbTrees; i++)
                {
                    TreeInstance treeInstance = new TreeInstance();
                    treeInstance.prototypeIndex = 0;
                    levelTerrain.AddTreeInstance(treeInstance);

                }
                foreach (TreeInstance terrainTree in terrainData.treeInstances)
                {
                    float xPOS, YPOS;
                    int pickedList = Random.Range(0, envAreaList.Count);
                    xPOS = Random.Range(envAreaList[pickedList].startPoint.x, envAreaList[pickedList].endPoint.x);
                    YPOS = Random.Range(envAreaList[pickedList].startPoint.y, envAreaList[pickedList].endPoint.y);
                    Vector3 worldTreePos = new Vector3(xPOS, levelTerrain.transform.position.y, YPOS);
                    var tree = Instantiate(treePrefab, worldTreePos, Quaternion.identity, transform);
                    tree.transform.localScale = Vector3.one * Random.Range(treeMinSize, treeMaxSize);
                    tree.transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
                }
            }
            levelTerrain.treeDistance = 10;//testing may change in the future
        }

        //TODO Rocks
        {

        }
    }

    void GeneratePath()
    {
        //levelTerrain = GetComponent<Terrain>();
        terrainData = levelTerrain.terrainData;

    }

    void ChangeTerrainTexture()
    {
        //ver1 used for ref, TODO remove
        {
            //    block = GetComponent<Terrain>();

            //    terrainData = block.terrainData;

            //    int numbLayers = terrainData.alphamapLayers;
            //    int mapHeight = terrainData.alphamapHeight;
            //    int mapWidth = terrainData.alphamapWidth;

            //    float[,,] alphaMap = new float[mapWidth, mapHeight, numbLayers];

            //    int endPathX = (int)((pathAreaList[0].endPoint.x / terrainData.size.x) * terrainData.alphamapWidth);
            //    int endPathZ = (int)((pathAreaList[1].endPoint.y / terrainData.size.z) * terrainData.alphamapHeight);

            //    int startPathX = (int)((pathAreaList[0].startPoint.x / terrainData.size.x) * terrainData.alphamapWidth);
            //    int startPathZ = (int)((pathAreaList[0].startPoint.y / terrainData.size.z) * terrainData.alphamapHeight);


            //    for (int x = 0; x < mapWidth; x++) //used to paint all terrain
            //    {
            //        for (int z = 0; z < mapHeight; z++)
            //        {
            //            for (int l = 0; l < numbLayers; l++)
            //            {
            //                alphaMap[z, x, l] = (l == terrainEnviromentIndex) ? 1 : 0;//paint enviroment area

            //                if (x >= startPathX && x <= endPathX)
            //                {
            //                    if (z >= startPathZ && z <= endPathZ)
            //                    {

            //                        alphaMap[z, x, l] = (l == terrainPathIndex) ? 1 : 0;//paint path

            //                    }
            //                }
            //            }
            //        }
            //    }
            //    terrainData.SetAlphamaps(0, 0, alphaMap);
        }

        //ver2
        {
        //    levelTerrain = GetComponent<Terrain>();

        //    terrainData = levelTerrain.terrainData;

        //    int numbLayers = terrainData.alphamapLayers;
        //    int mapHeight = terrainData.alphamapHeight;
        //    int mapWidth = terrainData.alphamapWidth;

        //    float[,,] alphaMap = new float[mapWidth, mapHeight, numbLayers];

        //    List<int> endPathX = new List<int>();
        //    List<int> endPathZ = new List<int>();

        //    List<int> startPathX = new List<int>();
        //    List<int> startPathZ = new List<int>();

        //    //get world POS of enviroment area
        //    foreach (var envArea in envAreaList)
        //    {
        //        endPathX.Add( (int)((envArea.endPoint.x / terrainData.size.x) * terrainData.alphamapWidth));
        //        endPathZ.Add((int)((envArea.endPoint.y / terrainData.size.z) * terrainData.alphamapHeight));

        //        startPathX.Add((int)((envArea.startPoint.x / terrainData.size.x) * terrainData.alphamapWidth));
        //        startPathZ.Add((int)((envArea.startPoint.y / terrainData.size.z) * terrainData.alphamapHeight));
        //    }

        //    //texture terrain
        //    for (int x = 0; x < mapWidth; x++) 
        //    {
        //        for (int z = 0; z < mapHeight; z++)
        //        {
        //            for (int l = 0; l < numbLayers; l++)
        //            {
        //                alphaMap[z, x, l] = (l == terrainPathIndex) ? 1 : 0;//paint path
        //                for (int i = 0; i < envAreaList.Count; i++)
        //                {
        //                    if (x >= startPathX[i] && x <= endPathX[i])
        //                    {
        //                        if (z >= startPathZ[i] && z <= endPathZ[i])
        //                        {
        //                            alphaMap[z, x, l] = (l == terrainEnviromentIndex) ? 1 : 0;//paint enviroment area
        //                        }
        //                    }
        //                }
        //            }

        //        }
        //    }
        //    terrainData.SetAlphamaps(0, 0, alphaMap);

        }


        {
            //levelTerrain = GetComponent<Terrain>();

            terrainData = levelTerrain.terrainData;

            int numbLayers = terrainData.alphamapLayers;
            int mapHeight = terrainData.alphamapHeight;
            int mapWidth = terrainData.alphamapWidth;
            float[,,] alphaMap = terrainData.GetAlphamaps(0,0,mapWidth, mapHeight);
            //float[,,] alphaMap = new float[mapWidth, mapHeight, numbLayers];

            List<int> endPathX = new List<int>();
            List<int> endPathZ = new List<int>();

            List<int> startPathX = new List<int>();
            List<int> startPathZ = new List<int>();
            
            //get world POS of enviroment area
            foreach (var envArea in envAreaList)
            {
                endPathX.Add((int)((envArea.endPoint.x / terrainData.size.x) * terrainData.alphamapWidth));
                endPathZ.Add((int)((envArea.endPoint.y / terrainData.size.z) * terrainData.alphamapHeight));

                startPathX.Add((int)((envArea.startPoint.x / terrainData.size.x) * terrainData.alphamapWidth));
                startPathZ.Add((int)((envArea.startPoint.y / terrainData.size.z) * terrainData.alphamapHeight));

            }

            //texture terrain
            for (int x = 0; x < mapWidth; x++)
            {
                for (int z = 0; z < mapHeight; z++)
                {
                    for (int l = 0; l < numbLayers; l++)
                    {
                        //alphaMap[z, x, l] = (l == terrainEnviromentIndex) ? 1 : 0;//paint enviroment
                        
                        for (int i = 0; i < envAreaList.Count; i++)
                        {
                            if (x >= startPathX[i] && x <= endPathX[i])
                            {
                                if (z >= startPathZ[i] && z <= endPathZ[i])
                                {
                                    alphaMap[z, x, l] = (l == terrainPathIndex) ? 1 : 0;//paint enviroment area
                                    //alphaMap[z, x, terrainPathIndex] = 1;
                                }
                            }
                            else
                            {
                                //alphaMap[z, x, l] = (l == terrainEnviromentIndex) ? 1 : 0;//paint enviroment
                               // alphaMap[z, x, terrainEnviromentIndex] = 1;
                            }
                        }
                    }

                }
            }
            terrainData.SetAlphamaps(0, 0, alphaMap);

        }
    
    }
}
