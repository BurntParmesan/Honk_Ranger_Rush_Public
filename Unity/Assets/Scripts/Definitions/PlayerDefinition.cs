// File Created: 17/10/2025
// Author: Michael Vogl
// An asset defining the basic parameters and stats of a player

// Ver 0.0.1: 17/10/2025: Michael Vogl
// + Empty implementation. We might need some extra sauce in here at some point for initialization

// Ver. 0.0.2: 22/10/2025: Michael Vogl
// + Unified menuName with other scriptable objects

// Ver  0.0.3: 21/01/2026: Felix Turgeon
// +Added JSON converter attribute

// Ver  0.0.4: 22/01/2026: Felix Turgeon
// +replaced JSON converter attribute with IdentifiableScriptableObjectJsonConverter

// Ver  0.0.5: 02/02/2026: Felix Turgeon
// +Added health and stamina consumable definitions
using Newtonsoft.Json;
using UnityEngine;

[CreateAssetMenu(fileName = "Player Definition", menuName = "Game Data/Entity Definitions/Player")]
[JsonConverter(typeof(IdentifiableScriptableObjectJsonConverter))]
public class PlayerDefinition : HonkDefinition
{
    public ConsumableDefinition HealthConsDef;
    public ConsumableDefinition StamConsDef;
}