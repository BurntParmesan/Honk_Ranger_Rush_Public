// File Created: 17/10/2025
// Author: Michael Vogl
// An asset defining the basic parameters and stats of a player

// Ver 0.0.1: 17/10/2025: Michael Vogl
// + Empty implementation. We might need some extra sauce in here at some point for initialization

// Ver. 0.0.2: 22/10/2025: Michael Vogl
// + Unified menuName with other scriptable objects
using Newtonsoft.Json;
using StatList;
using UnityEngine;

[CreateAssetMenu(fileName = "Player Definition", menuName = "Game Data/Entity Definitions/Player")]
[JsonConverter(typeof(ScriptableObjectAssetReferenceJsonConverter))]
public class PlayerDefinition : HonkDefinition
{
}