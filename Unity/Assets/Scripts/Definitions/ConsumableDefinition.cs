// File created: 17/10/2025:
// Author: Michael Vogl
// Stores information in items specific to consumables

// Ver 0.0.1: 17/10/2025: Michael Vogl
// +Empty implementation to hand off to Felix

// Ver 0.0.2: 17/10/2025: Felix Turgeon
// +Very filled implementation

using UnityEngine;
using static ConsumableInstance;

[CreateAssetMenu(fileName = "Consumable Definition", menuName = "Game Data/Consumable Definition", order = 3)]
public class ConsumableDefinition : ItemDefinition
{
    public E_ConsumableType consumableType;
    public int consumableValue;
}