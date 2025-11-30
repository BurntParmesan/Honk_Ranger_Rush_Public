// Ver. 0.0.2: 10/22/2025: Michael Vogl
// +Unified menuName with all other Scriptable Objects

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
[CreateAssetMenu(fileName = "[BiomeName]_OverworldMap", menuName = "Game Data/Level Generation/Overworld Map Data")]
public class OverworldMapScriptableObject : ScriptableObject
{
    public EBiome biome;
    [ColorUsage(true, true)]
    public Color imageTint;
    public Sprite bossNodeIcon;
    [SerializeField]
    public List<SFloor> floorData;
}