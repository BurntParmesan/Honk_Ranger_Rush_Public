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

// Ver 0.0.5: 20/01/2026: Felix Turegeon
// +Made class serializable

// Ver  0.0.6: 21/01/2026: Felix Turgeon
// +Added JSON converter attribute

// Ver  0.0.6: 22/01/2026: Felix Turgeon
// +replaced JSON converter attribute with IdentifiableScriptableObjectJsonConverter
// +Made class inherit from IdentifiableScriptableObject so that all definitions have an ID

// Ver  0.0.7: 03/04/2026: Felix Turgeon
// +Added hit effect prefab
#nullable enable
using Newtonsoft.Json;
using StatList;
using UnityEngine;
using UnityEngine.VFX;
[CreateAssetMenu(fileName = "Honk Definition", menuName = "Game Data/Entity Definitions/Generic")]
[JsonConverter(typeof(IdentifiableScriptableObjectJsonConverter))]
public class HonkDefinition : IdentifiableScriptableObject
{
    public string entityName;
    public Sprite? icon;
    public GameObject? prefab;
    public EntityStats defaultStats;
    public AnimatorOverrideController AnimatorOverride;         // Animation
    public GameObject hitEffectPrefab;

}
