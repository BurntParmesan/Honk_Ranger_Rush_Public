// File Created: 11/09/2025
// Author: Michael Vogl
// A generic asset defining basic parameters of an item
//
// Ver. 0.01: 11/09/2025: Michael Vogl
// +Variables to store an item's ID, Name, Description, Icon, if it can be stacked and the asset it uses in-game

// Ver. 0.02: 12/09/2025: Michael Vogl
// +Item Definitions can now be added via the Asset Menu in the editor

// Ver. 0.03: 17/10/2025: Michael Vogl
// +Refactored item defintion to support new inheritance structure
// +ItemDefinition now inherits from HonkDefinition
// +Moved EItemType to SharedMisc because enums cannot be expanded via inheritance

// Ver. 0.04: 22/10/2025: Michael Vogl
// +Unified menuName with other scriptable objects

// Ver. 0.05: 21/01/2026: Felix Turegeon
// +Added JsonConverter attrtibute

// Ver  0.06: 22/01/2026: Felix Turgeon
// +replaced JSON converter attribute with IdentifiableScriptableObjectJsonConverter

// Ver  0.07: 05/02/2026: Filipe Botelho
// +added EItemRarity

using ItemsGeneric;
using Newtonsoft.Json;
using NUnit.Framework;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Item Definition", menuName = "Game Data/Item Definitions/Item", order = 1)]
[JsonConverter(typeof(IdentifiableScriptableObjectJsonConverter))]
public class ItemDefinition : HonkDefinition
{
    public string itemDescription       = "Nada!";
    public bool isStackable             = false;
    public virtual EItemType itemType   => EItemType.Generic;
    public virtual EItemRarity itemRarity => EItemRarity.None;
}