using UnityEngine;
using System.Collections.Generic;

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
//
// Ver. 0.04: 25/09/2025: Michael Vogl
// +Added comments to functions in the Inventory Slot class
// +Wrote body for RemoveItem(), allowing items to be dropped from the inventory and instantiated back into the world
// +Added argument in RemoveItem to determine whether or not an item being removed will be instantiated
// +Wrote code for equipping items to the player's hand

//A class which contains a single inventory item
[System.Serializable]
public class InventorySlot
{
    [SerializeField] public ItemInstance? itemInstance;
    [SerializeField] public ItemInstance StoredItem { get { return itemInstance; } set { itemInstance = value; } } 
    public int maxStack;

    //Initialize the inventory slot
    public void Awake()
    {
        itemInstance = null;
    }

    //Do we have room in this inventory slot? 
    public bool isOccupied()
    {
        if (itemInstance == null) 
            return false;
        else 
            return true;
    }

    //Copies the ItemInstance's data into this inventory slot
    public void StoreItem(ItemInstance newItem)
    {
        itemInstance = newItem.Data();
    }

    public void EquipItem(GameManager gameManager)
    {
        GameObject playerHand = gameManager.playerInstance.playerScript.playerHand.gameObject;
        GameObject equippedItem = GameObject.Instantiate(itemInstance.Definition.itemPrefab, playerHand.transform.position, playerHand.transform.rotation);
        equippedItem.transform.SetParent(playerHand.transform);

        Component.Destroy(equippedItem.GetComponent<Rigidbody>());
        equippedItem.transform.localScale *= 0.5f;
    }

    public void UnequipItem(GameManager gameManager)
    {
        foreach (Transform child in gameManager.playerInstance.playerScript.playerHand.transform)
        {
            GameObject.Destroy(child);
        }
    }

    //Drops the item from the player's inventory and spawns it in front of the player
    public void RemoveItem(bool dropItem = false)
    {
        if (dropItem)
        {
            //Instantiate the object
            Transform dropPosition = GameObject.FindGameObjectWithTag("Player").transform;
            GameObject droppedObject = GameObject.Instantiate(itemInstance.Definition.itemPrefab, dropPosition.position + (dropPosition.forward * 2), dropPosition.rotation);

            //Try to throw the object
            try
            {
                Rigidbody droppedRigidbody = droppedObject.GetComponent<Rigidbody>();
                droppedRigidbody.AddExplosionForce(1000.0f, dropPosition.position, 10.0f);
            }
            catch
            {
                Debug.LogWarning("No rigidbody found on dropped object");
            }

            //TODO: Throwing objects does damage
        }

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