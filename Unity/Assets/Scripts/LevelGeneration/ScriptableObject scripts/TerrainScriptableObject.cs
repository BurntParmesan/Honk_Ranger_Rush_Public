using sc.terrain.proceduralpainter;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_TerrainEnviroment", menuName = "Scriptable Objects/Level/Terrain Enviroment Data")]
public class TerrainScriptableObject : ScriptableObject
{
    public List<SEnviromentData> enviromentData;
    public List<SUniqueEnviromentData> uniqueEnviromentData;
    public List<STerrainLayerData> terrainLayersData;
    //TODO number of lakes/rivers
}