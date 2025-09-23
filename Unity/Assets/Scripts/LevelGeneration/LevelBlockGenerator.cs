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
//

//TODO change textures at runtime
//TODO set path boundries for the player, enemies and items
//TODO add more assests
public struct EnviromentArea
{ 
    public Vector2 startPoint {  get; set; }
    public Vector2 endPoint { get; set; }
}
public struct PathArea
{
    public Vector2 startPoint { get; set; }
    public Vector2 endPoint { get; set; }
}
public class LevelBlockGenerator : MonoBehaviour
{
    Terrain block;
    TerrainData terrainData;
    [Header("Block Settings")]
    [Range(5,25)]
    public float blockWidth = 10f;
    [Range(5, 25)]
    public float blockLength = 10f;
    public float blockHeight = 600f;
    
    [Header("Tree Settings")]
    [Range(0, 10)]
    public int minNumbTrees = 0;
    [Range(0, 10)]
    public int maxNumbTrees = 3;
    [Range(1, 10)]
    public float treeMinSize = 1f;
    [Range(1, 10)]
    public float treeMaxSize = 10f;
    public GameObject treePrefab;

    [Header("Rock Settings")]
    [Range(0, 10)]
    public int minNumbRocks = 0;
    [Range(0, 10)]
    public int maxNumbRocks = 3;
    [Range(1, 10)]
    public float rockMinSize = 1f;
    [Range(1, 10)]
    public float rockMaxSize = 10f;
    public GameObject rockPrefab;

    List<EnviromentArea> envAreaList;
    public EnviromentArea envArea;
    public PathArea pathArea;
    private void Awake()
    {
        block = GetComponent<Terrain>();
        terrainData = block.terrainData;
        terrainData.size = new Vector3(blockWidth, blockHeight, blockLength);
        envAreaList = new List<EnviromentArea>();
        //TODO this will only work with straight blocks, change it later...
        envArea.startPoint = new Vector2(0, 0);
        envArea.endPoint = new Vector2(blockWidth/5, blockLength);
        envAreaList.Add(envArea);
        envArea.startPoint = new Vector2(blockWidth - (blockWidth / 5), 0);
        envArea.endPoint = new Vector2(blockWidth, blockLength);
        envAreaList.Add(envArea);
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
        GenerateEnviroment();
        GeneratePath();
        ChangeTerrainTexture(0);
        block.Flush();
        return true;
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
            block.treeDistance = 0;//testing may change in the future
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

    void ChangeTerrainTexture(int layerIndex)
    {

        block = GetComponent<Terrain>();

        terrainData = block.terrainData;
        int numbLayers = terrainData.alphamapLayers;
        int mapHeight = terrainData.alphamapHeight;
        


    }
}
