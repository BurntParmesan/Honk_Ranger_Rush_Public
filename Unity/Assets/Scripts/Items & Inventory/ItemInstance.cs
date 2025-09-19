using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.Android.Gradle.Manifest;

// File Created: 11/09/2025
// Author: Michael Vogl
// A script representing an item which exists in the world
//
// Ver. 0.01: 11/09/2025: Michael Vogl
// +Added private variables and getters to access the item's quantity, durability and definition
// +Added an Init and ItemInstance constructor to initialize the item
//
// Ver. 0.02: 15/09/2025: Michael Vogl
// +Made myDefinition serialized so that it can be set manually in the inspector for placed (rather than spawned) items
//
// Ver. 0.03: 16/09/2025: Michael Vogl
// +This script is no longer a MonoBehaviour
// +This script is now serializable

// Ver. 0.04: 18/09/2025: Michael Vogl
// +Added Data() function to perform a deep copy of ItemInstance data

[System.Serializable]
public class ItemInstance
{
    [SerializeField]
    private ItemDefinition myDefinition;
    private int itemQuantity;
    private int itemDurability;
    public ItemDefinition Definition { get { return myDefinition; } }
    public int ItemQuantity { get { return itemQuantity; } }
    public int ItemDurability { get { return itemDurability; } }

    //Initializes the ItemInstance by giving it the attributes of its given definition
    //-Separate from ItemInstance constructor so that it can be run whenever if needed
    public void Init(ItemDefinition definition)
    {
        myDefinition = definition;
    }

    //Constructor for an ItemInstance
    public ItemInstance(ItemDefinition definition)
    {
        Init(definition);
    }

    public ItemInstance Data()
    {
        return new ItemInstance(this.myDefinition)
        {
            myDefinition = this.myDefinition,
            itemQuantity = this.itemQuantity,
            itemDurability = this.itemDurability
        };
    }
}