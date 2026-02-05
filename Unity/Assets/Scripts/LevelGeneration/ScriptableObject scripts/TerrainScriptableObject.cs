// File Created: 2025/11/01
// Author: Filipe Botelho
// Scriptable Object to hold environment and Unique Environment data
//
// Ver. 0.0.2: 25/11/04: Filipe Botelho
// + decorativeProps
//
// Ver. 0.0.3: 25/12/01: Filipe Botelho
// + Skybox Settings
//
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_TerrainEnviroment", menuName = "Game Data/Level Generation/Terrain Enviroment Data")]
public class TerrainScriptableObject : ScriptableObject
{
    [Header("Enviroment Assests")]
    [Range(0,100)]
    public int enviromentDensity;
    public List<STerrainEnviroment> enviromentData;
    [Range(0, 100)]
    public int decorativePropsDensity;
    public List<SDecorativeProps> decorativePropsData;
    [Range(0, 1000)]
    [Tooltip("Higher the number == Less spawn chance")]
    public int uniqueAssetProbability;
    public List<STerrainUniqueEnviroment> uniqueEnviromentData;
    public List<STerrainEnviroment> boundaryShrubberyData;
    public List<STerrainUniqueEnviroment> boundaryBuildingData;
    [Header("Hill Settings")]
    public AnimationCurve hillSlopes;
    [Range(0f,100f)]
    public float hillMultiplier;
    [Header("Terrain Settings")]
    public List<STerrainLayerData> terrainLayersData;
    [Header("Skybox Settings")]
    public Material MainSkyboxMat;
    [Tooltip("The Clouds in the Sky for example")]
    public List<Material> SkyboxMats;
    public List<Material> ParallaxBGMats;
}