using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
// File Created: 05/11/2025
// Author: Felix Turgeon
// Stores information for defined difficulties;
//
// Ver 0.01: 25/11/2025: Felix Turgeon
// + Added Difficulty Name field
//
// Ver 0.01: 04/12/2025: Michael Vogl
// + Migrated DifficultyDefinitionScriptableObject asset to Game Data\Misc Asset Submenu
//
// Ver 0.02: 24/01/2026: Felix Turgeon
// +Made a child of IdentifiableScriptableObject
//
// Ver 0.03: 16/02/2026: Felix Turgeon
// +added DisplayStrings property
[CreateAssetMenu(fileName = "Difficulty Definition", menuName = "Game Data/Misc")]
[JsonConverter(typeof(IdentifiableScriptableObjectJsonConverter))]
public class DifficultyDefinitionScriptableObject : IdentifiableScriptableObject
{
    public string DifficultyName;
    public DifficultyDefinition Difficulty;
    public List<DifficultyDisplayTypeString> DisplayStrings;
}