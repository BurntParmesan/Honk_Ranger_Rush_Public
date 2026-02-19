
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using TMPro;
using Unity.AppUI.UI;
using Unity.Collections;
using Unity.Jobs;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

// File Created: 25/10/25
// Author: Filipe Botelho
// This file will generate the terrain for the levels depending on the level type and biome
//
// Ver. 0.01
// 25/10/27: Filipe B
// + disable selection of terrain in editor to make it easier to... edit
//
// Ver. 0.02
// 25/10/27: Filipe B
// + CalculateForbiddenZone() and CheckForbinddenZone() added to place object closer to the level
// + SpawnBoundaryShrubbery() place shrubbery near level
//
// Ver. 0.03
// 25/11/10: Filipe B
//  + paint texture for the critical path CreateCriticalPathRoad(), PaintPathBetweenPoints(), ApplyBrush()
//
// Ver. 0.04
// 25/11/10: Filipe B
// + CreateInitalTerrain for elevated tiles
//
// Ver. 0.05: 10/11/2025: Samuel Hogan
// + changed SProceduralData and SEnviromentTerrainData from private to public
//
// Ver. 0.06: 10/11/2025: Samuel Hogan
// + changed SProceduralData and SEnviromentTerrainData from public back to private
//
// Ver. 0.07: 10/11/2025: Samuel Hogan
// + added int rootSize argument to CreateInitalTerrain and set to -1 by default, added check if a number is provided to avoid going out of bounds on an array
//
// Ver. 0.08: 12/11/2025: Samuel Hogan
// + added LoadTerrain() function to CreateInitalTerrain() function
//
// Ver. 0.09
// 25/11/29: Filipe B
// + added snowfall prefab for tundra levels
// - removed deprecated code
// + added terrainData.treeInstances = new TreeInstance[0] to clear existing trees on terrain
//
// Ver. 0.1
// 25/12/01: Filipe B
// + GenerateSkybox(), GenerateParallaxBG()
//
// Ver. 0.11
// 26/01/25: Filipe B
// + PlaceBuildingAsset()
// + adjust probability for asset spawn in LoadTerrainAssests()
//
// Ver. 0.12
// 26/01/26: Filipe B
// + forbiddenZoneList = new List<STileArea>() in init to clear list
//
// Ver. 1.1.2: 09/02/2026: Samuel Hogan
// + Changed CheckForbinddenZone() from float to void
//
// Ver. 1.1.3: 13/02/2026: Samuel Hogan
// + Changed float variables in for loop in ProceduralLevelTerrainGenerator() to ints
// + Changed SProceduralData and SEnviromentTerrainData structs from private to public
// + Changed LoadTerrainTextures, PlaceBuildingAsset, LoadTerrainAssests, and SpawnBoundaryShrubbery funcitons changed from private to public
// + Changed all instances of LoadTerrainAssests to LoadTerrainAssets
//
// Ver. 1.1.4: 19/02/2026: Samuel Hogan
// + Added environmentAssetBufferLength public float to define how much outside of the level's area will generate environment assets
// + Added restraints so that environment assets will only generate within the area defined by level's extents in world position + environmentAssetBufferLength in every direction
// + Noticably cut down on level load times
//
//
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
    [HideInInspector] public float radius;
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
    [Range(-100f, 100f)]
    [SerializeField] public float value;
}

public class TerrainGenerator : MonoBehaviour
{
    public struct SEnviromentTerrainData
    {
        public TreeInstance treeInstance;
        public float radius;
        public int probabilityWeight;
    }
    public struct SProceduralData
    {
        public float x;
        public float y;
        public float offsetX;
        public float offsetY;
        public List<Vector3> avoidAreaList;//Level tiles, needed for CreateHillsAndBumpMap
        public Dictionary<Vector3, float> placedObjectDictionary; //objects on terrain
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
    [SerializeField] GameObject SnowFallPrefab;
    [SerializeField] STerrainData initialTerrainData = new STerrainData();
    [SerializeField] List<STerrainData> terrainDataList = new List<STerrainData>();
    List<STerrainLayerData> terrainLayerList = new List<STerrainLayerData>();
    List<STerrainEnviroment> enviromentDataList = new List<STerrainEnviroment>();
    List<STerrainUniqueEnviroment> uniqueEnviromentList = new List<STerrainUniqueEnviroment>();
    List<SDecorativeProps> decorativePropsList = new List<SDecorativeProps>();
    List<STerrainEnviroment> boundaryShrubberyDataList = new List<STerrainEnviroment>();
    List<STerrainUniqueEnviroment> boundaryBuildingDataList = new List<STerrainUniqueEnviroment>();
    List<STileArea> forbiddenZoneList = new List<STileArea>();
    List<Material> parallaxBGMatList = new List<Material>();
    List<Material> skyboxMatList = new List<Material>();
    GameObject[] parallaxSkyboxList;
    GameObject[] parallaxBGList;

