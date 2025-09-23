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
//TODO setup zones where the enviroment should be generated
//TODO set path boundries for the player, enemies and items
//TODO add more assests
public struct EnviromentArea
{ 
    Vector2 startPoint {  get; set; }
    Vector2 endPoint { get; set; }
}
public struct PathArea
{
    Vector2 startPoint { get; set; }
    Vector2 endPoint { get; set; }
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
    //TODO the area to generate enviroment... x,z zones... 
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

    public EnviromentArea envArea;
    public PathArea pathArea;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        block = GetComponent<Terrain>();
        terrainData = block.terrainData;
        terrainData.size = new Vector3(blockWidth, blockHeight, blockLength);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool GenerateLevelBlock()
    {
        GenerateEnviroment();
        GeneratePath();
        return true;
    }

    void GenerateEnviroment()
    {
        block = GetComponent<Terrain>();
        
        terrainData = block.terrainData;


        //Trees
        terrainData.treeInstances = new TreeInstance[0];
        if(maxNumbTrees>0)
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
                Vector3 worldTreePos = new Vector3(Random.Range(0, blockWidth), block.transform.position.y, Random.Range(0, blockLength));
                var tree = Instantiate(treePrefab, worldTreePos, Quaternion.identity, transform);
                tree.transform.localScale = Vector3.one * Random.Range(treeMinSize, treeMaxSize);
                tree.transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
            }
        }
        block.treeDistance = 0;//testing may change in the future


    }

    void GeneratePath()
    {
        block = GetComponent<Terrain>();
        terrainData = block.terrainData;
        
    }
}
