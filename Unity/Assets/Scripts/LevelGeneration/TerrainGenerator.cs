
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

// File Created: 25/10/25
// Author: Filipe Botelho
// This file will generate the terrain for the levels depending on the level type and biome
//

[System.Serializable]
public struct STerrainData
{
    [SerializeField] public List<ENodeType> nodeTypeList;
    [SerializeField] public EBiome biome;
    [SerializeField] public GameObject terrainPrefab;
    [SerializeField] public TerrainScriptableObject terrainScriptableObject;
}
public enum ETerrainLayerModifier
{
    Height,
    Slope,
    CriticalPath,
    Main,
    MAX
}
[System.Serializable]
public struct STerrainLayerData
{
    [SerializeField] public TerrainLayer terrainLayer;
    [SerializeField] public ETerrainLayerModifier modifier;
    [Range(-100f,100f)]
    [SerializeField] public float value;
}
public class TerrainGenerator : MonoBehaviour
{
    struct SEnviromentTerrainData
    {
        public TreeInstance treeInstance;
        public int numbToSpawn;
    }
    [SerializeField] List<STerrainData> terrainDataList = new List<STerrainData>();
    Dictionary<ENodeType, Terrain> terrainDictionary = new Dictionary<ENodeType, Terrain>();
    List<STerrainLayerData> terrainLayerList = new List<STerrainLayerData>();
    List<SEnviromentData> enviromentDataList = new List<SEnviromentData>();
    List<GameObject> placedObjectList = new List<GameObject>();
    [SerializeField] float distanceBetweenObjects = 2f;
    //used to avoid placing enviroment assets near the level
    float levelTileRadius = 20f;
    ENodeType currentLevelType;
    Level currentLevel;
    Branch currentCriticalPath;
    float hillMultiplier;
    AnimationCurve hillSlopes;
    public void Init(EBiome biome, ENodeType nodeType, Level level=null, Branch criticalPath=new Branch(), bool loadTerrain=true)
    {
        TerrainScriptableObject data = SelectTerrainScriptableObject(biome, nodeType);
        if (data == null)
        {
            Debug.Log("TerrainGenerator: did not find TerrainScriptableObject");
            return;
        }
        terrainLayerList.Clear();
        terrainLayerList.AddRange(data.terrainLayersData);
        hillMultiplier = data.hillMultiplier;
        hillSlopes = data.hillSlopes;
        enviromentDataList = data.enviromentData;

        foreach (var terrainType in terrainDataList)
        {
            Terrain terrainToInsert;
            if (!terrainType.terrainPrefab.TryGetComponent<Terrain>(out terrainToInsert))
            {
                Debug.Log("TerrainGenerator: terrainDataList did not contain valid terrain gameobject");
                return;
            }
            foreach (var node in terrainType.nodeTypeList)
            {
                terrainDictionary.Add(node, terrainToInsert);
            }
        }
        currentLevelType = nodeType;
        currentLevel = level;
        currentCriticalPath = criticalPath;
        if (loadTerrain)
            ChooseProcedureForLevelType();
    }
    TerrainScriptableObject SelectTerrainScriptableObject(EBiome biome, ENodeType nodeType)
    {
        foreach (var data in terrainDataList)
        {
            if (data.biome == biome && data.nodeTypeList.Contains(nodeType))
            {
                return data.terrainScriptableObject;
            }
        }
        return null;
    }
    void LoadTerrain()
    {
        Vector3 terrainSize = terrainDictionary[currentLevelType].terrainData.size;
        Vector3 terrainPOS = new Vector3(-terrainSize.x / 2, -1.42f, -terrainSize.z / 2);
        Instantiate(terrainDictionary[currentLevelType], terrainPOS, Quaternion.identity);
    }
    void ChooseProcedureForLevelType()
    {
        switch (currentLevelType)
        {
            case ENodeType.NormalCombat:
            case ENodeType.EliteCombat:
            case ENodeType.TimeTrial:
            case ENodeType.Puzzle:
            case ENodeType.Goosed:
                LoadTerrain();
                CreateHillsAndBumpMap();
                LoadTerrainTextures();
                LoadTerrainAssests2();
                break;
            case ENodeType.Rest:
                LoadTerrain();
                //LoadTerrainTextures();
                break;
            case ENodeType.Boss:
                LoadTerrain();
                //LoadTerrainTextures();
                break;
            case ENodeType.Closed:
                break;
            case ENodeType.Ranger:
                break;
            case ENodeType.MAX:
                break;
            default:
                break;
        }
    }
    void CreateHillsAndBumpMap()
    {
        float tileRadius = 50f;
        float initialHeight = 20f;
        float minHeightForLevelArea = 0f;
        TerrainData terrainData = terrainDictionary[currentLevelType].terrainData;
        int mapResolution = terrainData.heightmapResolution;
        Vector3 terrainPos = terrainDictionary[currentLevelType].transform.position;
        Vector3 terrainSize = terrainData.size;
        float[,] heightMap = new float[mapResolution, mapResolution];
        List<Vector3> tileAreaList = new List<Vector3>();

        //offset to randomize perline noise seed
        float offsetX = Random.Range(0f, 100f);
        float offsetY = Random.Range(0f, 100f);

        //get position of tiles in level
        if(currentLevel!=null)
        foreach (var tile in currentLevel.Tiles)
        {
            tileAreaList.Add(tile.transform.position);
        }
        //get the min height for tiles to use the default texture
        foreach (var terrainLayer in terrainLayerList)
        {
            if (terrainLayer.modifier == ETerrainLayerModifier.Height)
            {
                minHeightForLevelArea = terrainLayer.value/ initialHeight + 0.001f;
            }
        }
        //create height map
        for (int y = 0; y < mapResolution; y++)
        {
            for (int x = 0; x < mapResolution; x++)
            {
                //needed to calc distance radius of tiles
                Vector3 terrainPointWorldPosition = new Vector3
                (
                    (float)x / (mapResolution - 1) * terrainSize.x + terrainPos.x,
                    0,
                    (float)y / (mapResolution - 1) * terrainSize.z + terrainPos.z
                );
                //use perlin noise for the hills
                float perlinNoiseVal = hillSlopes.Evaluate
                (
                    Mathf.PerlinNoise
                    (
                        (float)x / mapResolution * hillMultiplier + offsetX,
                        (float)y / mapResolution * hillMultiplier + offsetY
                    )
                );
                float finalHeight = perlinNoiseVal;

                //check if near tile area
                foreach (var tileArea in tileAreaList)
                {
                    float distance = Vector3.Distance(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z), new Vector3(tileArea.x, 0, tileArea.z));
                    if (distance < tileRadius)
                    {
                        //smooth out level area for better transition
                        float falloff = 1f - (distance / tileRadius);
                        float t = falloff * falloff * (3f - 2f * falloff);
                        finalHeight = Mathf.Lerp(finalHeight, 0f, t);
                        //create bump map on tile terrain
                        if (finalHeight < minHeightForLevelArea)
                        {
                            finalHeight = Random.Range(minHeightForLevelArea - 0.001f, minHeightForLevelArea + 0.01f);
                            //finalHeight = minHeightForLevelArea;
                        }
                    }
                }
                heightMap[y, x] = finalHeight * initialHeight / terrainData.size.y;
            }
        }
        terrainData.SetHeights(0, 0, heightMap);
    }
    float CreateCriticalPathRoad(int x, int y)
    {
        //TODO not working needs more testing
        if (currentLevel == null || currentCriticalPath.tiles == null)
        {
            return 0f;
        }
        float pathRadius = 2f;
        TerrainData terrainData = terrainDictionary[currentLevelType].terrainData;
        int mapResolution = terrainData.heightmapResolution;
        Vector3 terrainPos = terrainDictionary[currentLevelType].transform.position;
        Vector3 terrainSize = terrainData.size;

        //get critical path tiles
        List<Vector3> tileAreaList = new List<Vector3>();
        List<LevelTile> criticalPathTiles = new List<LevelTile>();
        criticalPathTiles.AddRange(currentLevel.Tiles.Take(currentCriticalPath.tiles.Count));
        foreach (var tile in criticalPathTiles)
        {
            tileAreaList.Add(tile.transform.position);
        }
        //needed to calc distance radius of tiles
        Vector3 terrainPointWorldPosition = new Vector3
        (
            (float)x / (mapResolution - 1) * terrainSize.x + terrainPos.x,
            0,
            (float)y / (mapResolution - 1) * terrainSize.z + terrainPos.z
        );
        foreach (var tileArea in tileAreaList)
        {
            float distance = Vector3.Distance(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z), new Vector3(tileArea.x, 0, tileArea.z));
            if (distance < pathRadius)
            {
                return 1f;
            }
            
        }
        return 0f;

    }
    void LoadTerrainTextures()
    {
        TerrainData terrainData = terrainDictionary[currentLevelType].terrainData;

        terrainData.terrainLayers = new TerrainLayer[0];//clear layers

        //add new layers
        List<TerrainLayer> layerList = new List<TerrainLayer>();
        foreach (var layer in terrainLayerList)
        {
            layerList.Add(layer.terrainLayer);

        }
        terrainData.terrainLayers = layerList.ToArray();
        
        //TODO loop threw each layer and blend textutres: example l1=0.1f l2=0.8f l3=0.1f
        //paint terrain 
        float[,,] splatmapData = new float[terrainData.alphamapWidth, terrainData.alphamapHeight, layerList.Count];
        for (int y = 0; y < terrainData.alphamapHeight; y++)
        {
            for (int x = 0; x < terrainData.alphamapWidth; x++)
            {
                foreach (var terrainLayer in terrainLayerList)
                {
                    switch (terrainLayer.modifier)
                    {
                        case ETerrainLayerModifier.Main://default texture
                            {
                                splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = 1f;
                            }
                            break;
                        case ETerrainLayerModifier.Height:
                            {
                                float yCord = (float)y / ((float)terrainData.alphamapHeight + 1);
                                float xCord = (float)x / ((float)terrainData.alphamapWidth + 1);
                                float heightVal = terrainData.GetHeight(Mathf.RoundToInt(yCord * terrainData.heightmapResolution), Mathf.RoundToInt(xCord * terrainData.heightmapResolution));   
                                if (heightVal <= terrainLayer.value)
                                {
                                    splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = Mathf.InverseLerp(1f, 0f, heightVal)+0.4f;//0.5f;
                                }     
                            }
                            break;
                        case ETerrainLayerModifier.Slope:
                            {
                                float yCord = (float)y / ((float)terrainData.alphamapHeight+1);
                                float xCord = (float)x / ((float)terrainData.alphamapWidth+1);
                                float steepnessVal = terrainData.GetSteepness(yCord, xCord);
                                if (terrainLayer.value <= steepnessVal)
                                {
                                    float layerWeight = Mathf.Clamp01( steepnessVal- terrainLayer.value);
                                    splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = layerWeight;
                                }
                            }
                            break;
                        case ETerrainLayerModifier.CriticalPath:
                            {
                                splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = CreateCriticalPathRoad(x, y);
                            }
                            break;
                        case ETerrainLayerModifier.MAX:
                            break;
                        default:
                            break;
                    }
                }
            }
        }
        terrainData.SetAlphamaps(0, 0, splatmapData);
        terrainDictionary[currentLevelType].Flush();
    }
    void LoadTerrainAssests2()
    {
        List<SEnviromentTerrainData> enviromentTerrainDatas = new List<SEnviromentTerrainData>();
        List<TreePrototype> treeProtoList = new List<TreePrototype>();
        foreach (var envAssest in enviromentDataList)
        {
            SEnviromentTerrainData data = new SEnviromentTerrainData();
            TreePrototype treePrototype = new TreePrototype();
            treePrototype.prefab = envAssest.enviromentPrefab;
            data.treeInstance = new TreeInstance();
            data.numbToSpawn = Random.Range(envAssest.minSpawnNumber, envAssest.maxSpawnNumber + 1);
            float scale = Random.Range(envAssest.minScale, envAssest.maxScale);
            data.treeInstance.widthScale = scale;
            data.treeInstance.heightScale = scale;
           
            treeProtoList.Add(treePrototype);
            data.treeInstance.prototypeIndex= treeProtoList.Count() - 1;
            enviromentTerrainDatas.Add(data);
        }
       
        TerrainData terrainData = terrainDictionary[currentLevelType].terrainData;
        terrainData.treePrototypes = new TreePrototype[0];//clear layers
        terrainData.treePrototypes = treeProtoList.ToArray();
        
        int mapResolution = terrainData.heightmapResolution;

        for (int y = 0; y < mapResolution; y++)
        {
            for (int x = 0; x < mapResolution; x++)
            {
                if (Random.Range(0, 100) <= 30)//TODO don't hardcode 30
                {
                    int envIndex = Random.Range(0, enviromentTerrainDatas.Count);
                    SEnviromentTerrainData data = enviromentTerrainDatas[envIndex];
                    float height = terrainData.GetHeight(x / mapResolution, y / mapResolution);
                    data.treeInstance.position = new Vector3(x / mapResolution, height, y / mapResolution);
                    enviromentTerrainDatas[envIndex] = data;
                    //terrainData.SetTreeInstance(data.treeInstance.prototypeIndex,data.treeInstance);
                }
            }
        }
    }
    void LoadTerrainAssests()
    {
        GameObject enviromentContainer = new GameObject("Enviroment Container");

        List<Vector3> tileAreaList = new List<Vector3>();
        //TODO place terrain assests from SO and check distance between objects to avoid overlap, check slope and check level dimentions
        if (enviromentDataList.Count <= 0 )
            return;
        enviromentContainer.transform.SetParent(terrainDictionary[currentLevelType].transform);
        //get position of tiles in level
        if (currentLevel != null)
        {
            foreach (var tile in currentLevel.Tiles)
            {
                tileAreaList.Add(tile.transform.position);
            }
        } 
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
                    worldPos = new Vector3(xPOS, transform.position.y, ZPOS);
                    positionIsValid = CheckDistanceBetweenObjects(worldPos);
                    if (positionIsValid)
                    {
                        foreach (var tile in tileAreaList)
                        {
                            positionIsValid = CheckDistanceBetweenObjectAndTiles(tile, worldPos);
                            if (!positionIsValid)
                            {
                                break;
                            }
                        }
                    }  
                    attempts++;
                } while (!positionIsValid && attempts < maxAttempts);
                GameObject envObject = Instantiate(enviromentPrefab, worldPos, Quaternion.identity, transform);
                envObject.transform.SetParent(enviromentContainer.transform);
                placedObjectList.Add(envObject);
                placedObjectList[^1].transform.localScale = Vector3.one * Random.Range(envData.minScale, envData.maxScale);
                placedObjectList[^1].transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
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
    bool CheckDistanceBetweenObjectAndTiles(Vector3 tilePOS, Vector3 objectToCheckPOS)
    {
        bool validPOS = true;
        if (Vector3.Distance(tilePOS, objectToCheckPOS) < levelTileRadius)
        {
            validPOS = false;
        }
        return validPOS;
    }
}
//ref PerlinNoise guide: https://www.youtube.com/watch?v=1qSjCu8av7Q&t=1s