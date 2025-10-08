using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_OverworldMap", menuName = "Scriptable Objects/Level/Overworld Map Data")]
public class OverworldMapScriptableObject : ScriptableObject
{
    public EBiome biome;
    public List<SFloor> floorData;
}
