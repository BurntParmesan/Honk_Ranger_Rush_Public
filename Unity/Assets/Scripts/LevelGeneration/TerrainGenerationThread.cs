using System.Collections.Generic;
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

    public bool isInitialized = false;

    public bool isFinished = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Init(int xStart, int yStart, int xStop, int yStop, ref float[,,] splatmapData, int mapResolution, ref List<TreeInstance> treeInstanceList)
    {
        this.xStart = xStart;
        this.yStart = yStart;
        this.xStop = xStop;
        this.yStop = yStop;

        this.splatmapData = splatmapData;

        this.mapResolution = mapResolution;

        this.treeInstanceList = treeInstanceList;

        isInitialized = true;
    }

    public bool Run()
    {
        if(isInitialized == false)
        {
            return false;
        }
        // do the stuff



        isFinished = true;
        return true;
    }

}
