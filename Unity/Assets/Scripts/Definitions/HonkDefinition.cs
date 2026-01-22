// File Created: 17/10/2025
// Author: Michael Vogl
// Most basic version of a definition for a honk entity. This is a ScriptableObject that can be used to create different types of honk entities with predefined stats and properties.
//
// Ver 0.0.1: 17/10/2025: Michael Vogl
// +Initial version
//
// Ver 0.0.2: 20/10/2025: Aimee Shields
// +changed name to entityName to avoid inherit error

// Ver. 0.0.3: 22/10/2025: Michael Vogl
// + Unified menuName with other scriptable objects

// Ver. 0.0.4: 08/11/2025: Felix Turgeon
// + Made default stats not nullable
#nullable enable
using Newtonsoft.Json;
using StatList;
using UnityEditor;
using UnityEngine;
[System.Serializable]
[CreateAssetMenu(fileName = "Honk Definition", menuName = "Game Data/Entity Definitions/Generic")]
[JsonConverter(typeof(ScriptableObjectAssetReferenceJsonConverter))]
public class HonkDefinition : ScriptableObject
{
    public string entityName;
    public Sprite? icon;
    public GameObject? prefab;
    public EntityStats defaultStats;
    public GUID ID = new GUID();
}