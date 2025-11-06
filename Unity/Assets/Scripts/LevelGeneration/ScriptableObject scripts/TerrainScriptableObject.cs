using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_TerrainEnviroment", menuName = "Scriptable Objects/Level/Terrain Enviroment Data")]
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
    [Header("Hill Settings")]
    public AnimationCurve hillSlopes;
    [Range(0f,100f)]
    public float hillMultiplier;
    [Header("Terrain Settings")]
    public List<STerrainLayerData> terrainLayersData;
}