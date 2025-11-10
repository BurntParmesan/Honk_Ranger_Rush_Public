
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

// File Created: 25/10/25
// Author: Filipe Botelho
// This file will generate the terrain for the levels depending on the level type and biome
//
// Ver. 0.01
// 30/10/27: Filipe B
// + disable selection of terrain in editor to make it easier to... edit
//
// Ver. 0.02
// 30/10/27: Filipe B
// + CalculateForbiddenZone() and CheckForbinddenZone() added to place object closer to the level
// + SpawnBoundaryShrubbery() place shrubbery near level
//TODO more comments
//TODO LoadTerrainAssests create multi thread for check distances: check asset, check tile and check heigh/slop on each thread. create pause until all 3 are done or if any return false
//TODO multi-thread thread for texture and thread for LoadTerrainAssests
[System.Serializable]
public struct STerrainData
{
    [SerializeField] public List<ENodeType> nodeTypeList;
    [SerializeField] public EBiome biome;
    [SerializeField] public GameObject terrainPrefab;
    [SerializeField] public TerrainScriptableObject terrainScriptableObject;
}
[System.Serializable]
public struct STerrainEnviroment
{
    [SerializeField] public GameObject enviromentPrefab;
    [Range(0, 100)]
    [SerializeField] public int probabilityWeight;
    [Range(0, 10)]
    [SerializeField] public float minScale;
    [Range(0, 10)]
    [SerializeField] public float maxScale;
}
[System.Serializable]
public struct STerrainUniqueEnviroment
{
    [SerializeField] public GameObject enviromentPrefab;
    [Range(0, 100)]
    [SerializeField] public int probabilityWeight;
    [Range(0, 10)]
    [SerializeField] public float minScale;
    [Range(0, 10)]
    [SerializeField] public float maxScale;
    [HideInInspector]public float radius;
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
        public float radius;
        public int probabilityWeight;
    }
    struct SProceduralData
    {
        public float x;
        public float y;
        public float offsetX;
        public float offsetY;
        public List<Vector3> avoidAreaList;//Level tiles, needed for CreateHillsAndBumpMap
        public Dictionary<Vector3,float> placedObjectDictionary; //objects on terrain
        public float initialHeight;
        public float minHeightForLevelArea;
        public List<TerrainLayer> layerList;
        public List<SEnviromentTerrainData> enviromentTerrainData;
    }
    struct STileArea
    {
        public Vector3 center { get; set; }
        public Vector3 frontLeftCorner { get; set; }
        public Vector3 frontRightCorner { get; set; }
        public Vector3 backLeftCorner { get; set; }
        public Vector3 backRightCorner { get; set; }
    }
    //REF tuples :D
    //(int x, int y, float offsetX, float offsetY, List<Vector3> tileAreaList, float initialHeight, float minHeightForLevelArea) ProceduralData;
    [SerializeField] List<STerrainData> terrainDataList = new List<STerrainData>();
    //Dictionary<ENodeType, Terrain> terrainDictionary = new Dictionary<ENodeType, Terrain>();
    List<STerrainLayerData> terrainLayerList = new List<STerrainLayerData>();
    List<STerrainEnviroment> enviromentDataList = new List<STerrainEnviroment>();
    List<STerrainUniqueEnviroment> uniqueEnviromentList = new List<STerrainUniqueEnviroment>();
    List<SDecorativeProps> decorativePropsList = new List<SDecorativeProps>();
    List<STerrainEnviroment> boundaryShrubberyDataList = new List<STerrainEnviroment>();
    List<STileArea> forbiddenZoneList = new List<STileArea>();
    
    ENodeType currentLevelType;
    Level currentLevel;
    SBranch currentCriticalPath;
    float hillMultiplier;
    AnimationCurve hillSlopes;
    int mapResolution;
    int enviromentDensity;
    int decorativePropsDensity;
    int uniqueAssetProbability;
    GameObject uniqueTerrainObjectContainer;
    GameObject decorativePropsTerrainObjectContainer;
    GameObject boundaryShrubberyTerrainObjectContainer;
    Terrain currentTerrain;
    public float yTerrainPOS = -1.42f;

    public void Init(EBiome biome, ENodeType nodeType, Level level=null, SBranch criticalPath=new SBranch(), bool loadTerrain=true)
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
        enviromentDensity=data.enviromentDensity;
        uniqueEnviromentList=data.uniqueEnviromentData;
        uniqueAssetProbability = data.uniqueAssetProbability;
        decorativePropsList = data.decorativePropsData;
        decorativePropsDensity = data.decorativePropsDensity;
        boundaryShrubberyDataList = data.boundaryShrubberyData;
        foreach (var terrainType in terrainDataList)
        {
            Terrain terrainToInsert;
            if (terrainType.terrainPrefab.TryGetComponent<Terrain>(out terrainToInsert))
            {
                foreach (var node in terrainType.nodeTypeList)
                {
                    if (node == nodeType && biome == terrainType.biome)
                    {
                        currentTerrain = terrainToInsert;
                        break;
                    } 
                }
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
        List<TerrainScriptableObject> listToPickFrom = new List<TerrainScriptableObject>();
        foreach (var data in terrainDataList)
        {
            if (data.biome == biome && data.nodeTypeList.Contains(nodeType))
            {
                listToPickFrom.Add(data.terrainScriptableObject);
            }
        }
        if (listToPickFrom != null || listToPickFrom.Count > 0)
        {
            return listToPickFrom[Random.Range(0, listToPickFrom.Count)];
        }
        return null;
    }
    void LoadTerrain()
    {
        Vector3 terrainSize = currentTerrain.terrainData.size;
        Vector3 terrainPOS = new Vector3(-terrainSize.x / 2, yTerrainPOS, -terrainSize.z / 2);
        currentTerrain.transform.position = terrainPOS;
        
        GameObject terrainObject=Instantiate(currentTerrain, terrainPOS, Quaternion.identity).gameObject;
        #if UNITY_EDITOR
        SceneVisibilityManager.instance.DisablePicking(terrainObject, true);
        #endif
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
                ProceduralLevelTerrainGenerator();
                break;
            case ENodeType.Rest:
                LoadTerrain();
                LoadTerrainTextures();
                break;
            case ENodeType.Boss:
                LoadTerrain();
                LoadTerrainTextures();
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
    void ProceduralLevelTerrainGenerator()
    {
        SProceduralData proceduralData = new SProceduralData();
        TerrainData terrainData = currentTerrain.terrainData;
        mapResolution = terrainData.heightmapResolution;

        //*****CreateHillsAndBumpMap*****//
        float[,] heightMap = new float[mapResolution, mapResolution];
        proceduralData.initialHeight = 20f;
        //offset to randomize perline noise seed
        proceduralData.offsetX = Random.Range(0f, 100f);
        proceduralData.offsetY = Random.Range(0f, 100f);
        //*****LoadTerrainTextures*****//
        proceduralData.layerList = new List<TerrainLayer>();
        terrainData.terrainLayers = new TerrainLayer[0];//clear layers
        //*****TerrainAssets*****//
        List<TreeInstance> treeInstanceList = new List<TreeInstance>();
        List<TreePrototype> treeProtoList = new List<TreePrototype>();
        proceduralData.placedObjectDictionary = new Dictionary<Vector3, float>();
        if (enviromentDataList != null || enviromentDataList.Count > 0)
        {
            proceduralData.enviromentTerrainData = new List<SEnviromentTerrainData>();
            //terrainData.treePrototypes = new TreePrototype[0];//clear layers
            foreach (var envAssest in enviromentDataList)
            {
                SEnviromentTerrainData data = new SEnviromentTerrainData();
                TreePrototype treePrototype = new TreePrototype();
                if (envAssest.enviromentPrefab == null)
                    continue;
                treePrototype.prefab = envAssest.enviromentPrefab;
                data.treeInstance = new TreeInstance();
                float scale = Random.Range(envAssest.minScale, envAssest.maxScale);
                data.treeInstance.widthScale = scale;
                data.treeInstance.heightScale = scale;
                data.probabilityWeight = envAssest.probabilityWeight;
                treeProtoList.Add(treePrototype);
                data.treeInstance.prototypeIndex = treeProtoList.Count() - 1;
                data.radius = CalculatePrefabSize(envAssest.enviromentPrefab).x;
                proceduralData.enviromentTerrainData.Add(data);
            } 
        }
        if (treeProtoList!=null || treeProtoList.Count>0)
            terrainData.treePrototypes = treeProtoList.ToArray();
        if (uniqueEnviromentList != null || uniqueEnviromentList.Count > 0)
        {
            uniqueTerrainObjectContainer = new GameObject("UniqueTerrainContainer");
            //get the radius of the unique asset
            for (int i = 0; i < uniqueEnviromentList.Count; i++)
            {
                STerrainUniqueEnviroment data = new STerrainUniqueEnviroment();
                data.radius = CalculatePrefabSize(uniqueEnviromentList[i].enviromentPrefab).x;
                data.probabilityWeight = uniqueEnviromentList[i].probabilityWeight;
                data.minScale = uniqueEnviromentList[i].minScale;
                data.maxScale = uniqueEnviromentList[i].maxScale;
                data.enviromentPrefab = uniqueEnviromentList[i].enviromentPrefab;
                uniqueEnviromentList[i] = data;
            }
        }

        if (decorativePropsList != null || decorativePropsList.Count > 0)
        {
            decorativePropsTerrainObjectContainer = new GameObject("DecorativePropsTerrainContainer");
        }
        if (boundaryShrubberyDataList != null || boundaryShrubberyDataList.Count > 0)
        {
            boundaryShrubberyTerrainObjectContainer = new GameObject("BoundaryShrubberyTerrainContainer");
        }
        //get the min height for tiles to use the default texture
        foreach (var terrainLayer in terrainLayerList)
        {
            if (terrainLayer.modifier == ETerrainLayerModifier.Height)
            {
                proceduralData.minHeightForLevelArea = terrainLayer.value / proceduralData.initialHeight + 0.001f;
            }
            proceduralData.layerList.Add(terrainLayer.terrainLayer);
        }    
        //add new layers
        terrainData.terrainLayers = proceduralData.layerList.ToArray();
        //get position of tiles in level
        proceduralData.avoidAreaList = new List<Vector3>();
        if (currentLevel != null)
            foreach (var tile in currentLevel.Tiles)
            {
                proceduralData.avoidAreaList.Add(tile.transform.position);
                CalculateForbiddenZone(tile);
            }

        //Create terrain hills and bumpmap before textures and assets
        for (int y = 0; y < mapResolution; y++)
        {
            for (int x = 0; x < mapResolution; x++)
            {
                proceduralData.x = x;
                proceduralData.y = y;
                CreateHillsAndBumpMap(ref heightMap, proceduralData);
            }
        }
        terrainData.SetHeights(0, 0, heightMap);

        //load textures and assets
        float[,,] splatmapData = new float[terrainData.alphamapWidth, terrainData.alphamapHeight, terrainLayerList.Count];
        for (float y = 0; y < terrainData.alphamapHeight; y++)
        {
            for (float x = 0; x < terrainData.alphamapWidth; x++)
            {
                proceduralData.x = x;
                proceduralData.y = y;
                LoadTerrainTextures(ref splatmapData, proceduralData);
                if (proceduralData.x < mapResolution && proceduralData.y < mapResolution)
                {
                    LoadTerrainAssests(ref treeInstanceList, proceduralData);
                    SpawnBoundaryShrubbery(proceduralData);
                }
                    
            }
        }
        terrainData.SetAlphamaps(0, 0, splatmapData);
        terrainData.SetTreeInstances(treeInstanceList.ToArray(), true);
        NewCreateCriticalPathRoad();
        currentTerrain.Flush();
        
    }
    void CreateHillsAndBumpMap()
    {
        float tileRadius = 50f;
        float initialHeight = 20f;
        float minHeightForLevelArea = 0f;
        TerrainData terrainData = currentTerrain.terrainData;
        int mapResolution = terrainData.heightmapResolution;
        Vector3 terrainPos = currentTerrain.transform.position;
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
    void CreateHillsAndBumpMap(ref float[,] heightMap, SProceduralData proceduralData)
    {
        float avoidAreaRadius = 50f;//TODO scale with level tile scale
        Vector3 terrainPos = currentTerrain.transform.position;
        Vector3 terrainSize = currentTerrain.terrainData.size;
        //create height map
        //needed to calc distance radius of tiles
        Vector3 terrainPointWorldPosition = new Vector3
        (
            proceduralData.x / (mapResolution - 1) * terrainSize.x + terrainPos.x,
            0,
            proceduralData.y / (mapResolution - 1) * terrainSize.z + terrainPos.z
        );
        //use perlin noise for the hills
        float perlinNoiseVal = hillSlopes.Evaluate
        (
            Mathf.PerlinNoise
            (
                proceduralData.x / mapResolution * hillMultiplier + proceduralData.offsetX,
                proceduralData.y / mapResolution * hillMultiplier + proceduralData.offsetY
            )
        );
        float finalHeight = perlinNoiseVal;

        //check if near tile area
        //TODO fix CheckForbinddenZone to work with better transition
        //float distance = CheckForbinddenZone(terrainPointWorldPosition, avoidAreaRadius, ref inTheRadius, ref inTheZone);
        //if (inTheRadius)
        //{
        //    //smooth out level area for better transition
        //    float falloff = 1f - (distance / avoidAreaRadius);
        //    float t = falloff * falloff * (3f - 2f * falloff);
        //    finalHeight = Mathf.Lerp(finalHeight, 0f, t);
        //    //create bump map on tile terrain
        //    if (finalHeight < proceduralData.minHeightForLevelArea)
        //    {
        //        finalHeight = Random.Range(proceduralData.minHeightForLevelArea - 0.001f, proceduralData.minHeightForLevelArea + 0.01f);
        //        //finalHeight = minHeightForLevelArea;
        //    }
        //}
        foreach (var tileArea in proceduralData.avoidAreaList)
        {
            float distance = Vector3.Distance(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z), new Vector3(tileArea.x, 0, tileArea.z));
            if (distance < avoidAreaRadius)
            {
                //smooth out level area for better transition
                float falloff = 1f - (distance / avoidAreaRadius);
                float t = falloff * falloff * (3f - 2f * falloff);
                finalHeight = Mathf.Lerp(finalHeight, 0f, t);
                //create bump map on tile terrain
                if (finalHeight < proceduralData.minHeightForLevelArea)
                {
                    finalHeight = Random.Range(proceduralData.minHeightForLevelArea - 0.001f, proceduralData.minHeightForLevelArea + 0.01f);
                    //finalHeight = minHeightForLevelArea;
                }
            }
        }
        heightMap[(int)proceduralData.y, (int)proceduralData.x]=(finalHeight * proceduralData.initialHeight / currentTerrain.terrainData.size.y); 
    }
    float CreateCriticalPathRoad(int x, int y)
    {
        //TODO not working needs more testing
        if (currentLevel == null || currentCriticalPath.tiles == null)
        {
            return 0f;
        }
        float pathRadius = 2f;
        TerrainData terrainData = currentTerrain.terrainData;
        int mapResolution = terrainData.heightmapResolution;
        Vector3 terrainPos = currentTerrain.transform.position;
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
    void NewCreateCriticalPathRoad()
    {
        //TODO not working needs more testing
        if (currentLevel == null || currentCriticalPath.tiles == null)
        {
            return;
        }
        //get critical path tiles
        List<LevelTile> criticalPathTiles = new List<LevelTile>();
        criticalPathTiles.AddRange(currentLevel.Tiles.Take(currentCriticalPath.tiles.Count));
        foreach (var tile in criticalPathTiles)
        {

            //TODO create spline between points and paint
            if (tile.GetNorthSide() == ETileJointType.TileToTile)
            {
                //paint center to north
                Vector3 endPOS = new Vector3();
                endPOS.y = tile.transform.position.y;

                endPOS.z = tile.transform.position.z + (tile.TileSize / 2);
                endPOS.x = tile.transform.position.x;
                PaintPathBetweenPoints(tile.transform.position, endPOS,3,5f,1f);
            }
            if (tile.GetSouthSide() == ETileJointType.TileToTile)
            {
                //paint center to south
                Vector3 endPOS = new Vector3();
                endPOS.y = tile.transform.position.y;

                endPOS.z = tile.transform.position.z - (tile.TileSize / 2);
                endPOS.x = tile.transform.position.x;
                PaintPathBetweenPoints(tile.transform.position, endPOS, 3, 3f, 1f);
            }
            if (tile.GetEastSide() == ETileJointType.TileToTile )
            {
                //paint center to east
                Vector3 endPOS = new Vector3();
                endPOS.y = tile.transform.position.y;

                endPOS.x = tile.transform.position.x - (tile.TileSize / 2);
                endPOS.z = tile.transform.position.z;
                PaintPathBetweenPoints(tile.transform.position, endPOS, 3, 3f, 1f);
            }
            if (tile.GetWestSide() == ETileJointType.TileToTile)
            {
                //paint center to west
                Vector3 endPOS = new Vector3();
                endPOS.y = tile.transform.position.y;

                endPOS.x = tile.transform.position.x - (tile.TileSize / 2);
                endPOS.z = tile.transform.position.z;
                PaintPathBetweenPoints(tile.transform.position, endPOS, 3, 3f, 1f);
            }
            //PaintDirtRoad(tile.transform.position);
        }
    }
    void LoadTerrainTextures()
    {
        TerrainData terrainData = currentTerrain.terrainData;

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
                                //TODO fix coords
                                //splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = CreateCriticalPathRoad(x, y);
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
        currentTerrain.Flush();
    }
    void LoadTerrainTextures(ref float[,,] splatmapData, SProceduralData proceduralData)
    {
        //TODO loop threw each layer and blend textutres: example l1=0.1f l2=0.8f l3=0.1f
        //paint terrain 
        foreach (var terrainLayer in terrainLayerList)
        {
            switch (terrainLayer.modifier)
            {
                case ETerrainLayerModifier.Main://default texture
                    {
                        splatmapData[(int)proceduralData.x, (int)proceduralData.y, proceduralData.layerList.IndexOf(terrainLayer.terrainLayer)] = 1f;
                    }
                    break;
                case ETerrainLayerModifier.Height:
                    {
                        float yCord = proceduralData.y / ((float)currentTerrain.terrainData.alphamapHeight + 1);
                        float xCord = proceduralData.x / ((float)currentTerrain.terrainData.alphamapWidth + 1);
                        float heightVal = currentTerrain.terrainData.GetHeight
                        (
                            Mathf.RoundToInt(yCord * currentTerrain.terrainData.heightmapResolution), 
                            Mathf.RoundToInt(xCord * currentTerrain.terrainData.heightmapResolution)
                        );
                        if (heightVal <= terrainLayer.value)
                        {
                            splatmapData[(int)proceduralData.x, (int)proceduralData.y, proceduralData.layerList.IndexOf(terrainLayer.terrainLayer)] = Mathf.InverseLerp(1f, 0f, heightVal) + 0.4f;//0.5f;
                        }
                    }
                    break;
                case ETerrainLayerModifier.Slope:
                    {
                        float yCord = proceduralData.y / ((float)currentTerrain.terrainData.alphamapHeight + 1);
                        float xCord = proceduralData.x / ((float)currentTerrain.terrainData.alphamapWidth + 1);
                        float steepnessVal = currentTerrain.terrainData.GetSteepness(yCord, xCord);
                        if (terrainLayer.value <= steepnessVal)
                        {
                            float layerWeight = Mathf.Clamp01(steepnessVal - terrainLayer.value);
                            splatmapData[(int)proceduralData.x, (int)proceduralData.y, proceduralData.layerList.IndexOf(terrainLayer.terrainLayer)] = layerWeight;
                        }
                    }
                    break;
                case ETerrainLayerModifier.CriticalPath:
                    {
                        //TODO fix coords
                        //splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = CreateCriticalPathRoad(x, y);
                    }
                    break;
                case ETerrainLayerModifier.MAX:
                    break;
                default:
                    break;
            }
        }
        
    }
    void LoadTerrainAssests()
    {
        if(enviromentDataList == null || enviromentDataList.Count<=0)
        { return; }
        List<SEnviromentTerrainData> enviromentTerrainDatas = new List<SEnviromentTerrainData>();
        List<TreePrototype> treeProtoList = new List<TreePrototype>();
        List<TreeInstance> treeInstanceList = new List<TreeInstance>();
        foreach (var envAssest in enviromentDataList)
        {
            SEnviromentTerrainData data = new SEnviromentTerrainData();
            TreePrototype treePrototype = new TreePrototype();
            treePrototype.prefab = envAssest.enviromentPrefab;
            data.treeInstance = new TreeInstance();
            float scale = Random.Range(envAssest.minScale, envAssest.maxScale);
            data.treeInstance.widthScale = scale;
            data.treeInstance.heightScale = scale;
           
            treeProtoList.Add(treePrototype);
            data.treeInstance.prototypeIndex= treeProtoList.Count() - 1;
            enviromentTerrainDatas.Add(data);
        }
       
        TerrainData terrainData = currentTerrain.terrainData;
        terrainData.treePrototypes = new TreePrototype[0];//clear layers
        terrainData.treePrototypes = treeProtoList.ToArray();
        
        int mapResolution = terrainData.heightmapResolution;

        for (float y = 0; y < mapResolution; y++)
        {
            for (float x = 0; x < mapResolution; x++)
            {
                if (Random.Range(0, 100) <= 1)//TODO don't hardcode 30
                {
                    int envIndex = Random.Range(0, enviromentTerrainDatas.Count);
                    SEnviromentTerrainData data = enviromentTerrainDatas[envIndex];
                    float height = terrainData.GetHeight((int)x, (int)y);
                    float terrainHeight = currentTerrain.SampleHeight(new Vector3(x / mapResolution, 0, y / mapResolution));
                    data.treeInstance.position = new Vector3(x / mapResolution, height, y / mapResolution);
                    enviromentTerrainDatas[envIndex] = data;
                    treeInstanceList.Add(data.treeInstance);
                }
            }
        }
        terrainData.SetTreeInstances(treeInstanceList.ToArray(), true);
        currentTerrain.Flush();
    }
    void LoadTerrainAssests(ref List<TreeInstance> treeInstanceList, SProceduralData proceduralData)
    {
        bool spawnEnviromentAsset = (Random.Range(0, 1000) <= enviromentDensity);
        bool spawnDecoProp = (Random.Range(0, 1000) <= decorativePropsDensity);
        Vector3 terrainPointWorldPosition = new Vector3();
        float height = 0;

        //check if valid location
        if (spawnDecoProp || spawnEnviromentAsset)
        {
            //check if near avoid area
            bool inTheRadius = false;
            bool inTheZone = false;
            float avoidAreaRadius = 15f;//for tiles TODO make it scale with tiles
            Vector3 terrainPos = currentTerrain.transform.position;
            Vector3 terrainSize = currentTerrain.terrainData.size;
            terrainPointWorldPosition = new Vector3
            (
                (float)proceduralData.x / (mapResolution - 1) * terrainSize.x + terrainPos.x,
                0,
                (float)proceduralData.y / (mapResolution - 1) * terrainSize.z + terrainPos.z
            );
            foreach (var (assetPOS, radius) in proceduralData.placedObjectDictionary)
            {
                float distance = Vector3.Distance(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z), new Vector3(assetPOS.x, 0, assetPOS.z));
                if (distance < radius)
                {
                    return;
                }
            }
            CheckForbinddenZone(terrainPointWorldPosition, avoidAreaRadius,ref inTheRadius, ref inTheZone);
            if (inTheZone)
                return;
            //foreach (var avoidArea in proceduralData.avoidAreaList)
            //{
            //    float distance = Vector3.Distance(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z), new Vector3(avoidArea.x, 0, avoidArea.z));
            //    if (distance < avoidAreaRadius)
            //    {
            //        return;
            //    }
            //}
            height = currentTerrain.terrainData.GetHeight((int)proceduralData.x, (int)proceduralData.y);
            //check for steepness and water to avoid spawning assests
            foreach (var terrainLayer in terrainLayerList)
            {
                switch (terrainLayer.modifier)
                {
                    case ETerrainLayerModifier.Height://avoid water
                        if (height <= terrainLayer.value)
                        {
                            return;
                        }
                        break;
                    case ETerrainLayerModifier.Slope://avoid intense slops
                        //float yCord = proceduralData.y / ((float)currentTerrain.terrainData.alphamapHeight + 1);
                        //float xCord = proceduralData.x / ((float)currentTerrain.terrainData.alphamapWidth + 1);
                        float yCord = proceduralData.x / mapResolution;
                        float xCord = proceduralData.y / mapResolution;
                        float steepnessVal = currentTerrain.terrainData.GetSteepness(yCord, xCord);
                        if (terrainLayer.value <= steepnessVal)
                        {
                            return;
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        if (spawnEnviromentAsset)
        {
            //spawn unique asset
            if (uniqueEnviromentList != null || uniqueEnviromentList.Count > 0)
            {
                //pick asset to spawn based off of probabilityWeight
                STerrainUniqueEnviroment uniqueEnvDataToUse = new STerrainUniqueEnviroment();
                int totalMainboundaryWeights = 0;
                Dictionary<STerrainUniqueEnviroment, int> uniqueAssetWeight = new Dictionary<STerrainUniqueEnviroment, int>();
                foreach (var uniqueEnvData in uniqueEnviromentList)
                {
                    totalMainboundaryWeights += uniqueEnvData.probabilityWeight;
                    uniqueAssetWeight.Add(uniqueEnvData, totalMainboundaryWeights);
                }
                int result = Random.Range(0, totalMainboundaryWeights + uniqueAssetProbability);
                if (result < totalMainboundaryWeights)
                {
                    foreach (var asset in uniqueAssetWeight)
                    {
                        if (result <= asset.Value)
                        {
                            uniqueEnvDataToUse = asset.Key;
                            break;
                        }

                    }
                   // float terrainHeight = currentTerrain.SampleHeight(terrainPointWorldPosition);
                    terrainPointWorldPosition.y = height + yTerrainPOS;//offset
                    GameObject envObject = Instantiate(uniqueEnvDataToUse.enviromentPrefab, terrainPointWorldPosition, Quaternion.identity, uniqueTerrainObjectContainer.transform);
                    envObject.transform.localScale = Vector3.one * Random.Range(uniqueEnvDataToUse.minScale, uniqueEnvDataToUse.maxScale);
                    envObject.transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
                    //add to list to avoid overlap
                    proceduralData.placedObjectDictionary.Add(terrainPointWorldPosition, uniqueEnvDataToUse.radius);
                    return;
                }
            }
            if (enviromentDataList != null || enviromentDataList.Count > 0)
            {
                //pick asset to spawn based off of probabilityWeight
                SEnviromentTerrainData envDataToUse = new SEnviromentTerrainData();
                int envIndex = 0;
                int totalMainboundaryWeights = 0;
                Dictionary<SEnviromentTerrainData, int> assetWeight = new Dictionary<SEnviromentTerrainData, int>();
                foreach (var envData in proceduralData.enviromentTerrainData)
                {
                    totalMainboundaryWeights += envData.probabilityWeight;
                    assetWeight.Add(envData, totalMainboundaryWeights);
                }
                int result = Random.Range(0, totalMainboundaryWeights);
                foreach (var asset in assetWeight)
                {
                    if (result <= asset.Value)
                    {
                        envDataToUse = asset.Key;
                        break;
                    }
                    envIndex++;
                }
                //REF//float terrainHeight = currentTerrain.SampleHeight(new Vector3(x / mapResolution, 0, y / mapResolution));
                envDataToUse.treeInstance.position = new Vector3(proceduralData.x / mapResolution, height, proceduralData.y / mapResolution);
                treeInstanceList.Add(envDataToUse.treeInstance);
                int prototypeIndex = envDataToUse.treeInstance.prototypeIndex;
                //add to list to avoid overlap
                proceduralData.placedObjectDictionary[terrainPointWorldPosition] = proceduralData.enviromentTerrainData[envIndex].radius;
            }

        }
        if (spawnDecoProp)
        {
            if (decorativePropsList != null || decorativePropsList.Count > 0)
            {
                //pick asset to spawn based off of probabilityWeight
                SDecorativeProps decoPropDataToUse = new SDecorativeProps();
                int envIndex = 0;
                int totalWeights = 0;
                Dictionary<SDecorativeProps, int> assetWeight = new Dictionary<SDecorativeProps, int>();
                foreach (var decoProp in decorativePropsList)
                {
                    totalWeights += decoProp.spawnProbabilityWeight;
                    assetWeight.Add(decoProp, totalWeights);
                }
                int result = Random.Range(0, totalWeights);
                foreach (var asset in assetWeight)
                {
                    if (result <= asset.Value)
                    {
                        decoPropDataToUse = asset.Key;
                        break;
                    }
                    envIndex++;
                }
                //float terrainHeight = currentTerrain.SampleHeight(terrainPointWorldPosition);
                terrainPointWorldPosition.y = height + yTerrainPOS;//offset
                GameObject envObject = Instantiate(decoPropDataToUse.propPrefab, terrainPointWorldPosition, Quaternion.identity, decorativePropsTerrainObjectContainer.transform);
                envObject.transform.localScale = Vector3.one * Random.Range(decoPropDataToUse.minScale, decoPropDataToUse.maxScale);
                envObject.transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
                //add to list to avoid overlap
                //proceduralData.avoidAreaDictionary.Add(terrainPointWorldPosition, uniqueEnvDataToUse.radius); not needed i think ...
            }
        }
    }

    private void SpawnBoundaryShrubbery(SProceduralData proceduralData)
    {
        bool inTheZone = false;
        bool inTheRadius = false;
        float boundaryShrubberyStart = 25f;
        Vector3 terrainPointWorldPosition = new Vector3();
        float height = 0;
        //check if near avoid area
        Vector3 terrainPos = currentTerrain.transform.position;
        Vector3 terrainSize = currentTerrain.terrainData.size;
        terrainPointWorldPosition = new Vector3
        (
            ((float)proceduralData.x / (mapResolution - 1) * terrainSize.x + terrainPos.x) ,
            0,
            (float)proceduralData.y / (mapResolution - 1) * terrainSize.z + terrainPos.z 
        );

        CheckForbinddenZone(terrainPointWorldPosition, boundaryShrubberyStart,ref inTheRadius,ref inTheZone);
        
        if (inTheRadius&&!inTheZone)
        {

            for (float z = 0; z < 1; z += .5f)
            {
                for (float x = 0; x < 1; x += .5f)
                {
                    height = currentTerrain.terrainData.GetHeight((int)proceduralData.x, (int)proceduralData.y);
                    //pick asset to spawn based off of probabilityWeight
                    STerrainEnviroment shrubberyDataToUse = new STerrainEnviroment();
                    int totalWeights = 0;
                    Dictionary<STerrainEnviroment, int> assetWeight = new Dictionary<STerrainEnviroment, int>();
                    foreach (var shrubbery in boundaryShrubberyDataList)
                    {
                        totalWeights += shrubbery.probabilityWeight;
                        assetWeight.Add(shrubbery, totalWeights);
                    }
                    int result = Random.Range(0, totalWeights);
                    foreach (var asset in assetWeight)
                    {
                        if (result <= asset.Value)
                        {
                            shrubberyDataToUse = asset.Key;
                            break;
                        }
                    }
                    //float terrainHeight = currentTerrain.SampleHeight(terrainPointWorldPosition);
                    terrainPointWorldPosition.y = height + yTerrainPOS;//offset
                    terrainPointWorldPosition.x += Random.Range(-x-.5f, x+.5f);
                    terrainPointWorldPosition.z += Random.Range(-z-.5f, z+.5f);
                    GameObject envObject = Instantiate(shrubberyDataToUse.enviromentPrefab, terrainPointWorldPosition, Quaternion.identity, boundaryShrubberyTerrainObjectContainer.transform);
                    envObject.transform.localScale = Vector3.one * Random.Range(shrubberyDataToUse.minScale, shrubberyDataToUse.maxScale);
                    envObject.transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
                }
            }
           

        }
    }
    void CalculateForbiddenZone(LevelTile tile)
    {
        //Vector3 tileSize = CalculatePrefabSize(tile.tile);
        float tileSize = tile.TileSize;
        float edgeDistanceZ = ((tileSize * 0.18f));
        float edgeDistanceX = ((tileSize * 0.18f));
        STileArea tileArea = new STileArea();
       
        Vector3 minPOS = tile.transform.position - (Vector3.one)*tileSize * 0.5f;
        Vector3 maxPOS = tile.transform.position + (Vector3.one) * tileSize * 0.5f;
        tileArea.center = tile.transform.position;
        tileArea.frontLeftCorner = new Vector3(minPOS.x, minPOS.y, minPOS.z);
        tileArea.frontRightCorner = new Vector3(maxPOS.x, minPOS.y, minPOS.z);
        tileArea.backLeftCorner = new Vector3(minPOS.x, minPOS.y, maxPOS.z);
        tileArea.backRightCorner = new Vector3(maxPOS.x, minPOS.y, maxPOS.z);
        forbiddenZoneList.Add(tileArea);
    }
    float CheckForbinddenZone(Vector3 positionToCheck, float radius, ref bool inTheRadius,ref bool inTheZone)
    {
        float offset = .2f;
        float distance=0f;
        foreach (var forbiddenZone in forbiddenZoneList)
        {
            distance = Vector3.Distance(new Vector3(positionToCheck.x, 0, positionToCheck.z), new Vector3(forbiddenZone.center.x, 0, forbiddenZone.center.z));
            if (distance < radius)
            {
                inTheRadius = true;
                if
                (
                    positionToCheck.x >= forbiddenZone.frontLeftCorner.x - offset &&
                    positionToCheck.x <= forbiddenZone.frontRightCorner.x + offset &&
                    positionToCheck.z >= forbiddenZone.frontLeftCorner.z - offset &&
                    positionToCheck.z <= forbiddenZone.backLeftCorner.z + offset
                )
                {
                    inTheZone = true;
                    break;
                } 
            }
        }
        return distance;
    }
    Vector3 CalculatePrefabSize(GameObject objectToCalc)
    {
        Vector3 size = new Vector3();
        GameObject tempGO = Instantiate(objectToCalc, transform.position, objectToCalc.transform.rotation);
        Renderer prefabRenderer = tempGO.GetComponentInChildren<Renderer>();
        size = prefabRenderer.bounds.size;
        Destroy(tempGO);
        return size;
    }

    //TODO TESTING
    void PaintPathBetweenPoints(Vector3 startWorld, Vector3 endWorld, int texIndex, float size, float opacity)
    {
        TerrainData terrainData = currentTerrain.terrainData;
        int alphamapWidth = terrainData.alphamapWidth;
        int alphamapHeight = terrainData.alphamapHeight;
        int numTextures = terrainData.terrainLayers.Length;

        Vector3 terrainLocalPos = currentTerrain.transform.InverseTransformPoint(startWorld);
        int startX = (int)(terrainLocalPos.x / terrainData.size.x * terrainData.alphamapWidth);
        int startY = (int)(terrainLocalPos.z / terrainData.size.z * terrainData.alphamapHeight);

        Vector3 terrainLocalPos2 = currentTerrain.transform.InverseTransformPoint(endWorld);
        int endX = (int)(terrainLocalPos2.x / terrainData.size.x * terrainData.alphamapWidth);
        int endY = (int)(terrainLocalPos2.z / terrainData.size.z * terrainData.alphamapHeight);

        int steps = Mathf.Max(Mathf.Abs(startX - endX), Mathf.Abs(startY - endY));
        float brushPixelRadius = size * (alphamapWidth / terrainData.size.x);
        float[,,] alphamapData = terrainData.GetAlphamaps(0, 0, alphamapWidth, alphamapHeight);
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            int currentX = Mathf.FloorToInt(Mathf.Lerp(startX, endX, t));
            int currentY = Mathf.FloorToInt(Mathf.Lerp(startY, endY, t));
            ApplyBrush(currentX, currentY, brushPixelRadius, texIndex, opacity, alphamapData, alphamapWidth, alphamapHeight, numTextures);
        }
        terrainData.SetAlphamaps(0, 0, alphamapData);
    }
    //TODO TESTING
    void ApplyBrush(int centerX, int centerY, float radius, int texIndex, float opacity, float[,,] mapData, int width, int height, int layers)
    {
        int minX = Mathf.Max(0, Mathf.FloorToInt(centerX - radius));
        int maxX = Mathf.Min(width, Mathf.CeilToInt(centerX + radius));
        int minY = Mathf.Max(0, Mathf.FloorToInt(centerY - radius));
        int maxY = Mathf.Min(height, Mathf.CeilToInt(centerY + radius));

        for (int y = minY; y < maxY; y++)
        {
            for (int x = minX; x < maxX; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centerX, centerY));
                float falloff = Mathf.Clamp01(1f - (dist / (radius / currentTerrain.terrainData.size.x * currentTerrain.terrainData.alphamapWidth)));
                float paintAmount = opacity * falloff;

                if (dist <= radius)
                {
                    for (int i = 0; i < layers; i++)
                    {
                        if (i == texIndex)
                        {
                            mapData[y, x, i] = Mathf.Lerp(mapData[y, x, i], 1f, paintAmount);
                        }
                        else
                        {
                            mapData[y, x, i] = Mathf.Lerp(mapData[y, x, i], 0f, paintAmount);
                        }
                    }
                    float sum = 0;
                    for (int i = 0; i < layers; i++)
                    {
                        sum += mapData[y, x, i];
                    }
                    for (int i = 0; i < layers; i++)
                    {
                        mapData[y, x, i] /= sum;
                    }
                }
            }
        }
    }
}
//ref PerlinNoise guide: https://www.youtube.com/watch?v=1qSjCu8av7Q&t=1s