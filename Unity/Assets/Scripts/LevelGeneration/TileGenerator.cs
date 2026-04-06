using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.VFX;
using static TerrainGenerator;
using Random = UnityEngine.Random;
using Spline = UnityEngine.Splines.Spline;

// File Created: 25/10/10
// Author: Filipe Botelho
// This file will generate a tile of any dimention, create a boundary and fill them with eviroment assets.
// Init param for tile dimentions:
// tileInitializationData                 
// [0] all items added in 0 will go along the x axis
// [1] will go up by one on z and go along the x axis etc...

// Ver. 0.01
// 25/10/13: Filipe B
// + CheckDistanceBetweenObjectAndBoundaries()
// + SpawnUniqueObject()

// Ver. 0.02
// 25/10/13: Filipe B
// + TransformTile() set tile scale and pos after generating
// + fixed issue of parenting enviroment object to the correct tile
// + fixed issue of enviroment box list not being cleared for each tile
//
// Ver. 0.03
// 25/10/27: Filipe B
// + moved TransformTile in Init before object are on the tile
//
// Ver. 0.04
// 25/10/27: Filipe B
// + SpawnObjects() moved all spawn assets into one function
// + added SDecorativeProps and SpawnDecorativeProps to place props on tiles
//
// Ver. 0.05
// 25/11/04: Filipe B
// + added interruptPrefab and curvedCornerConnectorPrefab to generate boundary  new spline system
//
// Ver. 0.06
// 25/11/12: Filipe B
// + CheckTerrainPOS to position assets on elevated terrain
//
// Ver. 0.07
// 25/11/17: Filipe B
// + PlaceCornerBoundaryCaps fixed to be placed on spline containers with 2 splines
// + scaleHeightPOS to get the scale of the tile for splines
//
// Ver. 0.08
// 25/11/29: Filipe B
// + Added STileGeneratorOptions for more customisation of level tiles
//
// Ver. 0.09
// 28/11/17: Felix Turgeon
// -Removed unnessary headers
//
// Ver. 0.1
// 28/11/30: Filipe B
// BUGFIX for build Version
// + moved splineInstantiateComponent.Randomize() and splineInstantiateComponent.UpdateInstances() to be the last step to be done for a tile.
// 25/11/30: Filipe B
// + PlaceCornerBoundaryCaps uses spline container as the parent when Instantiated
//
// Ver. 0.11
// 25/12/02: Thomas R
// + Added an event call to start GroundItem effect
//
// Ver. 0.12
// 25/12/04: Thomas R
// + Items are added to GroundItemContainer
//
// Ver 0.13
// 26/02/03: Filipe Botelho
// + swaped to use ItemSpawner to spawn items
//
// Ver 0.14
// 26/03/27: Filipe Botelho
// + check to not place objects in water

//TODO swap box colliders with a box with no mesh for enviroment
//TODO use calculate prefab size less often, make memeber var
//TODO spawning unique objects on specific tile if a list is passed in. example spawn exit on tile [3,4]

//used to take in the Tile Scriptable Object with the mathing biome
[System.Serializable]
public struct STileData
{
    [SerializeField] public EBiome biome;
    [SerializeField] public TileScriptableObject tileScriptableObject;
}
//Cardinal of which side of the tile will have a boundary
public enum ETileBoundaryCardinal
{
    North,
    South,
    East,
    West,
    MAX
}
//Boundary prefabs and probability
[System.Serializable]
public struct SBoundaryData
{
    public GameObject mainBoundaryPrefab;
    [Range(0, 100)]
    public int mainBoundaryProbabilityWeight;
    [Range(0, 100)]
    public int interruptProbabilityWeight;
    public List<GameObject> interruptPrefab;
    public List<GameObject> curvedCornerConnectorPrefab;
}
//Boundary splines
public struct SBoundarySplines
{
    public SplineContainer boundarySplineContainer;
    public List<SBoundaryData> boundaryData;
}
//Tile with Cardinal diretion and boundary info
public struct STileBoundaryData
{
    public GameObject tile;
    public Vector3 tileScale;
    public float tileSize;
    public Dictionary<ETileBoundaryCardinal, SBoundarySplines> tileBoundaryDictionary;
}
//eviroment data to spawn on the map
[System.Serializable]
public struct SEnviromentData
{
    public GameObject enviromentPrefab;
    [Range(0, 10)]
    public int minSpawnNumber;
    [Range(0, 10)]
    public int maxSpawnNumber;
    [Range(0, 10)]
    public float minScale;
    [Range(0, 10)]
    public float maxScale;
}
//unique assests to spawn near the center of the tile
[System.Serializable]
public struct SUniqueObjectData
{
    public GameObject objectPrefab;
    [Range(0, 10)]
    public int minSpawnNumber;
    [Range(0, 10)]
    public int maxSpawnNumber;
    [Range(0, 10)]
    public float minScale;
    [Range(0, 10)]
    public float maxScale;
    [Range(0, 100)]
    public int spawnProbabilityWeight;
}
[System.Serializable]
public struct SDecorativeProps
{
    public GameObject propPrefab;
    public bool distanceCheck;
    public bool randomRotation;
    [Range(0, 10)]
    public int minSpawnNumber;
    [Range(0, 10)]
    public int maxSpawnNumber;
    [Range(0, 10)]
    public float minScale;
    [Range(0, 10)]
    public float maxScale;
    [Range(0, 100)]
    public int spawnProbabilityWeight;
}
public struct STileGeneratorOptions
{
    bool? spawnBoundary;
    bool? spawnUniqueEnviromentAssets;
    bool? spawnDecorativeAssets;
    bool? spawnEnviromentAssets;

    public bool SpawnBoundary { get { return spawnBoundary ?? true; } set { spawnBoundary = value; } }
    public bool SpawnUniqueEnviromentAssets { get { return spawnUniqueEnviromentAssets ?? true; } set { spawnUniqueEnviromentAssets = value; } }
    public bool SpawnDecorativeAssets { get { return spawnDecorativeAssets ?? true; } set { spawnDecorativeAssets = value; } }
    public bool SpawnEnviromentAssets { get { return spawnEnviromentAssets ?? true; } set { spawnEnviromentAssets = value; } }


}
public class TileGenerator : MonoBehaviour
{
    //area where to enviroment assests will spawn
    struct SEnviromentArea
    {
        public Vector3 bottomFrontLeftCorner { get; set; }
        public Vector3 bottomFrontRightCorner { get; set; }
        public Vector3 bottomBackLeftCorner { get; set; }
        public Vector3 bottomBackRightCorner { get; set; }
    }

    [Header("DEBUG TESTING")]
    [SerializeField] bool DEBUG_GEN_MAP_ONSTART = false;
    [SerializeField] GameObject DEBUG_RoomPlanePrefab;

    [Header("Enviroment Settings")]
    [Range(0, 10)]
    [SerializeField] float distanceBetweenObjects = 2f;
    [SerializeField] public List<STileData> tileDataList = new List<STileData>();

