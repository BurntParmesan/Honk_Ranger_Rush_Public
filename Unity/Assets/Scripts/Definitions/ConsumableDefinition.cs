// File created: 17/10/2025:
// Author: Michael Vogl
// Stores information in items specific to consumables

// Ver 0.0.1: 17/10/2025: Michael Vogl
// +Empty implementation to hand off to Felix

// Ver 0.0.2: 22/10/2025: Michael Vogl
// +itemType is now a virtual variable overriden by child classes such as this one
// +Unified menuName with other scriptable objects

using ItemsGeneric;
using UnityEngine;

[CreateAssetMenu(fileName = "Consumable Definition", menuName = "Game Data/Item Definitions/Consumable", order = 3)]
public class ConsumableDefinition : ItemDefinition
{
    public override EItemType itemType => EItemType.Consumable;
}