// File Created: 17/10/2025
// Author: Michael Vogl
// An asset defining the basic parameters and stats of an enemy

// Ver 0.0.1: 17/10/2025: Michael Vogl
// + Empty implementation. We might need some extra sauce in here at some point for initialization

// Ver. 0.0.2: 22/10/2025: Michael Vogl
// + Unified menuName with other scriptable objects

// Ver. 0.0.3: 23/10/2025: Michael Vogl
// + Added a list of attacks so that enemies can hold weapons

// Ver. 0.0.4: 05/11/2025: Thomas Rozon
// + Added drop table

// Ver  0.0.5: 21/01/2026: Felix Turgeon
// +Added JSON converter attribute

// Ver  0.0.6: 22/01/2026: Felix Turgeon
// +replaced JSON converter attribute with IdentifiableScriptableObjectJsonConverter
using UnityEngine;
using System.Collections.Generic;
using Newtonsoft.Json;
using AudioEnums;

[CreateAssetMenu(fileName = "Enemy Definition", menuName = "Game Data/Entity Definitions/Enemy")]
[JsonConverter(typeof(IdentifiableScriptableObjectJsonConverter))]
public class EnemyDefinition : HonkDefinition
{
    public List<WeaponDefinition> attacks;
    public EnemyDropTable dropTable;
    //For tutorial
    public Transform StaticSpawnLocation;
    public EAudioEntity myAudioEntity;
}