using UnityEngine;

// File Created: 11/09/2025
// Author: Michael Vogl
// A generic asset defining basic parameters of an item
//
// Ver. 0.01: 11/09/2025: Michael Vogl
// +Variables to store an item's ID, Name, Description, Icon, if it can be stacked and the asset it uses in-game

// Ver. 0.02: 12/09/2025: Michael Vogl
// +Item Definitions can now be added via the Asset Menu in the editor

[CreateAssetMenu(fileName = "Item Definition", menuName = "Game Data/Item", order = 1)]
public class ItemDefinition : ScriptableObject
{
    public int itemId;
    public string itemName;
    public string itemDescription;
    public Sprite itemIcon;
    public EStackType itemType = EStackType.Unstackable;
    public GameObject itemPrefab;
}

[System.Serializable]
public enum EStackType
{
    None, 
    Stackable,
    Unstackable 
}

public enum EItemType 
{ 
    None, 
    Weapon, 
    Consumable
}