    [Header("Boundary Settings")]
    [SerializeField] bool ForceMatchingMainBoundary = false;

    List<GameObject> placedObjectList = new List<GameObject>();
    List<SEnviromentData> enviromentDataList = new List<SEnviromentData>();
    List<SBoundaryData> boundaryDataList = new List<SBoundaryData>();
    List<SUniqueObjectData> uniqueEnviromentDataList = new List<SUniqueObjectData>();
    List<List<STileBoundaryData>> tileBoundaryDataList = new List<List<STileBoundaryData>>();
    List<SDecorativeProps> decorativePropsList = new List<SDecorativeProps>();
    ETileBoundaryCardinal tileOpening = ETileBoundaryCardinal.MAX;
    Terrain currentTerrain;
    bool avoidWater;
    //init for tiles, for tileInitializationData look at CreateSingleTileBoundary in LevelTile for an exaple how to setup
    public void Init(EBiome biome, Vector3 startingPOS, List<List<STileBoundaryData>> tileInitializationData, Terrain terrain, bool forceObjectToSpawn = false, GameObject forceObject = null, STileGeneratorOptions generatorOptions = new STileGeneratorOptions(), bool avoidWater =true)
    {
        TileScriptableObject data = SelectTileScriptableObject(biome);
        if (data == null)
        {
            Debug.Log("TileGenerator did not find TileScriptableObject");
            return;
        }
        this.avoidWater = avoidWater;
        enviromentDataList = (generatorOptions.SpawnEnviromentAssets)? data.enviromentData : new List<SEnviromentData>();
        boundaryDataList = (generatorOptions.SpawnBoundary) ? data.boundaryData: new List<SBoundaryData>();
        uniqueEnviromentDataList = (generatorOptions.SpawnUniqueEnviromentAssets) ? data.uniqueObjectData : new List<SUniqueObjectData>();
        decorativePropsList = (generatorOptions.SpawnDecorativeAssets) ? data.decorativePropsData : new List<SDecorativeProps>();
        tileBoundaryDataList = tileInitializationData;
        currentTerrain = terrain;
        GenerateTile();
        TransformTile(startingPOS);
        foreach (var tile in tileBoundaryDataList)
        {
            placedObjectList.Clear();
            foreach (var tileBoundaryData in tile)
            {
                NewGenerateBoundary(tileBoundaryData);
                CreateEnviromentBox(tileBoundaryData);
                GenerateEnviroment(tileBoundaryData);
                SpawnDecorativeProps(tileBoundaryData);
                SpawnUniqueObject(tileBoundaryData, forceObjectToSpawn, forceObject);
            }  
        }
        foreach (var tile in tileBoundaryDataList)
        {
            foreach (var tileBoundaryData in tile)
            {
                SplineInstantiate splineInstantiateComponent = tileBoundaryData.tile.GetComponent<SplineInstantiate>();
                splineInstantiateComponent.Randomize();
                splineInstantiateComponent.UpdateInstances();
            }   
        }
    }
    void TransformTile(Vector3 startingPOS)
    {
        //scale
        foreach (var tile in tileBoundaryDataList)
        {
            foreach (var tileBoundaryData in tile)
            {
                tileBoundaryData.tile.transform.localScale = tileBoundaryData.tileScale;
            }
        }
        //pos
        Vector3 size = CalculatePrefabSize(tileBoundaryDataList[0][0].tile);
        for (int i = 0; i < tileBoundaryDataList.Count; i++)
        {
            Vector3 spawnPOS = startingPOS;
            spawnPOS.z += i * size.z;
            foreach (var tile in tileBoundaryDataList[i])
            {
                tile.tile.transform.position = spawnPOS;
                spawnPOS.x += size.x;
            }
        }
    }
    void SpawnUniqueObject(STileBoundaryData tile,bool forcedObjectToSpawn = false, GameObject forceObject = null)
    {
        if (!forcedObjectToSpawn && uniqueEnviromentDataList.Count>0)
        {
            int totalWeights = 0;
            SUniqueObjectData objectToSpawn = new SUniqueObjectData();
            Dictionary<SUniqueObjectData, int> obecjtsWeight = new Dictionary<SUniqueObjectData, int>();
            foreach (var uniqueObject in uniqueEnviromentDataList)
            {
                totalWeights += uniqueObject.spawnProbabilityWeight;
                obecjtsWeight.Add(uniqueObject, totalWeights);
            }
            int result = Random.Range(0, totalWeights);
            foreach (var uniqueObject in obecjtsWeight)
            {
                if (result <= uniqueObject.Value)
                {
                    objectToSpawn = uniqueObject.Key;
                    break;
                }
            }

            int numbToSpawn = Random.Range(objectToSpawn.minSpawnNumber, objectToSpawn.maxSpawnNumber + 1);
            Vector3 minPOS = tile.tile.transform.position;
            Vector3 maxPOS = tile.tile.transform.position;
            minPOS += Vector3.one * Random.Range(-3f, 3f);//TODO get size of tile don't hardcode 3
            minPOS.y = tile.tile.transform.position.y;
            maxPOS += Vector3.one * Random.Range(-3f, 3f);//TODO get size of tile don't hardcode 3
            maxPOS.y = tile.tile.transform.position.y;
            SpawnObjects
            (
                objectToSpawn.objectPrefab,
                numbToSpawn,
                tile,
                minPOS,
                maxPOS,
                objectToSpawn.minScale,
                objectToSpawn.maxScale,
                true,
                false
            );
        }
        else if (forceObject != null)
        {
            Vector3 worldPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            placedObjectList.Add(Instantiate(forceObject, worldPos, Quaternion.identity, transform));
            float angle = 0;
            switch (tileOpening)
            {
                case ETileBoundaryCardinal.North:
                    angle = 0;
                    break;
                case ETileBoundaryCardinal.South:
                    angle = 180;
                    break;
                case ETileBoundaryCardinal.East:
                    angle = 90;
                    break;
                case ETileBoundaryCardinal.West:
                    angle = -90;
                    break;
                case ETileBoundaryCardinal.MAX:
                    break;
                default:
                    break;
            }
            placedObjectList[^1].transform.rotation = Quaternion.AngleAxis(angle, Vector3.up);
        }
    }
    void SpawnDecorativeProps(STileBoundaryData tile)
    {
        foreach (var prop in decorativePropsList)
        {
            GameObject enviromentPrefab = prop.propPrefab;
            int numbToSpawn = Random.Range(prop.minSpawnNumber, prop.maxSpawnNumber + 1);
            Vector3 minPOS;
            Vector3 maxPOS;
            minPOS = new Vector3(tile.tileSize * .5f, transform.position.y, -tile.tileSize * .5f);
            minPOS += tile.tile.transform.position;
            maxPOS = new Vector3(-tile.tileSize * .5f, transform.position.y, tile.tileSize * .5f);
            maxPOS += tile.tile.transform.position;
            SpawnObjects
            (
                enviromentPrefab,
                numbToSpawn,
                tile,
                minPOS,
                maxPOS,
                prop.minScale,
                prop.maxScale,
                prop.randomRotation,
                prop.distanceCheck
            );
        }
    }
    public TileScriptableObject SelectTileScriptableObject(EBiome biome)
    {
        foreach (var data in tileDataList)
        {
            if (data.biome == biome)
            {
                return data.tileScriptableObject;
            }
        }
        return null;
    }
    private void Start()
    {
        //if (DEBUG_GEN_MAP_ONSTART)
        //{
        //    //TODO for testing **REMOVE****************************//
        //    Vector3 startingPOS = new Vector3(0, 0, 0);

        //    tileBoundaryDataList = Enumerable.Range(0, 5).Select(i => new List<STileBoundaryData>()).ToList();

        //    STileBoundaryData temp = new STileBoundaryData();
        //    temp.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp.tileBoundaryDictionary.Add(ETileBoundaryCardinal.West, new SBoundarySplines());
        //    temp.tileBoundaryDictionary.Add(ETileBoundaryCardinal.South, new SBoundarySplines());
        //    tileBoundaryDataList[0].Add(temp);

        //    STileBoundaryData temp2 = new STileBoundaryData();
        //    temp2.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp2.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp2.tileBoundaryDictionary.Add(ETileBoundaryCardinal.South, new SBoundarySplines());
        //    tileBoundaryDataList[0].Add(temp2);

        //    STileBoundaryData temp6 = new STileBoundaryData();
        //    temp6.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp6.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp6.tileBoundaryDictionary.Add(ETileBoundaryCardinal.South, new SBoundarySplines());
        //    tileBoundaryDataList[0].Add(temp6);

        //    STileBoundaryData temp7 = new STileBoundaryData();
        //    temp7.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp7.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp7.tileBoundaryDictionary.Add(ETileBoundaryCardinal.South, new SBoundarySplines());
        //    temp7.tileBoundaryDictionary.Add(ETileBoundaryCardinal.East, new SBoundarySplines());
        //    tileBoundaryDataList[0].Add(temp7);

        //    STileBoundaryData temp3 = new STileBoundaryData();
        //    temp3.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp3.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp3.tileBoundaryDictionary.Add(ETileBoundaryCardinal.West, new SBoundarySplines());
        //    temp3.tileBoundaryDictionary.Add(ETileBoundaryCardinal.North, new SBoundarySplines());
        //    tileBoundaryDataList[1].Add(temp3);

        //    STileBoundaryData temp4 = new STileBoundaryData();
        //    temp4.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp4.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp4.tileBoundaryDictionary.Add(ETileBoundaryCardinal.North, new SBoundarySplines());
        //    tileBoundaryDataList[1].Add(temp4);

        //    STileBoundaryData temp5 = new STileBoundaryData();
        //    temp5.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp5.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    tileBoundaryDataList[1].Add(temp5);

        //    STileBoundaryData temp8 = new STileBoundaryData();
        //    temp8.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp8.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp8.tileBoundaryDictionary.Add(ETileBoundaryCardinal.North, new SBoundarySplines());
        //    temp8.tileBoundaryDictionary.Add(ETileBoundaryCardinal.East, new SBoundarySplines());
        //    tileBoundaryDataList[1].Add(temp8);

        //    STileBoundaryData temp9 = new STileBoundaryData();
        //    temp9.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp9.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp9.tileBoundaryDictionary.Add(ETileBoundaryCardinal.North, new SBoundarySplines());
        //    temp9.tileBoundaryDictionary.Add(ETileBoundaryCardinal.East, new SBoundarySplines());
        //    tileBoundaryDataList[2].Add(temp9);
        //    STileBoundaryData temp10 = new STileBoundaryData();
        //    temp10.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp10.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp10.tileBoundaryDictionary.Add(ETileBoundaryCardinal.North, new SBoundarySplines());
        //    temp10.tileBoundaryDictionary.Add(ETileBoundaryCardinal.East, new SBoundarySplines());
        //    tileBoundaryDataList[3].Add(temp10);
        //    STileBoundaryData temp11 = new STileBoundaryData();
        //    temp11.tileBoundaryDictionary = new Dictionary<ETileBoundaryCardinal, SBoundarySplines>();
        //    temp11.tile = Instantiate(DEBUG_RoomPlanePrefab, startingPOS, Quaternion.identity);
        //    temp11.tileBoundaryDictionary.Add(ETileBoundaryCardinal.North, new SBoundarySplines());
        //    temp11.tileBoundaryDictionary.Add(ETileBoundaryCardinal.East, new SBoundarySplines());
        //    //***************************************************//
        //    Init(EBiome.Forest, startingPOS, tileBoundaryDataList);
        //}

    }
    void GenerateTile()
    {
        for (int i = 0; i < tileBoundaryDataList.Count; i++)
        {
            foreach (var tile in tileBoundaryDataList[i])
            {
                CreateBoundarySpline(tile);
            }
        }
    }
    void CreateBoundarySpline(STileBoundaryData data)
    {
        Vector3 scaleHeightPOS = tileBoundaryDataList[0][0].tileScale;
        Vector3 size = CalculatePrefabSize(tileBoundaryDataList[0][0].tile);
        float edgeDistanceX = ((size.x * 0.25f));
        float edgeDistanceZ = ((size.z * 0.25f));

        List<ETileBoundaryCardinal> directionList = data.tileBoundaryDictionary.Keys.ToList();
        List<BezierKnot> knotList = new List<BezierKnot>();
        if (directionList.Count == 3)//tiles with 3 boundaries
        {
            if (directionList.Contains(ETileBoundaryCardinal.North) && directionList.Contains(ETileBoundaryCardinal.East) && directionList.Contains(ETileBoundaryCardinal.West))
            {
                tileOpening = ETileBoundaryCardinal.South;
                //[0] -5,0,-5
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                //startPOS.Scale(new Vector3(4f,4f,4f));
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/ heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //example knot[1] -3,0,2.2
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.6f);
                topMidPOS.z = (edgeDistanceZ * 0.44f);
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] 0,0,3
                Vector3 midPOS = new Vector3();

                midPOS.z = edgeDistanceZ * 0.6f;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //example knot[3] 3,0,2.27
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.6f);
                sideMidPOS.z = (edgeDistanceZ * 0.454f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                //[4] 5,0,-5
                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.North) && directionList.Contains(ETileBoundaryCardinal.East) && directionList.Contains(ETileBoundaryCardinal.South))
            {
                tileOpening = ETileBoundaryCardinal.West;
                //[0] -5,0,5
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //example knot[1] 1,0,4
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX * 0.2f);
                topMidPOS.z = (edgeDistanceZ * 0.8f);
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] 2.76,0,0
                Vector3 midPOS = new Vector3();
                midPOS.x = edgeDistanceX * 0.552f;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //example knot[3] 1.8,0,-3
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.36f);
                sideMidPOS.z = -(edgeDistanceZ * 0.6f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                //[4] -5,0,-5
                Vector3 endPOS = new Vector3();
                endPOS.x = -edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.North) && directionList.Contains(ETileBoundaryCardinal.West) && directionList.Contains(ETileBoundaryCardinal.South))
            {
                tileOpening = ETileBoundaryCardinal.East;
                //[0] 5,0,5
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //example knot[1] -2.2,0,3
                Vector3 topMidPOS = new Vector3();
                topMidPOS.z = (edgeDistanceZ * 0.6f);
                topMidPOS.x = -(edgeDistanceX * 0.44f);
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] -3,0,0
                Vector3 midPOS = new Vector3();

                midPOS.x = -edgeDistanceX * 0.6f;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //example knot[3] -2.27,0,-3
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.z = -(edgeDistanceZ * 0.6f);
                sideMidPOS.x = -(edgeDistanceX * 0.454f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                //[4] 5,0,-5
                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.South) && directionList.Contains(ETileBoundaryCardinal.West) && directionList.Contains(ETileBoundaryCardinal.East))
            {
                tileOpening = ETileBoundaryCardinal.North;
                //[0] -5,0,5
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //example knot[1] -3,0,-2.2
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.6f);
                topMidPOS.z = -(edgeDistanceZ * 0.44f);
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] 0,0,-3
                Vector3 midPOS = new Vector3();

                midPOS.z = -edgeDistanceZ * 0.6f;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //example knot[3] 3,0,-2.27
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.6f);
                sideMidPOS.z = -(edgeDistanceZ * 0.454f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                //[4] 5,0,5
                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));

                CreateSpline(data, knotList, directionList);
            }

        }
        else if (directionList.Count == 2)//tiles with 2 boundaries
        {
            if (directionList.Contains(ETileBoundaryCardinal.North) && directionList.Contains(ETileBoundaryCardinal.East))
            {

                tileOpening = ETileBoundaryCardinal.South;
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //example knot[1] x=-1.5,y=0,z=(random(3, 4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = zVal;
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] x=2.5 z=2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = (edgeDistanceX * 0.5f);
                midPOS.z = edgeDistanceZ * 0.5f;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //example knot[3] x=(random(3, 4.5)),y=0,z=-1.5
                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = xVal;
                sideMidPOS.z = -(edgeDistanceZ * 0.3f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));
                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.South) && directionList.Contains(ETileBoundaryCardinal.East))
            {
                tileOpening = ETileBoundaryCardinal.North;
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = -zVal;
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = (edgeDistanceX * 0.5f);
                midPOS.z = -(edgeDistanceZ * 0.5f);
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = xVal;
                sideMidPOS.z = (edgeDistanceZ * 0.3f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));
                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.North) && directionList.Contains(ETileBoundaryCardinal.West))
            {
                tileOpening = ETileBoundaryCardinal.South;
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));


                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = zVal;
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));


                Vector3 midPOS = new Vector3();
                midPOS.x = -(edgeDistanceX * 0.5f);
                midPOS.z = edgeDistanceZ * 0.5f;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));


                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = -xVal;
                sideMidPOS.z = -(edgeDistanceZ * 0.3f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                Vector3 endPOS = new Vector3();
                endPOS.x = -edgeDistanceX;
                endPOS.z = -edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));
                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.South) && directionList.Contains(ETileBoundaryCardinal.West))
            {
                tileOpening = ETileBoundaryCardinal.North;
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS, 0, 0, Quaternion.identity));


                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX * 0.3f);
                float zVal = Random.Range((edgeDistanceZ * 0.7f), (edgeDistanceZ * 0.84f));
                topMidPOS.z = -zVal;
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                Vector3 midPOS = new Vector3();
                midPOS.x = -(edgeDistanceX * 0.5f);
                midPOS.z = -(edgeDistanceZ * 0.5f);
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                Vector3 sideMidPOS = new Vector3();
                float xVal = Random.Range((edgeDistanceX * 0.7f), (edgeDistanceX * 0.84f));
                sideMidPOS.x = -xVal;
                sideMidPOS.z = (edgeDistanceZ * 0.3f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                Vector3 endPOS = new Vector3();
                endPOS.x = -edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));

                CreateSpline(data, knotList, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.South) && directionList.Contains(ETileBoundaryCardinal.North))
            {
                tileOpening = ETileBoundaryCardinal.East;
                //north spline
                Vector3 startPOS = new Vector3();
                startPOS.x = -edgeDistanceX;
                startPOS.z = edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = -(edgeDistanceX * 0.5f);
                topMidPOS.z = edgeDistanceZ;
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = 0;
                midPOS.z = edgeDistanceZ;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX * 0.5f);
                sideMidPOS.z = (edgeDistanceZ);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));

                //spline2 south spline
                List<BezierKnot> knotList2 = new List<BezierKnot>();
                Vector3 startPOS2 = new Vector3();
                startPOS2.x = -edgeDistanceX;
                startPOS2.z = -edgeDistanceZ;
                heightPOS = startPOS2;
                heightPOS.Scale(scaleHeightPOS);
                startPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(startPOS2,0,0,Quaternion.identity));

                Vector3 topMidPOS2 = new Vector3();
                topMidPOS2.x = -(edgeDistanceX * 0.5f);
                topMidPOS2.z = -edgeDistanceZ;
                heightPOS = topMidPOS2;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(topMidPOS2,0,0,Quaternion.identity));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS2 = new Vector3();
                midPOS2.x = 0;
                midPOS2.z = -edgeDistanceZ;
                heightPOS = midPOS2;
                heightPOS.Scale(scaleHeightPOS);
                midPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(midPOS2,0,0,Quaternion.identity));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS2 = new Vector3();
                sideMidPOS2.x = (edgeDistanceX * 0.5f);
                sideMidPOS2.z = -(edgeDistanceZ);
                heightPOS = sideMidPOS2;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(sideMidPOS2,0,0,Quaternion.identity));

                Vector3 endPOS2 = new Vector3();
                endPOS2.x = edgeDistanceX;
                endPOS2.z = -edgeDistanceZ;
                heightPOS = endPOS2;
                heightPOS.Scale(scaleHeightPOS);
                endPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(endPOS2,0,0,Quaternion.identity));

                CreateSpline(data, knotList, knotList2, directionList);
            }
            else if (directionList.Contains(ETileBoundaryCardinal.East) && directionList.Contains(ETileBoundaryCardinal.West))
            {
                tileOpening = ETileBoundaryCardinal.North;
                Vector3 startPOS = new Vector3();
                startPOS.x = edgeDistanceX;
                startPOS.z = -edgeDistanceZ;
                Vector3 heightPOS = startPOS;
                heightPOS.Scale(scaleHeightPOS);
                startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS = new Vector3();
                topMidPOS.x = (edgeDistanceX);
                topMidPOS.z = -(edgeDistanceZ * 0.5f);
                heightPOS = topMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS = new Vector3();
                midPOS.x = edgeDistanceX;
                midPOS.z = 0;
                heightPOS = midPOS;
                heightPOS.Scale(scaleHeightPOS);
                midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS = new Vector3();
                sideMidPOS.x = (edgeDistanceX);
                sideMidPOS.z = (edgeDistanceZ * 0.5f);
                heightPOS = sideMidPOS;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                Vector3 endPOS = new Vector3();
                endPOS.x = edgeDistanceX;
                endPOS.z = edgeDistanceZ;
                heightPOS = endPOS;
                heightPOS.Scale(scaleHeightPOS);
                endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));

                //spline2 west spline 
                List<BezierKnot> knotList2 = new List<BezierKnot>();
                Vector3 startPOS2 = new Vector3();
                startPOS2.x = -edgeDistanceX;
                startPOS2.z = -edgeDistanceZ;
                heightPOS = startPOS2;
                heightPOS.Scale(scaleHeightPOS);
                startPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(startPOS2,0,0,Quaternion.identity));

                //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                Vector3 topMidPOS2 = new Vector3();
                topMidPOS2.x = -(edgeDistanceX);
                topMidPOS2.z = -(edgeDistanceZ * 0.5f);
                heightPOS = topMidPOS2;
                heightPOS.Scale(scaleHeightPOS);
                topMidPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(topMidPOS2,0,0,Quaternion.identity));

                //knot[2] x=2.5 z=-2.5
                Vector3 midPOS2 = new Vector3();
                midPOS2.x = -edgeDistanceX;
                midPOS2.z = 0;
                heightPOS = midPOS2;
                heightPOS.Scale(scaleHeightPOS);
                midPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(midPOS2,0,0,Quaternion.identity));

                //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                Vector3 sideMidPOS2 = new Vector3();
                sideMidPOS2.x = -(edgeDistanceX);
                sideMidPOS2.z = (edgeDistanceZ * 0.5f);
                heightPOS = sideMidPOS2;
                heightPOS.Scale(scaleHeightPOS);
                sideMidPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(sideMidPOS2,0,0,Quaternion.identity));

                Vector3 endPOS2 = new Vector3();
                endPOS2.x = -edgeDistanceX;
                endPOS2.z = edgeDistanceZ;
                heightPOS = endPOS2;
                heightPOS.Scale(scaleHeightPOS);
                endPOS2.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                knotList2.Add(new BezierKnot(endPOS2,0,0,Quaternion.identity));
                CreateSpline(data, knotList, knotList2, directionList);
            }
        }
        else if (directionList.Count == 1)//tiles with 1 boundary
        {
            switch (directionList[0])
            {
                case ETileBoundaryCardinal.North:
                    {
                        tileOpening = ETileBoundaryCardinal.South;
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = edgeDistanceZ;
                        Vector3 heightPOS = startPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = -(edgeDistanceX * 0.5f);
                        topMidPOS.z = edgeDistanceZ;
                        heightPOS = topMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = 0;
                        midPOS.z = edgeDistanceZ;
                        heightPOS = midPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = (edgeDistanceX * 0.5f);
                        sideMidPOS.z = (edgeDistanceZ);
                        heightPOS = sideMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        heightPOS = endPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));
                        CreateSpline(data, knotList, directionList);
                    }

                    break;
                case ETileBoundaryCardinal.South:
                    {
                        tileOpening = ETileBoundaryCardinal.North;
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        Vector3 heightPOS = startPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));
                        //if we don't want a straight line
                        {

                            //{
                            //    //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                            //    Vector3 topMidPOS = new Vector3();
                            //    topMidPOS.x = -(edgeDistanceX * 0.5f);

                            //    if (Random.Range(0, 2) == 0)
                            //    {
                            //        topMidPOS.z = -(edgeDistanceZ * 0.494f);
                            //    }
                            //    else
                            //    {
                            //        topMidPOS.z = -(edgeDistanceZ * 0.76f);
                            //    }
                            //    knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                            //    //knot[2] x=2.5 z=-2.5
                            //    Vector3 midPOS = new Vector3();
                            //    midPOS.x = 0;
                            //    midPOS.z = -(edgeDistanceZ * 0.5f);
                            //    knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                            //    //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                            //    Vector3 sideMidPOS = new Vector3();
                            //    sideMidPOS.x = (edgeDistanceX * 0.5f);
                            //    if (Random.Range(0, 2) == 0)
                            //    {
                            //        sideMidPOS.z = -(edgeDistanceZ * 0.92f);
                            //    }
                            //    else
                            //    {
                            //        sideMidPOS.z = -(edgeDistanceZ * 0.564f);
                            //    }
                            //    knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));
                            //}

                        }


                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = -(edgeDistanceX * 0.5f);
                        topMidPOS.z = -edgeDistanceZ;
                        heightPOS = topMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/topMidPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = 0;
                        midPOS.z = -edgeDistanceZ;
                        heightPOS = midPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = (edgeDistanceX * 0.5f);
                        sideMidPOS.z = -(edgeDistanceZ);
                        heightPOS = sideMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));



                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = -edgeDistanceZ;
                        heightPOS = endPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));
                        CreateSpline(data, knotList, directionList);
                    }
                    break;
                case ETileBoundaryCardinal.East:
                    {
                        tileOpening = ETileBoundaryCardinal.West;
                        Vector3 startPOS = new Vector3();
                        startPOS.x = edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        Vector3 heightPOS = startPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = (edgeDistanceX);
                        topMidPOS.z = -(edgeDistanceZ * 0.5f);
                        heightPOS = topMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = edgeDistanceX;
                        midPOS.z = 0;
                        heightPOS = midPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = (edgeDistanceX);
                        sideMidPOS.z = (edgeDistanceZ * 0.5f);
                        heightPOS = sideMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                        Vector3 endPOS = new Vector3();
                        endPOS.x = edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        heightPOS = endPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));
                        CreateSpline(data, knotList, directionList);
                    }
                    break;
                case ETileBoundaryCardinal.West:
                    {
                        tileOpening = ETileBoundaryCardinal.East;
                        Vector3 startPOS = new Vector3();
                        startPOS.x = -edgeDistanceX;
                        startPOS.z = -edgeDistanceZ;
                        Vector3 heightPOS = startPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        startPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(startPOS,0,0,Quaternion.identity));

                        //knot[1] x=-1.5,y=0,z=(random(-3, -4.5))
                        Vector3 topMidPOS = new Vector3();
                        topMidPOS.x = -(edgeDistanceX);
                        topMidPOS.z = -(edgeDistanceZ * 0.5f);
                        heightPOS = topMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        topMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(topMidPOS,0,0,Quaternion.identity));

                        //knot[2] x=2.5 z=-2.5
                        Vector3 midPOS = new Vector3();
                        midPOS.x = -edgeDistanceX;
                        midPOS.z = 0;
                        heightPOS = midPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        midPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(midPOS,0,0,Quaternion.identity));

                        //knot[3] x=(random(3, 4.5)),y=0,z=1.5
                        Vector3 sideMidPOS = new Vector3();
                        sideMidPOS.x = -(edgeDistanceX);
                        sideMidPOS.z = (edgeDistanceZ * 0.5f);
                        heightPOS = sideMidPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        sideMidPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(sideMidPOS,0,0,Quaternion.identity));

                        Vector3 endPOS = new Vector3();
                        endPOS.x = -edgeDistanceX;
                        endPOS.z = edgeDistanceZ;
                        heightPOS = endPOS;
                        heightPOS.Scale(scaleHeightPOS);
                        endPOS.y = data.tile.transform.InverseTransformPoint(GetTerrainHeight(/*data.tile.transform.TransformPoint(*/heightPOS + data.tile.transform.position)).y;
                        knotList.Add(new BezierKnot(endPOS,0,0,Quaternion.identity));
                        CreateSpline(data, knotList, directionList);
                    }
                    break;
                case ETileBoundaryCardinal.MAX:
                    break;
                default:
                    break;
            }
        }
    }
    void CreateSpline(STileBoundaryData data, List<BezierKnot> knotList, List<ETileBoundaryCardinal> directionList, bool capStart=true)
    {
        SplineContainer container;
        container = data.tile.GetComponent<SplineContainer>();
        Spline spline = container.Spline;
        for (int i = 0; i < knotList.Count(); i++)
        {
            spline.SetKnot(i, knotList[i]);
        }
        spline.SetTangentMode(new SplineRange(0, spline.Count), TangentMode.Linear);
        //fix rotation
        for (int i = 0; i < knotList.Count(); i++)
        {
            BezierKnot knot = spline[i];
            knot.Rotation = Quaternion.identity;
            spline[i] = knot; 
        }
        spline.SetTangentMode(new SplineRange(0, spline.Count), TangentMode.AutoSmooth);

        SBoundarySplines boundSpline = new SBoundarySplines();
        boundSpline.boundarySplineContainer = container;
        boundSpline.boundaryData = boundaryDataList;
        GameObject cornerCapPrefab = null;
        foreach (var direction in directionList)
        {
            data.tileBoundaryDictionary[direction] = boundSpline;
            if(data.tileBoundaryDictionary[direction].boundaryData[0].curvedCornerConnectorPrefab.Count>0 && data.tileBoundaryDictionary[direction].boundaryData[0].curvedCornerConnectorPrefab[0] != null)
                cornerCapPrefab = data.tileBoundaryDictionary[direction].boundaryData[0].curvedCornerConnectorPrefab[0];
        }
        if (capStart && cornerCapPrefab!=null)
        {

            PlaceCornerBoundaryCaps(cornerCapPrefab, container);
        }
    }
    void CreateSpline(STileBoundaryData data, List<BezierKnot> knotListForSpline1, List<BezierKnot> knotListForSpline2, List<ETileBoundaryCardinal> directionList, bool capStart = true)
    {
        SplineContainer container;
        container = data.tile.GetComponent<SplineContainer>();

        Spline spline1 = container.Spline;
        for (int i = 0; i < knotListForSpline1.Count(); i++)
        {

            spline1.SetKnot(i, knotListForSpline1[i]);
        }
        spline1.SetTangentMode(new SplineRange(0, spline1.Count), TangentMode.Linear);
        //fix rotation
        for (int i = 0; i < knotListForSpline1.Count(); i++)
        {
            BezierKnot knot = spline1[i];
            knot.Rotation = Quaternion.identity;
            spline1[i] = knot;
        }
        spline1.SetTangentMode(new SplineRange(0, spline1.Count), TangentMode.AutoSmooth);

        Spline spline2 = container.AddSpline();
        for (int i = 0; i < knotListForSpline2.Count(); i++)
        {
            spline2.Add(knotListForSpline2[i]);

        }
        spline2.SetTangentMode(new SplineRange(0, spline2.Count), TangentMode.Linear);
        for (int i = 0; i < knotListForSpline2.Count(); i++)
        {
            BezierKnot knot = spline2[i];
            knot.Rotation = Quaternion.identity;
            spline2[i] = knot;

        }
        spline2.SetTangentMode(new SplineRange(0, spline2.Count), TangentMode.AutoSmooth);

        SBoundarySplines boundSpline = new SBoundarySplines();
        boundSpline.boundarySplineContainer = container;
        boundSpline.boundaryData = boundaryDataList;
        GameObject cornerCapPrefab = null;
        //foreach (var direction in directionList)
        //{
        //    data.tileBoundaryDictionary[direction] = boundSpline;
        //}
        foreach (var direction in directionList)
        {
            data.tileBoundaryDictionary[direction] = boundSpline;
            if (data.tileBoundaryDictionary[direction].boundaryData[0].curvedCornerConnectorPrefab.Count > 0 && data.tileBoundaryDictionary[direction].boundaryData[0].curvedCornerConnectorPrefab[0] != null)
                cornerCapPrefab = data.tileBoundaryDictionary[direction].boundaryData[0].curvedCornerConnectorPrefab[0];
        }
        if (capStart && cornerCapPrefab != null)
        {
            PlaceCornerBoundaryCaps(cornerCapPrefab, container);
        }
    }
    void CreateSpline(STileBoundaryData data, ETileBoundaryCardinal direction, Vector3 startPOS, Vector3 endPOS)
    {
        SplineContainer container;
        container = data.tile.GetComponent<SplineContainer>();
        //Spline spline = container.AddSpline();
        Spline spline = container.Spline;
        //spline.Add(new BezierKnot(startPOS));

        //spline.Add(new BezierKnot(endPOS));
        var firstKnot = spline[0];
        firstKnot.Position = startPOS;
        spline.SetKnot(0, firstKnot);
        var lastKnot = spline[spline.Count - 1];
        lastKnot.Position = endPOS;
        spline.SetKnot(spline.Count - 1, lastKnot);
        var knotList = new SplineRange(0, spline.Count);
        spline.SetTangentMode(knotList, TangentMode.AutoSmooth);

        SBoundarySplines boundSpline = new SBoundarySplines();
        boundSpline.boundarySplineContainer = container;
        boundSpline.boundaryData = boundaryDataList;
        data.tileBoundaryDictionary[direction] = boundSpline;
    }
    void NewGenerateBoundary(STileBoundaryData tile)
    {
        SBoundaryData mainBoundary = new SBoundaryData();
        foreach (var direction in tile.tileBoundaryDictionary.Keys)
        {
            SBoundarySplines boundarySplinesData = tile.tileBoundaryDictionary[direction];
            mainBoundary = new SBoundaryData();
            int mainBourdayIndex = 0;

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

            //Put the fence
            {
                SplineInstantiate splineInstantiateComponent = tile.tile.GetComponent<SplineInstantiate>();
                List<SplineInstantiate.InstantiableItem> instantiableItemList = new List<SplineInstantiate.InstantiableItem>();
                SplineInstantiate.InstantiableItem instantiableItem = new SplineInstantiate.InstantiableItem() { Prefab = mainBoundary.mainBoundaryPrefab };
                instantiableItem.Probability = 100f;
                instantiableItemList.Add(instantiableItem);
                //add interruptPrefabs and Probability
                foreach (var interrupt in mainBoundary.interruptPrefab)
                {
                    SplineInstantiate.InstantiableItem interruptInstantiableItem = new SplineInstantiate.InstantiableItem() { Prefab = interrupt };
                    interruptInstantiableItem.Probability = mainBoundary.interruptProbabilityWeight;
                    instantiableItemList.Add(interruptInstantiableItem);
                }
                splineInstantiateComponent.itemsToInstantiate= instantiableItemList.ToArray();
                
                //adjust spacing between boundary objects
                Vector3 mainBoundaryPrefabSize = CalculatePrefabSize(boundarySplinesData.boundaryData[0].mainBoundaryPrefab);
                splineInstantiateComponent.InstantiateMethod = (SplineInstantiate.Method)2;
                float spacing = MathF.Floor(mainBoundaryPrefabSize.x);
                spacing += 0.01f;
                if (spacing <= 0.01f)
                {
                    spacing = 1.01f;//maybe set it to 0.1
                }
                splineInstantiateComponent.MinSpacing = spacing;
            }
        }

    }
    void PlaceCornerBoundaryCaps(GameObject capPrefab, SplineContainer splineContainer)
    {
        for (int i =0; i<splineContainer.Splines.Count;i++)
        {
            Spline spline = splineContainer.Splines[i];
            Vector3 startPOS = spline[0].Position;
            Vector3 endPOS = spline[^1].Position;
            startPOS = splineContainer.transform.TransformPoint(startPOS);
            endPOS = splineContainer.transform.TransformPoint(endPOS);
            Instantiate(capPrefab, startPOS, Quaternion.identity, splineContainer.transform);
            Instantiate(capPrefab, endPOS, Quaternion.identity, splineContainer.transform);
        }
    }
    [Obsolete("GenerateBoundary is deprecated. Use NewGenerateBoundary instead.")]
    void GenerateBoundary(STileBoundaryData tile)
    {
        SBoundaryData mainBoundary = new SBoundaryData();
        Quaternion boundaryROT = Quaternion.identity;
        int splineIndex = 0;
        foreach (var direction in tile.tileBoundaryDictionary.Keys)
        {
            switch (direction)
            {
                case ETileBoundaryCardinal.North:
                    boundaryROT = Quaternion.Euler(0, 0, 0);
                    break;
                case ETileBoundaryCardinal.South:
                    boundaryROT = Quaternion.Euler(0, 0, 0);
                    break;
                case ETileBoundaryCardinal.East:
                    boundaryROT = Quaternion.Euler(0, -90, 0);
                    break;
                case ETileBoundaryCardinal.West:
                    boundaryROT = Quaternion.Euler(0, -90, 0);
                    break;
                case ETileBoundaryCardinal.MAX:
                    break;
                default:
                    break;
            }
            SBoundarySplines boundarySplinesData = tile.tileBoundaryDictionary[direction];
            mainBoundary = new SBoundaryData();
            int mainBourdayIndex = 0;
            var spline = boundarySplinesData.boundarySplineContainer.Splines[splineIndex];
            float splineLength = SplineUtility.CalculateLength(spline, boundarySplinesData.boundarySplineContainer.transform.localToWorldMatrix);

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
                    if (boundarySplinesData.boundarySplineContainer.Spline[1].Position.x != 0 && boundarySplinesData.boundarySplineContainer.Spline[1].Position.z != 0)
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
                for (float z = 0; z < splineLength;)
                {
                    forLoopFailSafe = z;
                    if (Random.Range(0, 100) >= mainBoundary.interruptProbabilityWeight || mainBoundary.interruptPrefab.Count <= 0)
                    {
                        //normal Boundary 
                        if (z + mainBoundaryPrefabSize.x > (splineLength + 0.5))
                        {
                            break;
                        }

                        float evalPOS = z / splineLength;
                        Vector3 pos = boundarySplinesData.boundarySplineContainer.EvaluatePosition(splineIndex, evalPOS);
                        z += mainBoundaryPrefabSize.x;

                        //Quaternion newRot = boundarySplinesData.boundarySplineContainer.Spline[0].Rotation;
                        //float yRot = newRot.eulerAngles.y;
                        //if (yRot != 0) //used for corner Tiles
                        //{
                        //    Spline spline = boundarySplinesData.boundarySplineContainer.Spline;

                        //    newRot = Quaternion.Euler(0, -90, 0);

                        //    if (yRot > 300)
                        //    {
                        //        newRot = Quaternion.Euler(0, 0, 0);
                        //    }

                        //    placedObjectList.Add(Instantiate(mainBoundary.mainBoundaryPrefab, pos, newRot, transform));

                        //}
                        //else
                        {

                            GameObject boundary = Instantiate(mainBoundary.mainBoundaryPrefab, pos, boundaryROT, transform);
                            boundary.transform.SetParent(tile.tile.transform);
                            placedObjectList.Add(boundary);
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
                        Vector3 pos = boundarySplinesData.boundarySplineContainer.EvaluatePosition(splineIndex, evalPOS);
                        z += interruptBoundaryPrefabSize.x;
                        //Quaternion newRot = boundarySplinesData.boundarySplineContainer.Spline[0].Rotation;
                        //float yRot = newRot.eulerAngles.y;
                        //if (yRot != 0) //used for corner Tiles
                        //{
                        //    newRot = Quaternion.Euler(0, -90, 0);
                        //    placedObjectList.Add(Instantiate(interuptPrefab, pos, newRot, transform));
                        //}
                        //else
                        {
                            GameObject boundary = Instantiate(interuptPrefab, pos, boundaryROT, tile.tile.transform);
                            //boundary.transform.SetParent(tile.tile.transform);
                            placedObjectList.Add(boundary);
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
            splineIndex++;
        }
    }
    void CreateEnviromentBox(STileBoundaryData tile)
    {
        //Vector3 tileSize = CalculatePrefabSize(tile.tile);
        float tileSize = tile.tileSize;
        float edgeDistanceZ = ((tileSize * 0.18f));
        float edgeDistanceX = ((tileSize * 0.18f));

        foreach (var direction in tile.tileBoundaryDictionary.Keys)
        {

            Vector3 newSize = new Vector3(2, 2, 2);
            Vector3 newCenter = new Vector3();

            switch (direction)
            {
                case ETileBoundaryCardinal.North:

                    newCenter.z = edgeDistanceZ;
                    newSize.x = (tileSize * 0.5f);
                    break;
                case ETileBoundaryCardinal.South:
                    newCenter.z = -(edgeDistanceZ);
                    newSize.x = (tileSize * 0.5f);
                    break;
                case ETileBoundaryCardinal.East:
                    newCenter.x = (edgeDistanceX);
                    newSize.z = (tileSize * 0.5f);
                    break;
                case ETileBoundaryCardinal.West:
                    newCenter.x = -(edgeDistanceX);
                    newSize.z = (tileSize * 0.5f);
                    break;
                case ETileBoundaryCardinal.MAX:
                    break;
                default:
                    break;
            }
            BoxCollider enviromentBox = tile.tile.AddComponent<BoxCollider>();
            enviromentBox.isTrigger = true;
            enviromentBox.size = newSize;
            enviromentBox.center = newCenter;
        }

    }
    void GenerateEnviroment(STileBoundaryData tile)
    {
        List<SEnviromentArea> envAreaList = new List<SEnviromentArea>();
        //use box colliders to create an area to spawn the enviroment assests
        BoxCollider[] boxList = tile.tile.GetComponents<BoxCollider>();
        foreach (var box in boxList)
        {
            Vector3 minPOS = box.center - box.size * 0.5f;
            Vector3 maxPOS = box.center + box.size * 0.5f;
            SEnviromentArea envArea = new SEnviromentArea();

            envArea.bottomFrontLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, minPOS.z));
            envArea.bottomFrontRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, minPOS.z));
            envArea.bottomBackLeftCorner = box.transform.TransformPoint(new Vector3(minPOS.x, minPOS.y, maxPOS.z));
            envArea.bottomBackRightCorner = box.transform.TransformPoint(new Vector3(maxPOS.x, minPOS.y, maxPOS.z));

            envAreaList.Add(envArea);
        }
        if (enviromentDataList.Count <= 0 || boxList.Length<=0)
            return;

        foreach (var envData in enviromentDataList)
        {
            GameObject enviromentPrefab = envData.enviromentPrefab;
            int numbToSpawn = Random.Range(envData.minSpawnNumber, envData.maxSpawnNumber + 1);
            int pickedList = Random.Range(0, envAreaList.Count);
            Vector3 minPOS;
            Vector3 maxPOS;
            minPOS = envAreaList[pickedList].bottomFrontLeftCorner;
            minPOS.y = transform.position.y;
            maxPOS = envAreaList[pickedList].bottomBackRightCorner;
            maxPOS.y = transform.position.y;
            SpawnObjects
            (
                enviromentPrefab,
                numbToSpawn,
                tile,
                minPOS,
                maxPOS,
                envData.minScale,
                envData.maxScale
            ); 
        }
    }
    void SpawnObjects(GameObject objectToSpawn, int numbToSpawn, STileBoundaryData tile, Vector3 minPosition, Vector3 maxPosition, float minScale, float maxScale, bool randomRotation = true,bool distanceCheck = true, int maxAttempts = 125)
    { 
        bool positionIsValid = false;
        for (int i = 0; i < numbToSpawn; i++)
        {
            float xPOS = 0, yPOS = 0, ZPOS = 0;
            Vector3 worldPos;
            int attempts = 0;

            //loop until it finds a valid place using distanceBetweenObjects or the max attempts reached
            do
            {
                xPOS = Random.Range(minPosition.x, maxPosition.x);
                ZPOS = Random.Range(minPosition.z, maxPosition.z);
                //yPOS = Random.Range(minPosition.y, maxPosition.y);
                worldPos = new Vector3(xPOS, yPOS, ZPOS);
                worldPos = GetTerrainHeight(worldPos);
                if (distanceCheck)
                {
                    positionIsValid = CheckDistanceBetweenObjects(worldPos);
                    if (positionIsValid)
                        positionIsValid = CheckDistanceBetweenObjectAndBoundaries(tile, worldPos);
                }
                else
                {
                    positionIsValid = true;
                }
                attempts++;
                
               
            } while (!positionIsValid && attempts < maxAttempts);
            positionIsValid = true;
            //avoid water
            if (worldPos.y <= -.4f && avoidWater)//TODO hardcoded for now
            {
                positionIsValid = false;
            }
            if(positionIsValid)
                positionIsValid = CheckDistanceBetweenObjectAndBoundaries(tile, worldPos);//force it not to spawn on the boundary
            if (positionIsValid)
            {
                GameObject parent;
                GameObject spawnedObject = null;
                if (objectToSpawn.GetComponent<ItemObject>())
                {
                    if ((objectToSpawn.GetComponent<ItemObject>()._InitDefinition as ItemDefinition).itemType != ItemsGeneric.EItemType.Weapon)
                    {
                        ProgressionManager.Instance.ItemSpawner.Spawn(objectToSpawn.GetComponent<ItemObject>()._InitDefinition as ItemDefinition, 1, worldPos);
                    }
                    else
                    {
                        ProgressionManager.Instance.ItemSpawner.Spawn(objectToSpawn.GetComponent<WeaponObject>()._InitDefinition as WeaponDefinition, 1, worldPos);
                    }
                    placedObjectList.Add(objectToSpawn);
                }
                else
                {
                    parent = tile.tile;
                    spawnedObject = Instantiate(objectToSpawn, worldPos, Quaternion.identity, parent.transform);
                    placedObjectList.Add(spawnedObject);
                }

                placedObjectList[^1].transform.localScale = Vector3.one * Random.Range(minScale, maxScale);
                if (randomRotation)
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
    bool CheckDistanceBetweenObjectAndBoundaries(STileBoundaryData tile, Vector3 objectToCheckPOS)
    {
        //check every spline on tile for room to spawn object
        foreach (var direction in tile.tileBoundaryDictionary.Keys)
        {
            SBoundarySplines boundarySplinesData = tile.tileBoundaryDictionary[direction];

            for (int i = 0; i < boundarySplinesData.boundarySplineContainer.Splines.Count; i++)
            {
                for (float posToCheck = 0; posToCheck < 1; posToCheck += 0.01f)
                {
                    float3 tangent;
                    float3 up;
                    float3 position;
                    boundarySplinesData.boundarySplineContainer.Evaluate(posToCheck, out position, out tangent, out up);
                    if (Vector3.Distance(objectToCheckPOS, position) < distanceBetweenObjects)
                    {
                        return false;
                    }
                }
            }
        }
        return true;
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
    Vector3 GetTerrainHeight(Vector3 startWorldPOS)
    {
        float height = currentTerrain.SampleHeight(startWorldPOS);
        startWorldPOS.y = height + currentTerrain.transform.position.y;//offset

        return startWorldPOS;
    }
}