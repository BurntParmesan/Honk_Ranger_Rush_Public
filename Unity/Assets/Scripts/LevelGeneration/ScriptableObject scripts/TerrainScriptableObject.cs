using sc.terrain.proceduralpainter;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_TerrainEnviroment", menuName = "Scriptable Objects/Level/Terrain Enviroment Data")]
public class TerrainScriptableObject : ScriptableObject
{
    [Header("Enviroment Assests")]
    [Range(0,100)]
    public int enviromentDensity;
    public List<STerrainEnviroment> enviromentData;
    public List<SUniqueEnviromentData> uniqueEnviromentData;
    [Header("Hill Settings")]
    public AnimationCurve hillSlopes;
    [Range(0f,100f)]
    public float hillMultiplier;
    [Header("Terrain Settings")]
    public List<STerrainLayerData> terrainLayersData;
}