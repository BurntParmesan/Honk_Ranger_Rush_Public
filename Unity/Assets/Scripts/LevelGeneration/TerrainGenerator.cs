using sc.terrain.proceduralpainter;
using System;
using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;
using static TreeEditor.TreeEditorHelper;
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
    None,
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

    [SerializeField] List<STerrainData> terrainDataList = new List<STerrainData>();
    Dictionary<ENodeType, Terrain> terrainDictionary = new Dictionary<ENodeType, Terrain>();
    List<STerrainLayerData> terrainLayerList = new List<STerrainLayerData>();
    ENodeType currentLevelType;

    public void Init(EBiome biome, ENodeType nodeType, bool loadTerrain=true)
    {
        TerrainScriptableObject data = SelectTerrainScriptableObject(biome, nodeType);
        if (data == null)
        {
            Debug.Log("TerrainGenerator: did not find TerrainScriptableObject");
            return;
        }
        terrainLayerList.Clear();
        terrainLayerList.AddRange(data.terrainLayersData);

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
                RandomizeHeightMap();
                CreateHills();
                LoadTerrainTextures();
                LoadTerrainAssests();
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
    void RandomizeHeightMap()
    {
        float initialHeight = 0.015f;
        float minHeight = -.001f;
        float maxHeight = .001f;
        TerrainData terrainData = terrainDictionary[currentLevelType].terrainData;
        
        int heightmapResolution = terrainData.heightmapResolution;
        float[,] heights = new float[heightmapResolution, heightmapResolution];

        for (int y = 0; y < heightmapResolution; y++)
        {
            
            for (int x = 0; x < heightmapResolution; x++)
            {
                if (Random.Range(0, 100) <= 50)
                {
                    heights[y, x] = Random.Range(minHeight, maxHeight) + initialHeight;
                }
                else 
                {
                    heights[y, x] = initialHeight;
                }
                    
            }
        }
        terrainData.SetHeights(0, 0, heights);
    }

    void CreateHills()
    {
        //TODO get level dimentions then generate hills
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
                        case ETerrainLayerModifier.None://default texture
                            {
                                splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = 0.5f;
                            }
                            break;
                        case ETerrainLayerModifier.Height:
                            {
                                float yCord = ((float)y / ((float)terrainData.alphamapHeight - 1));
                                float xCord = (float)x / ((float)terrainData.alphamapWidth-1);
                                float heightVal = terrainData.GetHeight(Mathf.RoundToInt(yCord * terrainData.heightmapResolution), Mathf.RoundToInt(xCord * terrainData.heightmapResolution));   
                                if (heightVal <= terrainLayer.value)
                                {
                                    splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = 0.5f;
                                }     
                            }
                            break;
                        case ETerrainLayerModifier.Slope:
                            {
                                float yCord = (float)y / ((float)terrainData.alphamapHeight-1);
                                float xCord = (float)x / ((float)terrainData.alphamapWidth - 1);
                                float steepnessVal = terrainData.GetSteepness(yCord, xCord);
                                if (terrainLayer.value <= steepnessVal)
                                {
                                    float layerWeight = Mathf.Clamp01( steepnessVal- terrainLayer.value);
                                    splatmapData[x, y, layerList.IndexOf(terrainLayer.terrainLayer)] = layerWeight;
                                }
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
    void LoadTerrainAssests()
    { 
        //TODO place terrain assests from SO and check distance between objects to avoid overlap, check slope and check level dimentions
    }
}
