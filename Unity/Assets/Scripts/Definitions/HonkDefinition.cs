// File Created: 17/10/2025
// Author: Michael Vogl
// Most basic version of a definition for a honk entity. This is a ScriptableObject that can be used to create different types of honk entities with predefined stats and properties.

// Ver 0.0.1: 17/10/2025: Michael Vogl
// +Initial version

using StatList;
using UnityEngine;

[CreateAssetMenu(fileName = "Honk Definition", menuName = "Game Data/Honk Definition")]
public class HonkDefinition : ScriptableObject
{
    public string name;
    public Sprite icon;
    public GameObject prefab;
    public EntityStats? defaultStats;
}