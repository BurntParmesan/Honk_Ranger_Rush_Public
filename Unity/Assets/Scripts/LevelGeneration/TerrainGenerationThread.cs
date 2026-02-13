using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
// File created: 13/02/2026
// Author: Samuel Hogan
// This script is responsible for spreading the processing load for generating
// the terrain of a level over multiple threads
//






public class TerrainGenerationThread : MonoBehaviour
{
    private int xStart;
    private int yStart;

    private int xStop;
    private int yStop;

    private float[,,] splatmapData;

    private int mapResolution;

    List<TreeInstance> treeInstanceList = new List<TreeInstance>();

    TerrainGenerator.SProceduralData proceduralData;

    TerrainGenerator terrainGenerator;

    public bool isInitialized = false;

    public bool isFinished = false;

    public struct STerrainGenerationThread : IJob
    {
         public int xStart;
         public int yStart;

         public int xStop;
         public int yStop;

         public float[,,] splatmapData;

         public int mapResolution;

        public NativeArray<TreeInstance> treeInstanceList;// = new List<TreeInstance>();

        public TerrainGenerator.SProceduralData proceduralData;

        //public NativeReference<TerrainGenerator> terrainGenerator;

        bool isInitialized;// = false;

        bool isFinished;// = false;

        //public STerrainGenerationThread(int xStart, int yStart, int xStop, int yStop, ref float[,,] splatmapData, int mapResolution, ref List<TreeInstance> treeInstanceList, TerrainGenerator.SProceduralData proceduralData, TerrainGenerator terrainGenerator)
        //{
        //    this.xStart = xStart;
        //    this.yStart = yStart;
        //    this.xStop = xStop;
        //    this.yStop = yStop;

        //    this.splatmapData = splatmapData;

        //    this.mapResolution = mapResolution;

        //    this.treeInstanceList = treeInstanceList;

        //    this.proceduralData = proceduralData;

        //    this.terrainGenerator = terrainGenerator;

        //    isInitialized = true;

        //    isFinished = false;
        //}


        /*    public struct SEnviromentTerrainData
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
    }*/
        // TODO: HOLY COW THAT IS A LOT OF DATA TO PASS ALONG IF I DO THIS, MAYBE DO INDIVIDUAL STEPS SEPERATELY OR SOMETHING



        public void Execute()
        {
            if (isInitialized == false)
            {
                return;
            }

            TerrainGenerator terrainGenerator = GameObject.FindFirstObjectByType<TerrainGenerator>();

            if (terrainGenerator == null)
            {
                int bp = 0;
                bp++;
            }

            for (int y = yStart; y < yStop; y++)
            {
                for (int x = xStart; x < xStop; x++)
                {
                    proceduralData.x = x;
                    proceduralData.y = y;
                    terrainGenerator.LoadTerrainTextures(ref splatmapData, proceduralData);
                    if (proceduralData.x < mapResolution && proceduralData.y < mapResolution)
                    {
                        terrainGenerator.PlaceBuildingAsset(proceduralData);
                        terrainGenerator.LoadTerrainAssets(ref treeInstanceList, proceduralData);
                        terrainGenerator.SpawnBoundaryShrubbery(proceduralData);
                    }
                }
            }

            isFinished = true;
            return;
            //throw new System.NotImplementedException();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Init(int xStart, int yStart, int xStop, int yStop, ref float[,,] splatmapData, int mapResolution, ref List<TreeInstance> treeInstanceList, TerrainGenerator.SProceduralData proceduralData, TerrainGenerator terrainGenerator)
    {
        this.xStart = xStart;
        this.yStart = yStart;
        this.xStop = xStop;
        this.yStop = yStop;

        this.splatmapData = splatmapData;

        this.mapResolution = mapResolution;

        this.treeInstanceList = treeInstanceList;

        this.proceduralData = proceduralData;

        this.terrainGenerator = terrainGenerator;

        isInitialized = true;
    }

    public bool Run()
    {
        if(isInitialized == false)
        {
            return false;
        }

        //TerrainGenerator terrainGenerator = GameObject.FindFirstObjectByType<TerrainGenerator>();

        if(terrainGenerator == null)
        {
            int bp = 0;
            bp++;
        }

        for (int y = yStart; y < yStop; y++) 
        {
            for(int x = xStart; x < xStop; x++)
            {
                proceduralData.x = x;
                proceduralData.y = y;
                terrainGenerator.LoadTerrainTextures(ref splatmapData, proceduralData);
                if (proceduralData.x < mapResolution && proceduralData.y < mapResolution)
                {
                    terrainGenerator.PlaceBuildingAsset(proceduralData);
                    terrainGenerator.LoadTerrainAssets(ref treeInstanceList, proceduralData);
                    terrainGenerator.SpawnBoundaryShrubbery(proceduralData);
                }
            }
        }

        isFinished = true;
        return true;
    }

}