    Material mainSkyboxMat;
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
    GameObject boundaryTerrainObjectContainer;
    Terrain currentTerrain;
    public float yTerrainPOS = -1.42f;
    public bool initialTerrainLoaded = false;

    public int terrainThreadCount = 4;

    public float environmentAssetBufferLength = 60;

    public Terrain Init(EBiome biome, ENodeType nodeType, Level level=null, SBranch criticalPath=new SBranch(), bool loadTerrain=true)
    {
        TerrainScriptableObject data = SelectTerrainScriptableObject(biome, nodeType);
        if (data == null)
        {
            Debug.Log("TerrainGenerator: did not find TerrainScriptableObject");
            return null;
        }
        terrainLayerList.Clear();
        terrainLayerList.AddRange(data.terrainLayersData);
        hillMultiplier = data.hillMultiplier;
        hillSlopes = data.hillSlopes;
        enviromentDataList = data.enviromentData;
        enviromentDensity = data.enviromentDensity;
        uniqueEnviromentList = data.uniqueEnviromentData;
        uniqueAssetProbability = data.uniqueAssetProbability;
        decorativePropsList = data.decorativePropsData;
        decorativePropsDensity = data.decorativePropsDensity;
        boundaryShrubberyDataList = data.boundaryShrubberyData;
        boundaryBuildingDataList = data.boundaryBuildingData;
        mainSkyboxMat = data.MainSkyboxMat;
        parallaxBGMatList = data.ParallaxBGMats;
        skyboxMatList = data.SkyboxMats;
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
        forbiddenZoneList = new List<STileArea>();
        parallaxSkyboxList = GameObject.FindGameObjectsWithTag("ParallaxSkybox");
        parallaxBGList = GameObject.FindGameObjectsWithTag("ParallaxBG");
        DisableSkybox();
        if (loadTerrain)
        {
            ChooseProcedureForLevelType();
            if (biome == EBiome.Tundra)
            {
                Instantiate(SnowFallPrefab);
            }
        }
            

        return currentTerrain;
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
    public Terrain CreateInitalTerrain()
    {

        hillMultiplier = initialTerrainData.terrainScriptableObject.hillMultiplier;
        hillSlopes = initialTerrainData.terrainScriptableObject.hillSlopes;
        Terrain terrainToInsert;
        if (initialTerrainData.terrainPrefab.TryGetComponent<Terrain>(out terrainToInsert))
        {
            currentTerrain = terrainToInsert;
        }
        else
        {
            Debug.Log("TerrainGenerator: CreateInitalTerrain did not find terrainPrefab");
            return null;
        }
        //LoadTerrain();
        SProceduralData proceduralData = new SProceduralData();
        //*****CreateHillsAndBumpMap*****//
        TerrainData terrainData = currentTerrain.terrainData;
        mapResolution = terrainData.heightmapResolution;
        float[,] heightMap = new float[mapResolution, mapResolution];
        proceduralData.initialHeight = 20f;
        //offset to randomize perline noise seed
        proceduralData.offsetX = Random.Range(0f, 100f);
        proceduralData.offsetY = Random.Range(0f, 100f);

        for (int y = 0; y < mapResolution; y++)
        {
            for (int x = 0; x < mapResolution; x++)
            {
                proceduralData.x = x;
                proceduralData.y = y;
                CreateHillsAndBumpMap(ref heightMap, proceduralData, true);
            }
        }
  
        currentTerrain.terrainData.SetHeights(0, 0, heightMap);
        currentTerrain.Flush();
        initialTerrainLoaded = true;
        return currentTerrain;
    }
    void LoadTerrain()
    {
        Vector3 terrainSize = currentTerrain.terrainData.size;
        Vector3 terrainPOS = new Vector3(-terrainSize.x / 2, yTerrainPOS, -terrainSize.z / 2);
        currentTerrain.transform.position = terrainPOS;

        GameObject terrainObject = Instantiate(currentTerrain, terrainPOS, Quaternion.identity).gameObject;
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
                GenerateSkybox();
                GenerateParallaxBG();
                break;
            case ENodeType.Rest:
                LoadTerrain();
                LoadTerrainTextures();
                GenerateSkybox();
                break;
            case ENodeType.Boss:
                LoadTerrain();
                LoadTerrainTextures();
                GenerateSkybox();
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
    void ProceduralLevelTerrainGenerator() // TEMP NOTE: this function is where things are slowing down most
    {
        SProceduralData proceduralData = new SProceduralData();
        TerrainData terrainData = currentTerrain.terrainData;
        mapResolution = terrainData.heightmapResolution;

        //*****CreateHillsAndBumpMap*****//
        float[,] heightMap = new float[mapResolution, mapResolution];
        if (initialTerrainLoaded)
        {
            heightMap = terrainData.GetHeights(0, 0, mapResolution, mapResolution);
        }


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
            terrainData.treeInstances = new TreeInstance[0];//clear trees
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
        if (treeProtoList != null || treeProtoList.Count > 0)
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
        if (boundaryBuildingDataList != null || boundaryBuildingDataList.Count > 0)
        {
            //get the radius of the unique asset
            for (int i = 0; i < boundaryBuildingDataList.Count; i++)
            {
                STerrainUniqueEnviroment data = new STerrainUniqueEnviroment();
                data.radius = CalculatePrefabSize(boundaryBuildingDataList[i].enviromentPrefab).x;
                data.probabilityWeight = boundaryBuildingDataList[i].probabilityWeight;
                data.minScale = boundaryBuildingDataList[i].minScale;
                data.maxScale = boundaryBuildingDataList[i].maxScale;
                data.enviromentPrefab = boundaryBuildingDataList[i].enviromentPrefab;
                boundaryBuildingDataList[i] = data;
            }
        }

        if (decorativePropsList != null || decorativePropsList.Count > 0)
        {
            decorativePropsTerrainObjectContainer = new GameObject("DecorativePropsTerrainContainer");
        }
        if (boundaryShrubberyDataList != null || boundaryShrubberyDataList.Count > 0)
        {
            boundaryTerrainObjectContainer = new GameObject("BoundaryShrubberyTerrainContainer");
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
        for (int y = 0; y < mapResolution; y++) // TEMP NOTE: here is a bit slow
        {
            for (int x = 0; x < mapResolution; x++)
            {

                proceduralData.x = x;
                proceduralData.y = y;
                //if(!initialTerrainLoaded)
                //    heightMap[y, x] = yTerrainPOS;
                CreateHillsAndBumpMap(ref heightMap, proceduralData, false);
            }
        }
        terrainData.SetHeights(0, 0, heightMap);

        //load textures and assets
        float[,,] splatmapData = new float[terrainData.alphamapWidth, terrainData.alphamapHeight, terrainLayerList.Count];


        // TODO: the following steps

        // create # of threads, 10? 100? 1,000,000?!?!?
        // assign each thread a start and end point
        // pass the data to the threads
        // wait for all the threads to complete

        /*

        List<TerrainGenerationThread.STerrainGenerationThread> terrainThreads = new List<TerrainGenerationThread.STerrainGenerationThread>();

        List<JobHandle> jobHandles = new List<JobHandle>();

        int portion = terrainData.alphamapHeight / terrainThreadCount;
        int bufferSpace = 0;

        if (portion * terrainThreadCount != terrainData.alphamapHeight)
        {
            for (int i = 0; i < terrainData.alphamapHeight - (portion * terrainThreadCount); i++)
            {
                bufferSpace++;
            }
        }

        for (int i = 0; i < terrainThreadCount; i++)
        {

            //NativeReference<TerrainGenerator> terrainGenerator = new NativeReference<TerrainGenerator>(this, Allocator.TempJob);

            NativeArray<TreeInstance> trees = new NativeArray<TreeInstance>(treeInstanceList.ToArray(), Allocator.TempJob);

            //NativeReference<SProceduralData> procData = new NativeReference<SProceduralData>(proceduralData, Allocator.TempJob);

            if(i + 1 == terrainThreadCount)
            {
                var thread = new TerrainGenerationThread.STerrainGenerationThread()
                {
                    xStart = 0,
                    yStart = (portion * i) + 1,

                    xStop = terrainData.alphamapWidth,
                    yStop = (portion * (i + 1)) + bufferSpace,

                    splatmapData = splatmapData,

                    mapResolution = mapResolution,

                    treeInstanceList = trees,

                    proceduralData = proceduralData,

                    //terrainGenerator = terrainGenerator

                }.Schedule();

                //terrainThreads.Add();

                //terrainThreads[i].Schedule();

                jobHandles.Add(thread);
                
                //, , , , , , ref , , ));
                //terrainThreads[i].Init(0, (portion * i) + 1, terrainData.alphamapWidth, (portion * (i + 1)) + bufferSpace, ref splatmapData, mapResolution, ref treeInstanceList, proceduralData, this);
            }
            else
            {

                var thread = new TerrainGenerationThread.STerrainGenerationThread()
                {
                    xStart = 0,
                    yStart = (portion * i) + 1,

                    xStop = terrainData.alphamapWidth,
                    yStop = (portion * (i + 1)) + 1,

                    splatmapData = splatmapData,

                    mapResolution = mapResolution,

                    treeInstanceList = trees,

                    proceduralData = proceduralData,

                    //terrainGenerator = terrainGenerator

                }.Schedule();

                jobHandles.Add(thread);


                //terrainThreads.Add(new TerrainGenerationThread.STerrainGenerationThread(0, , , , ref , , ref , , this);
                //terrainThreads[i].Init(0, (portion * i) + 1, terrainData.alphamapWidth, (portion * (i + 1)) + 1, ref splatmapData, mapResolution, ref treeInstanceList, proceduralData, this);
            }

            //if(terrainThreads[i].Run() == false)
            //{
            //    Debug.LogError("RUN DID NOT WORK, RUN FOR YOUR LIVES (TODO: remove this)");
            //}
        }

        for(int i = 0; i < jobHandles.Count; i++)
        {
            jobHandles[i].Complete();
        }

        */

        //TerrainGenerationThread thread1 = new TerrainGenerationThread();
        //TerrainGenerationThread thread2 = new TerrainGenerationThread();
        //TerrainGenerationThread thread3 = new TerrainGenerationThread();
        //TerrainGenerationThread thread4 = new TerrainGenerationThread();

        //int threadCount = 4;






        //thread1.Init(0, 0, terrainData.alphamapWidth, portion + 1, ref splatmapData, mapResolution, ref treeInstanceList, proceduralData, this);
        //thread2.Init(0, portion + 1, terrainData.alphamapWidth, (portion * 2) + 1, ref splatmapData, mapResolution, ref treeInstanceList, proceduralData, this);
        //thread3.Init(0, (portion * 2) + 1, terrainData.alphamapWidth, portion * 3 + 1, ref splatmapData, mapResolution, ref treeInstanceList, proceduralData, this);
        //thread4.Init(0, (portion * 3) + 1, terrainData.alphamapWidth, (portion * 4) + bufferSpace, ref splatmapData, mapResolution, ref treeInstanceList, proceduralData, this);

        //if(thread1.Run() == false)
        //{
        //    Debug.LogError("RUN DID NOT WORK, RUN FOR YOUR LIVES (TODO: remove this)");
        //}
        //if (thread2.Run() == false)
        //{
        //    Debug.LogError("RUN DID NOT WORK, RUN FOR YOUR LIVES (TODO: remove this)");
        //}
        //if (thread3.Run() == false)
        //{
        //    Debug.LogError("RUN DID NOT WORK, RUN FOR YOUR LIVES (TODO: remove this)");
        //}
        //if (thread4.Run() == false)
        //{
        //    Debug.LogError("RUN DID NOT WORK, RUN FOR YOUR LIVES (TODO: remove this)");
        //}

        for (int y = 0; y < terrainData.alphamapHeight; y++) // TEMP NOTE: this is the main slowener
        {
            for (int x = 0; x < terrainData.alphamapWidth; x++)
            {
                proceduralData.x = x;
                proceduralData.y = y;
                LoadTerrainTextures(ref splatmapData, proceduralData);
                if (proceduralData.x < mapResolution && proceduralData.y < mapResolution)
                {
                    PlaceBuildingAsset(proceduralData);
                    LoadTerrainAssets(ref treeInstanceList, proceduralData);
                    SpawnBoundaryShrubbery(proceduralData);
                }

            }
        }

        terrainData.SetTreeInstances(treeInstanceList.ToArray(), true);
        CreateCriticalPathRoad(ref splatmapData, proceduralData);
        terrainData.SetAlphamaps(0, 0, splatmapData);
        currentTerrain.Flush();

    }
    void CreateHillsAndBumpMap(ref float[,] heightMap, SProceduralData proceduralData, bool initalTerrainGen)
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
        if (!initalTerrainGen)
        {
            foreach (var tileArea in proceduralData.avoidAreaList)
            {
                float distance = Vector3.SqrMagnitude(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z) - new Vector3(tileArea.x, 0, tileArea.z));
                if (distance < avoidAreaRadius * avoidAreaRadius)
                {
                    if (initialTerrainLoaded)
                    {
                        return;
                    }
                    else
                    {
                        //smooth out level area for better transition
                        float falloff = 1f - (distance * distance / avoidAreaRadius * avoidAreaRadius);
                        float t = falloff * falloff * (3f - 2f * falloff);
                        finalHeight = Mathf.Lerp(finalHeight, 0f, t);
                        //create bump map on tile terrain
                        //removed to keep height of initial terrain
                        if (finalHeight < proceduralData.minHeightForLevelArea)
                        {
                            finalHeight = Random.Range(proceduralData.minHeightForLevelArea - 0.001f, proceduralData.minHeightForLevelArea + 0.01f);
                            //finalHeight = minHeightForLevelArea;
                        }
                    }

                }
            }
        }
        heightMap[(int)proceduralData.y, (int)proceduralData.x] = (finalHeight * proceduralData.initialHeight / currentTerrain.terrainData.size.y);
    }
    void CreateCriticalPathRoad(ref float[,,] splatmapData, SProceduralData proceduralData)
    {
        if (currentLevel == null || currentCriticalPath.tiles == null)
        {
            return;
        }
        //get critical path tiles
        List<LevelTile> criticalPathTiles = new List<LevelTile>();
        criticalPathTiles.AddRange(currentLevel.Tiles.Take(currentCriticalPath.tiles.Count));
        for (int i = 0; i < criticalPathTiles.Count; i++)
        {
            //paint center to north
            if ((i + 1) < criticalPathTiles.Count)
            {
                //use this to not paint room tiles
                //if (criticalPathTiles[i].GetTileType() == ETileType.Room)
                //{
                //    continue;
                //}
                PaintPathBetweenPoints(ref splatmapData, criticalPathTiles[i].transform.position, criticalPathTiles[i + 1].transform.position);
            }
        }
    }
    void LoadTerrainTextures()
    {
        SProceduralData proceduralData = new SProceduralData();
        proceduralData.layerList = new List<TerrainLayer>();
        
        TerrainData terrainData = currentTerrain.terrainData;

        terrainData.terrainLayers = new TerrainLayer[0];//clear layers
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
                proceduralData.x = x; 
                proceduralData.y = y;
                LoadTerrainTextures(ref splatmapData, proceduralData);
                //foreach (var terrainLayer in terrainLayerList)
                //{
                //    switch (terrainLayer.modifier)
                //    {
                //        case ETerrainLayerModifier.Main://default texture
                //            {
                //                splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = 1f;
                //            }
                //            break;
                //        case ETerrainLayerModifier.Height:
                //            {
                //                float yCord = (float)y / ((float)terrainData.alphamapHeight + 1);
                //                float xCord = (float)x / ((float)terrainData.alphamapWidth + 1);
                //                float heightVal = terrainData.GetHeight(Mathf.RoundToInt(yCord * terrainData.heightmapResolution), Mathf.RoundToInt(xCord * terrainData.heightmapResolution));
                //                if (heightVal <= terrainLayer.value)
                //                {
                //                    splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = Mathf.InverseLerp(1f, 0f, heightVal) + 0.4f;//0.5f;
                //                }
                //            }
                //            break;
                //        case ETerrainLayerModifier.Slope:
                //            {
                //                float yCord = (float)y / ((float)terrainData.alphamapHeight + 1);
                //                float xCord = (float)x / ((float)terrainData.alphamapWidth + 1);
                //                float steepnessVal = terrainData.GetSteepness(yCord, xCord);
                //                if (terrainLayer.value <= steepnessVal)
                //                {
                //                    float layerWeight = Mathf.Clamp01(steepnessVal - terrainLayer.value);
                //                    splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = layerWeight;
                //                }
                //            }
                //            break;
                //        case ETerrainLayerModifier.CriticalPath:
                //            break;
                //        case ETerrainLayerModifier.MAX:
                //            break;
                //        default:
                //            break;
                //    }
                //}
            }
        }
        terrainData.SetAlphamaps(0, 0, splatmapData);
        currentTerrain.Flush();
    }
    public void LoadTerrainTextures(ref float[,,] splatmapData, SProceduralData proceduralData/*, GameObject owner = null*/)
    {
        //TODO loop threw each layer and blend textutres: example l1=0.1f l2=0.8f l3=0.1f
        //paint terrain 

        //if(     proceduralData.x < currentLevel.GetLeftWorldSpace()
        //    ||  proceduralData.x > currentLevel.GetRightWorldSpace()
        //    ||  proceduralData.y < currentLevel.GetBottomWorldSpace()
        //    ||  proceduralData.y > currentLevel.GetTopWorldSpace())
        //{
        //    return;
        //}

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
                        );//TODO can just maybe use yCord and xCord without rounding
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
                    break;
                case ETerrainLayerModifier.MAX:
                    break;
                default:
                    break;
            }
        }

    }
    public void LoadTerrainAssets(ref List<TreeInstance> treeInstanceList, SProceduralData proceduralData)
    {


        bool spawnEnviromentAsset = (Random.Range(0, 1000) <= enviromentDensity);
        bool spawnDecoProp = (Random.Range(0, 1000) <= decorativePropsDensity);
        bool spawnUniqueProp = (Random.Range(0, 1000) <= uniqueAssetProbability);
        Vector3 terrainPointWorldPosition = new Vector3();
        float height = 0;

        //check if valid location
        if (spawnDecoProp || spawnEnviromentAsset || spawnUniqueProp)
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

            if(     terrainPointWorldPosition.x < currentLevel.GetLeftWorldSpace()      - environmentAssetBufferLength
                ||  terrainPointWorldPosition.x > currentLevel.GetRightWorldSpace()     + environmentAssetBufferLength
                ||  terrainPointWorldPosition.z < currentLevel.GetBottomWorldSpace()    - environmentAssetBufferLength
                ||  terrainPointWorldPosition.z > currentLevel.GetTopWorldSpace()       + environmentAssetBufferLength)
            {
                return;
            }

            foreach (var (assetPOS, radius) in proceduralData.placedObjectDictionary)
            {
                float distance = Vector3.SqrMagnitude(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z) - new Vector3(assetPOS.x, 0, assetPOS.z));
                if (distance < radius * radius)
                {
                    return;
                }
            }
            CheckForbinddenZone(terrainPointWorldPosition, avoidAreaRadius, ref inTheRadius, ref inTheZone);
            if (inTheZone)
                return;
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
        //spawn unique asset
        if (uniqueEnviromentList != null && uniqueEnviromentList.Count > 0 && spawnUniqueProp)
        {
            //pick asset to spawn based off of probabilityWeight
            STerrainUniqueEnviroment uniqueEnvDataToUse = new STerrainUniqueEnviroment();
            int totalWeights = 0;
            Dictionary<STerrainUniqueEnviroment, int> uniqueAssetWeight = new Dictionary<STerrainUniqueEnviroment, int>();
            foreach (var uniqueEnvData in uniqueEnviromentList)
            {
                totalWeights += uniqueEnvData.probabilityWeight;
                uniqueAssetWeight.Add(uniqueEnvData, totalWeights);
            }
            int result = Random.Range(0, totalWeights);
            //if (result < totalWeights)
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
                return;//TODO maybe remove return here to not skip decoProp placement
            }
        }
        else if (enviromentDataList != null && enviromentDataList.Count > 0  && spawnEnviromentAsset)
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
        if (decorativePropsList != null && decorativePropsList.Count > 0 && spawnDecoProp)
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
    public void LoadTerrainAssets(ref NativeArray<TreeInstance> treeInstanceList, SProceduralData proceduralData)
    {
        List<TreeInstance> list = treeInstanceList.ToList();

        LoadTerrainAssets(ref list, proceduralData);

        treeInstanceList = new NativeArray<TreeInstance>(treeInstanceList.ToArray(), Allocator.TempJob);
    }
    public void SpawnBoundaryShrubbery(SProceduralData proceduralData)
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
            ((float)proceduralData.x / (mapResolution - 1) * terrainSize.x + terrainPos.x),
            0,
            (float)proceduralData.y / (mapResolution - 1) * terrainSize.z + terrainPos.z
        );

        CheckForbinddenZone(terrainPointWorldPosition, boundaryShrubberyStart, ref inTheRadius, ref inTheZone);

        if (inTheRadius && !inTheZone)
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
                    terrainPointWorldPosition.x += Random.Range(-x - .5f, x + .5f);
                    terrainPointWorldPosition.z += Random.Range(-z - .5f, z + .5f);
                    GameObject envObject = Instantiate(shrubberyDataToUse.enviromentPrefab, terrainPointWorldPosition, Quaternion.identity, boundaryTerrainObjectContainer.transform);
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

        Vector3 minPOS = tile.transform.position - (Vector3.one) * tileSize * 0.5f;
        Vector3 maxPOS = tile.transform.position + (Vector3.one) * tileSize * 0.5f;
        tileArea.center = tile.transform.position;
        tileArea.frontLeftCorner = new Vector3(minPOS.x, minPOS.y, minPOS.z);
        tileArea.frontRightCorner = new Vector3(maxPOS.x, minPOS.y, minPOS.z);
        tileArea.backLeftCorner = new Vector3(minPOS.x, minPOS.y, maxPOS.z);
        tileArea.backRightCorner = new Vector3(maxPOS.x, minPOS.y, maxPOS.z);
        forbiddenZoneList.Add(tileArea);
    }
    /*float*/void CheckForbinddenZone(Vector3 positionToCheck, float radius, ref bool inTheRadius, ref bool inTheZone, float offset = .2f)
    {
        //float offset = .2f;
        float distance = 0f;
        foreach (var forbiddenZone in forbiddenZoneList)
        {
            distance = Vector3.SqrMagnitude(new Vector3(positionToCheck.x, 0, positionToCheck.z) - new Vector3(forbiddenZone.center.x, 0, forbiddenZone.center.z));
            if (distance < radius * radius)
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
        return;// distance;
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
    void PaintPathBetweenPoints(ref float[,,] splatmapData, Vector3 startWorldPOS, Vector3 endWorldPOS)
    {
        TerrainData terrainData = currentTerrain.terrainData;
        int alphamapWidth = terrainData.alphamapWidth;
        int alphamapHeight = terrainData.alphamapHeight;

        Vector3 startTerrainLocalPOS = currentTerrain.transform.InverseTransformPoint(startWorldPOS);
        Vector2Int startPOS = new Vector2Int
        (
            (int)(startTerrainLocalPOS.x / terrainData.size.x * alphamapWidth),
            (int)(startTerrainLocalPOS.z / terrainData.size.z * alphamapHeight)
        );

        Vector3 endTerrainLocalPOS = currentTerrain.transform.InverseTransformPoint(endWorldPOS);
        Vector2Int endPOS = new Vector2Int
        (
            (int)(endTerrainLocalPOS.x / terrainData.size.x * alphamapWidth),
            (int)(endTerrainLocalPOS.z / terrainData.size.z * alphamapHeight)
        );

        //intervals between start point and end point
        int steps = Mathf.Max(Mathf.Abs(startPOS.x - endPOS.x), Mathf.Abs(startPOS.y - endPOS.y));

        //step between starting point to end point to paint a path
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector2Int paintPOS = new Vector2Int
            (
                Mathf.FloorToInt(Mathf.Lerp(startPOS.x, endPOS.x, t)),
                Mathf.FloorToInt(Mathf.Lerp(startPOS.y, endPOS.y, t))
            );

            ApplyBrush(ref splatmapData, paintPOS);
        }
    }
    void ApplyBrush(ref float[,,] splatmapData, Vector2Int paintPOS) // TEMP NOTE: it is slow before here
    {
        float pathSize = 5f;
        float opacityOfTexture = 1f;
        TerrainData terrainData = currentTerrain.terrainData;
        int alphamapWidth = terrainData.alphamapWidth;
        int alphamapHeight = terrainData.alphamapHeight;
        //setup brushsize
        float brushPixelRadius = pathSize * (alphamapWidth / currentTerrain.terrainData.size.x);
        //adjust paint area
        Vector2Int minPaintArea = new Vector2Int
        (
            Mathf.Max(0, Mathf.FloorToInt(paintPOS.x - pathSize)),
            Mathf.Max(0, Mathf.FloorToInt(paintPOS.y - pathSize))
        );
        Vector2Int maxPaintArea = new Vector2Int
        (
            Mathf.Min(alphamapWidth, Mathf.CeilToInt(paintPOS.x + pathSize)),
            Mathf.Min(alphamapHeight, Mathf.CeilToInt(paintPOS.y + pathSize))
        );
        //paint the area
        for (int y = minPaintArea.y; y < maxPaintArea.y; y++) // NOTE TO SELF: TODO: COME BACK HERE
        {
            for (int x = minPaintArea.x; x < maxPaintArea.x; x++)
            {
                float distanceSqr = Vector2.SqrMagnitude(new Vector2(x, y) - paintPOS);
                //float distance = Vector2.Distance(new Vector2(x, y), paintPOS);
                //blend between textures
                float distanceModifier = pathSize / currentTerrain.terrainData.size.x * currentTerrain.terrainData.alphamapWidth;
                float falloff = Mathf.Clamp01(1.0f - ((((distanceSqr - (distanceModifier * distanceModifier)) * (distanceSqr - (distanceModifier * distanceModifier))) / -750.0f) + 1));
                    //falloff = Mathf.Clamp01(1f - ( distance / (pathSize / currentTerrain.terrainData.size.x * currentTerrain.terrainData.alphamapWidth)));// * (pathSize / currentTerrain.terrainData.size.x * currentTerrain.terrainData.alphamapWidth)));
                float paintAmount = opacityOfTexture * falloff;
                if (distanceSqr <= pathSize * pathSize)
                {
                    foreach (var terrainLayer in terrainLayerList)
                    {
                        switch (terrainLayer.modifier)
                        {
                            case ETerrainLayerModifier.CriticalPath:
                                {
                                    splatmapData[y, x, terrainLayerList.IndexOf(terrainLayer)] = Mathf.Lerp(splatmapData[y, x, terrainLayerList.IndexOf(terrainLayer)], 1f, paintAmount);
                                }
                                break;
                            case ETerrainLayerModifier.Height:
                            case ETerrainLayerModifier.Slope:
                            case ETerrainLayerModifier.Main:
                                {
                                    splatmapData[y, x, terrainLayerList.IndexOf(terrainLayer)] = Mathf.Lerp(splatmapData[y, x, terrainLayerList.IndexOf(terrainLayer)], 0f, paintAmount);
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
        }
        int TEMP_bp = 0;
        TEMP_bp++;
    }
    void GenerateParallaxBG()
    {
        if (parallaxBGMatList == null || parallaxBGMatList.Count <= 0)
        {
            foreach (var bg in parallaxBGList)
            {
                bg.SetActive(false);
            }
        }
        else
        {
            int matIndex = 0;
            foreach (var bg in parallaxBGList)
            {
                bg.SetActive(true);
                bg.GetComponent<MeshRenderer>().material = parallaxBGMatList[matIndex];
                matIndex = (matIndex < parallaxBGMatList.Count() - 1) ? matIndex + 1 : 0;
            }
        }
    }
    void GenerateSkybox()
    {
        GameObject theSky = FindAnyObjectByType<SkyboxManager>().gameObject;
        if (theSky)
        {
            theSky.GetComponent<MeshRenderer>().material = mainSkyboxMat;
        }
        if (skyboxMatList == null || skyboxMatList.Count <= 0)
        {
            foreach (var skyStuff in parallaxSkyboxList)
            {
                skyStuff.SetActive(false);
            }
        }
        else
        {
            int matIndex = 0;
            foreach (var skyStuff in parallaxSkyboxList)
            {
                skyStuff.SetActive(true);
                skyStuff.GetComponent<MeshRenderer>().material = skyboxMatList[matIndex];
                matIndex = (matIndex < skyboxMatList.Count() - 1) ? matIndex + 1 : 0;
            }
        }
    }
    void DisableSkybox()
    {
        foreach (var skyStuff in parallaxSkyboxList)
        {
            skyStuff.SetActive(false);
        }
        
        foreach (var bg in parallaxBGList)
        {
            bg.SetActive(false);
        }
    }  
    public void PlaceBuildingAsset(SProceduralData proceduralData) // this happens 1 million times
    {
        if (boundaryBuildingDataList == null || boundaryBuildingDataList.Count <= 0)
        {
            return;
        }
        bool inTheZone = false;
        bool inTheRadius = false;
        float boundaryShrubberyStart = 15f;
        Vector3 terrainPointWorldPosition = new Vector3();
        float height = 0;
        //check if near avoid area
        Vector3 terrainPos = currentTerrain.transform.position;
        Vector3 terrainSize = currentTerrain.terrainData.size;
        terrainPointWorldPosition = new Vector3
        (
            ((float)proceduralData.x / (mapResolution - 1) * terrainSize.x + terrainPos.x),
            0,
            (float)proceduralData.y / (mapResolution - 1) * terrainSize.z + terrainPos.z
        );
        foreach (var (assetPOS, radius) in proceduralData.placedObjectDictionary)
        {
            float distance = Vector3.SqrMagnitude(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z) - new Vector3(assetPOS.x, 0, assetPOS.z));
            if (distance < (radius * radius))
            {
                return;
            }
        }
        CheckForbinddenZone(terrainPointWorldPosition, boundaryShrubberyStart, ref inTheRadius, ref inTheZone,2.5f);

        if (inTheRadius && !inTheZone)
        {
            height = currentTerrain.terrainData.GetHeight((int)proceduralData.x, (int)proceduralData.y);
            //pick asset to spawn based off of probabilityWeight
            STerrainUniqueEnviroment buildingDataToUse = new STerrainUniqueEnviroment();
            int totalWeights = 0;
            Dictionary<STerrainUniqueEnviroment, int> assetWeight = new Dictionary<STerrainUniqueEnviroment, int>();
            foreach (var building in boundaryBuildingDataList)
            {
                if (!assetWeight.ContainsKey(building))
                {
                    totalWeights += building.probabilityWeight;
                    assetWeight.Add(building, totalWeights);
                }
            }
            int result = Random.Range(0, totalWeights);
            foreach (var asset in assetWeight)
            {
                if (result <= asset.Value)
                {
                    buildingDataToUse = asset.Key;
                    break;
                }
            }
            terrainPointWorldPosition.y = height + yTerrainPOS;//offset
            GameObject envObject = Instantiate(buildingDataToUse.enviromentPrefab, terrainPointWorldPosition, Quaternion.identity, boundaryTerrainObjectContainer.transform);
            envObject.transform.localScale = Vector3.one * Random.Range(buildingDataToUse.minScale, buildingDataToUse.maxScale);           
            //rotate object facing center of nearest tile
            LevelTile closestTile = new LevelTile();
            float closestTileDistanceSqr = float.MaxValue;
            if (currentLevel != null)
            {
                foreach (var tile in currentLevel.Tiles)
                {
                    float distanceSqr = Vector3.SqrMagnitude(new Vector3(terrainPointWorldPosition.x, 0, terrainPointWorldPosition.z) - new Vector3(tile.transform.position.x, 0, tile.transform.position.z));
                    if (closestTileDistanceSqr > distanceSqr)
                    {
                        closestTile = tile;
                        closestTileDistanceSqr = distanceSqr;
                    }
                }
            }
            envObject.transform.LookAt(closestTile.transform.position);
            //round to nearest 90deg angle
            Vector3 adjustAngleVec = envObject.transform.eulerAngles;
            adjustAngleVec.y = Mathf.Round(adjustAngleVec.y / 90) * 90;
            envObject.transform.eulerAngles = adjustAngleVec;
            //add to list to avoid overlap
            proceduralData.placedObjectDictionary.Add(terrainPointWorldPosition, buildingDataToUse.radius);
        }
    }
}
//ref PerlinNoise guide: https://www.youtube.com/watch?v=1qSjCu8av7Q&t=1s
//ref Terrain https://docs.unity3d.com/6000.0/Documentation/Manual/script-Terrain.html
//ref Terrain Data https://docs.unity3d.com/6000.0/Documentation/ScriptReference/TerrainData.html
//ref paint terrain https://discussions.unity.com/t/how-to-paint-a-straightforward-path-in-a-terrain/769235
//ref paint at loccation https://gamedev.stackexchange.com/questions/105205/unity3d-change-texture-on-terrain-at-specific-vector3-at-runtime