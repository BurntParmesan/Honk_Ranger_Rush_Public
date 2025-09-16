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
//
// Ver. 0.02: 16/09/2025: Félix Turgeon
// +Added SerializeField attributes to itemInstance and Stored item for UI Binding

public struct InventorySlot
{
    [SerializeField]
    private ItemInstance itemInstance;
    [SerializeField]
    public ItemInstance StoredItem { get { return itemInstance; } }
    public int maxStack;

    public bool isOccupied() { return StoredItem != null; }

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