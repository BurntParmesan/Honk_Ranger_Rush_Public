using System;
using System.Collections.Generic;
using UnityEngine;
[Obsolete("PlaneLevelTileGenerator is deprecated. Use TileGenerator instead.")]
public class PlaneLevelTileScriptableObject : ScriptableObject
{
    public List<SEnviromentData> enviromentData;
    public List<SBoundaryData> boundaryData;
}