using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_[TileType]_TileEnviroment", menuName = "Scriptable Objects/Level/Tile Enviroment Data")]
public class PlaneLevelTileScriptableObject : ScriptableObject
{
    public List<SEnviromentData> enviromentData;
    public List<SBoundaryData> boundaryData;
}