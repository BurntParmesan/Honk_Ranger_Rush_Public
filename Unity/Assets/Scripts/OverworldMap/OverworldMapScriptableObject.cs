using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
[CreateAssetMenu(fileName = "[BiomeName]_OverworldMap", menuName = "Scriptable Objects/Level/Overworld Map Data")]
public class OverworldMapScriptableObject : ScriptableObject
{
    public EBiome biome;
    [ColorUsage(true, true)]
    public Color imageTint;
    public Sprite bossNodeIcon;
    public List<SFloor> floorData;
}
