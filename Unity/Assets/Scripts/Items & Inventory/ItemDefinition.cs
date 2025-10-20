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
using ItemsGeneric;
using UnityEngine;



[System.Serializable]
[CreateAssetMenu(fileName = "Item Definition", menuName = "Game Data/Item Definition", order = 2)]
public class ItemDefinition : HonkDefinition
{
    public string itemDescription       = "Nada!";
    public bool isStackable             = false;
    public EItemType itemType           = EItemType.None;
}