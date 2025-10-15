using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_TileEnviroment", menuName = "Scriptable Objects/Level/Tile Enviroment Data")]
public class TileScriptableObject : ScriptableObject
{
    public List<SEnviromentData> enviromentData;
    public List<SBoundaryData> boundaryData;
    public List<SUniqueEnviromentData> uniqueEnviromentData;
}