using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

// File Created: 11/09/2025
// Author: Michael Vogl
// A struct which stores inventory item data
//
// Ver. 0.01: 11/09/2025: Michael Vogl
// +Added functions to store and remove items
// +Added function and getters to return the stored item and check if the inventory is occupied
// +Added reference to the itemInstance this slot stores
// Ver. 0.02: 15/09/2025: Michael Vogl
// +Struct is now serializable

[System.Serializable]
public struct InventorySlot
{
    [SerializeField]
    public ItemInstance? itemInstance;
    public ItemInstance StoredItem { get { return itemInstance; } }
    public int maxStack;

    public void Awake()
    {
        itemInstance = null;
    }

    public bool isOccupied()
    {
        if (itemInstance.Definition == null) 
            return false;
        else 
            return true;
    }

    public void StoreItem(ItemInstance newItem)
    {
        if (!isOccupied())
        {
            itemInstance = newItem;
        }
    }

    public void RemoveItem()
    {
        itemInstance = null;
    }
}