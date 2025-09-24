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
//TODO set path boundries for the player, enemies and items
//TODO add more assests
public struct SEnviromentArea
{ 
    public Vector2 startPoint {  get; set; }
    public Vector2 endPoint { get; set; }
}
public struct SPathArea
{
    public Vector2 startPoint { get; set; }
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
    Terrain block;
    TerrainData terrainData;
    [Header("Block Settings")]
    [Range(5, 25)]
    [SerializeField] float blockWidth = 10f;
    [Range(5, 25)]
    [SerializeField] float blockLength = 10f;
    [SerializeField] float blockHeight = 600f;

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
    List<SEnviromentArea> envAreaList;
    SEnviromentArea envArea;
    List<SPathArea> pathAreaList;
    SPathArea pathArea;

    private void Awake()
    {
        block = GetComponent<Terrain>();
        terrainData = block.terrainData;
        terrainData.size = new Vector3(blockWidth, blockHeight, blockLength);
        envAreaList = new List<SEnviromentArea>();
        pathAreaList = new List<SPathArea>();
        //TODO this will only work with straight blocks, change it later... ScriptableObject maybe
        envArea.startPoint = new Vector2(0, 0);
        envArea.endPoint = new Vector2(blockWidth / 5, blockLength);
        envAreaList.Add(envArea);
        envArea.startPoint = new Vector2(blockWidth - (blockWidth / 5), 0);
        envArea.endPoint = new Vector2(blockWidth, blockLength);
        envAreaList.Add(envArea);

        pathArea.startPoint = new Vector2(blockWidth / 5, 0);
        pathArea.endPoint = new Vector2(blockWidth - (blockWidth / 5), 0);
        pathAreaList.Add(pathArea);
        pathArea.startPoint = new Vector2(blockWidth / 5, blockLength);
        pathArea.endPoint = new Vector2(blockWidth - (blockWidth / 5), blockLength);
        pathAreaList.Add(pathArea);
        //
        //BoxCollider[] boxList = GetComponents<BoxCollider>();
        //foreach (var box in boxList)
        //{

        //    var yHalfExtents = box.bounds.extents.y;

        //    var yCenter = box.bounds.center.y;

        //    float yUpper = transform.position.y + (yCenter + yHalfExtents);
            
        //    envArea.startPoint = new Vector2(0, 0);
        //    envArea.endPoint = new Vector2(box.size.x, box.size.z);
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

    public bool GenerateLevelBlock()
    {
        SwitchBiome(currentBiome);
        GenerateEnviroment();
        GeneratePath();
        ChangeTerrainTexture();
        block.Flush();
        return true;
    }
    public void SwitchBiome(EBiome biome)
    {
        currentBiome=biome;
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
    void GenerateEnviroment()
    {
        block = GetComponent<Terrain>();
        
        terrainData = block.terrainData;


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
                    block.AddTreeInstance(treeInstance);

                }
                foreach (TreeInstance terrainTree in terrainData.treeInstances)
                {
                    float xPOS, YPOS;
                    int pickedList = Random.Range(0, envAreaList.Count);
                    xPOS = Random.Range(envAreaList[pickedList].startPoint.x, envAreaList[pickedList].endPoint.x);
                    YPOS = Random.Range(envAreaList[pickedList].startPoint.y, envAreaList[pickedList].endPoint.y);
                    Vector3 worldTreePos = new Vector3(xPOS, block.transform.position.y, YPOS);
                    var tree = Instantiate(treePrefab, worldTreePos, Quaternion.identity, transform);
                    tree.transform.localScale = Vector3.one * Random.Range(treeMinSize, treeMaxSize);
                    tree.transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
                }
            }
            block.treeDistance = 10;//testing may change in the future
        }

        //TODO Rocks
        {
            
        }
    }

    void GeneratePath()
    {
        block = GetComponent<Terrain>();
        terrainData = block.terrainData;
        
    }

    void ChangeTerrainTexture()
    {

        block = GetComponent<Terrain>();

        terrainData = block.terrainData;

        int numbLayers = terrainData.alphamapLayers;
        int mapHeight = terrainData.alphamapHeight;
        int mapWidth = terrainData.alphamapWidth;

        float[,,] alphaMap = new float[mapWidth, mapHeight, numbLayers];

        int endPathX = (int)((pathAreaList[0].endPoint.x / terrainData.size.x) * terrainData.alphamapWidth);
        int endPathZ = (int)((pathAreaList[1].endPoint.y / terrainData.size.z) * terrainData.alphamapHeight);

        int startPathX = (int)((pathAreaList[0].startPoint.x / terrainData.size.x) * terrainData.alphamapWidth);
        int startPathZ = (int)((pathAreaList[0].startPoint.y / terrainData.size.z) * terrainData.alphamapHeight);

        for (int x = 0; x < mapWidth; x++) //used to paint all terrain
        {
            for (int z = 0; z < mapHeight; z++)
            {
                for (int l = 0; l < numbLayers; l++)
                {
                    alphaMap[z, x, l] = (l == terrainEnviromentIndex) ? 1 : 0;

                    if (x >= startPathX && x <= endPathX)
                    {
                        if (z >= startPathZ && z <= endPathZ)
                        {
                            alphaMap[z, x, l] = (l == terrainPathIndex) ? 1 : 0;
                        }
                    }
                }
            }
        }
        terrainData.SetAlphamaps(0, 0, alphaMap);
    }
}
