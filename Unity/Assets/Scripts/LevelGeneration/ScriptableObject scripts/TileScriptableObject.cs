// File Created: 10/07/2025
// Author: Filipe Botelho
// Scriptable Object to hold environment, Boundary and Unique Environment data
//
// Ver. 0.0.1: 10/07/2025: Filipe Botelho
// +map SO, TileGeneration So, load new maps on boss defeat
//
// Ver. 0.0.2: 10/09/2025: Filipe Botelho
// +Fixe loading new maps and image texture map SO
//
// Ver. 0.0.3: 10/13/2025: Filipe Botelho
// +Spawn unique GameObject options on tiles
//
// Ver. 0.0.4: 10/22/2025: Michael Vogl
// +Added all the header stuff you see above based on Git commit messages
// +Unified menuName with other scriptable objects

using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_TileEnviroment", menuName = "Game Data/Level Generation/Tile Enviroment Data")]
public class TileScriptableObject : ScriptableObject
{
    public List<SEnviromentData> enviromentData;
    public List<SBoundaryData> boundaryData;
    public List<SUniqueObjectData> uniqueObjectData;
    public List<SDecorativeProps> decorativePropsData;
}