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
// Ver. 0.02: 15/09/2025: Michael Vogl
// +Struct is now serializable
//
// Ver. 0.03: 18/09/2025: Michael Vogl
// +Wrote Inventory class
// +Added two remove functions—one to remove by index and another to remove by reference
// +Added an Add function to add an item to the first free slot
// +Converted InventorySlot to a class

[System.Serializable]
public class InventorySlot
{
    [SerializeField] public ItemInstance? itemInstance;
    [SerializeField] public ItemInstance StoredItem { get { return itemInstance; } set { itemInstance = value; } } 
    public int maxStack;

    public void Awake()
    {
        itemInstance = null;
    }

    public bool isOccupied()
    {
        if (itemInstance == null) 
            return false;
        else 
            return true;
    }

    public void StoreItem(ItemInstance newItem)
    {
        itemInstance = newItem.Data();
    }

    public void RemoveItem()
    {
        itemInstance = null;
    }
}

//The class which contains and manages inventory slots
[System.Serializable]
public class Inventory
{
    private int inventorySize = 8;
    public int InventorySize { get { return inventorySize; } set { inventorySize = value; } }

    private List<InventorySlot> inventorySlots = new List<InventorySlot>();
    [SerializeField] public List<InventorySlot> Contents { get { return inventorySlots; } }

    //Initializes the inventory slots
    public void Init()
    {
        for (int x = 0; x < inventorySize; x++)
        {
            inventorySlots.Add(new InventorySlot());
        }
    }

    //Looks for the first free slot and stores an item in it. If there's no space, returns false
    public bool Add(ItemInstance item)
    {
        for (int x = 0; x < inventorySlots.Count; x++)
        {
            if (!inventorySlots[x].isOccupied())
            {
                inventorySlots[x].StoreItem(item);
                return true;
            }
        }
        return false;
    }

    //Remove an item from the inventory by reference. Returns true if success
    public bool Remove(ItemInstance item)
    {
        foreach (InventorySlot inventorySlot in inventorySlots)
        {
            if (inventorySlot.StoredItem == item)
            {
                inventorySlot.RemoveItem();
                return true;
            }
        }
        return false;
    }

    //Remove an item from the inventory by index. Returns true if success
    public bool Remove(int itemIndex)
    {
        try
        {
            inventorySlots[0].RemoveItem();
            return true;
        }
        catch
        {
            return false;
        }
    }
}