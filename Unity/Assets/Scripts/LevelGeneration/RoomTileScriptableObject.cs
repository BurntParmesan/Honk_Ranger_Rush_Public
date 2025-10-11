using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_RoomTileEnviroment", menuName = "Scriptable Objects/Level/Room Enviroment Data")]
public class RoomTileScriptableObject : ScriptableObject
{
    public List<SEnviromentData> enviromentData;
    public List<SBoundaryData> boundaryData;
}