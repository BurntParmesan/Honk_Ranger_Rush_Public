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
// +Added two remove functions�one to remove by index and another to remove by reference
// +Added an Add function to add an item to the first free slot
// +Converted InventorySlot to a class
//
// Ver. 0.04: 25/09/2025: Michael Vogl
// +Added comments to functions in the Inventory Slot class
// +Wrote body for RemoveItem(), allowing items to be dropped from the inventory and instantiated back into the world
// +Added argument in RemoveItem to determine whether or not an item being removed will be instantiated
// +Wrote code for equipping items to the player's hand
//
// Ver. 0.05: 09/10/2025: Michael Vogl
// +Added item type to set whether this slot supports items or consumables
// +Added itemInstances list to support stacks of items
// +Rewrote all functions to seamlessly support multiple items in a single inventory slot if maxStack > 1
// +Added protection so that only consumables can be added to slots which support consumables (and thus stacks)
//
// Ver. 0.06: 17/10/2025: Michael Vogl
// +Added item type to set whether this slot supports items or consumables
//
// Ver. 0.07: 20/10/2025: Michael Vogl
// +Removed the StoredItem and StoredItems getters, replacing it with StoredItem(), which automatically retrieves the item from a list or individually
// +Added default constructor for an inventory slot so that it's size can be changed on creation
// +Changed everything back from objects to ItemInstances
//
// Ver. 0.08: 22/10/2025: Michael Vogl
// +Reviewed code and removed old, stray and redundant lines
// +InventorySize is now clamped between 1 and 16
// +Added extra safety check to see if an item is a consumable
//
// Ver 0.09: 21/10/2025: Felix Turgeon
// +added stack size property, was introduced before but I think I killed it in a merge oopsies
//
// Ver 0.1: 01/11/2025: Filipe Botelho
// +EquipItem will use (itemInstance.myDefinition as WeaponDefinition) position, rotation and scale to be placed at the correct transform on the player's hand
//

// Ver 0.10: 31/10/2025: Michael Vogl
// +Turned the player hand into a generalized hand in EquipItem and UnequipItem
//
// Ver 0.11: 06/11/2025: Thomas Rozon
// + Assigning weaponHolder to the Hands holder
//
// Ver 0.12: 26/11/2025: Michael Vogl
// + Swapped "equiped" variables with renamed variables to align with refactor
//
// Ver 0.13: 04/12/2025: Thomas Rozon
// + Set isDropped when item is dropped
//
// Ver 0.14: 20/01/2026: Felix Turgeon
// +Added support for saving and loading inventory
//
// Ver 0.15: 21/01/2026: Felix Turgeon
// +added JsonProperty and JsonIgnore attributes
//
// Ver 0.16: 22/01/2026: Felix Turgeon
// +added check on init to prevent creating extra inventory slots
//
// Ver 1.1.2: 26/01/2026: Samuel Hogan
// + Added a raycast check to ensure items cannot be thrown out of bounds
//
// Ver 1.1.3: 04/02/2026: Filipe Botelho
// - removed vfx for ground item, it's handdled in GroundItem
// + switched GameObject to ItemObject for droppedObject and call Init
//
// Ver 1.1.4: 13/02/2026: Michael Vogl
// + Changed method of casting for WeaponObjects from brackets to As
//
// Ver 1.1.5: 20/02/2026: Michael Vogl
// + Fixed the initialization of weapons in the item spawner by actually having it call Spawn(WeaponDefinition) instead of defaulting to ItemDefinition via inheritance (oops)
//
// Ver 1.1.4: 15/02/2026: Filipe Botelho
// + added extra Constructor for other objects to have an inventory that are not a HonkIsntance
//
// Ver. 1.1.5: 11/03/2026: Samuel Hogan
// + Added isStartItem bool arg and check to EquipItem() to only regenerate DamageData if the item is
//      being created in the inventory slot, this should only occur for enemy weapons and the player's
//      starting weapon.
//
// Ver. 1.1.6: 22/03/2026: Samuel Hogan
// + Re-fixed a bug where weapons would have RegenerateDamageData() called every time they were equipped, resetting their damage parameters, removing the effect of rarity.
// Ver. 1.1.7: 5/4/2026: Felix Turegeon
// +Re-added blank constructor for save system to use, fixed bug with saving

//A class which contains a single inventory item
using InstanceTools;
using ItemsGeneric;
using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.VFX;

[System.Serializable]
public class InventorySlot
{

    [Newtonsoft.Json.JsonProperty][SerializeField] private ItemInstance? itemInstance = null;
    [Newtonsoft.Json.JsonProperty][SerializeField] private List<ItemInstance?> itemInstances = new List<ItemInstance?>();
    [SerializeField] public EItemType itemType;
    [SerializeField] public bool isStackable;
    [Newtonsoft.Json.JsonIgnore][SerializeField] public HonkInstance owner;
    public int maxStack = 1;
    [SerializeField]
    [Newtonsoft.Json.JsonIgnore] public int stackSize { get { return itemInstances.Count; } }
    //Constructor for an inventory slot
    public InventorySlot(HonkInstance myOwner, int maxstack = 1)
    {
        owner = myOwner;

        Mathf.Clamp(maxstack, 1, 99);
        maxStack = maxstack;

        //If we can stack more than one item, this is a consumable slot
        if (maxStack > 1)   { isStackable = true;  }
        else                { isStackable = false; }
    }

    public InventorySlot(int maxstack = 1)
    {
        Mathf.Clamp(maxstack, 1, 99);
        maxStack = maxstack;
        if (maxStack > 1) { isStackable = true; }
        else { isStackable = false; }
        itemInstance = null;
        itemInstances = new List<ItemInstance?>();
    }

    [JsonConstructor]
    private InventorySlot()
    {
        maxStack = 1;
        isStackable = false;
        itemInstance = null;
        itemInstances = new List<ItemInstance?>();
    }

    //Initialize the inventory slot
    public void Awake()
    {
        //If we can only put one thing in this inventory slot, we'll be using a single itemInstance
        itemInstance = null;

        //If we can put multiple things in this inventory slot, we'll use a list of itemInstances. There is no initialization
        itemInstances = new List<ItemInstance?>();
    }

    //Do we have room in this inventory slot? 
    //->There are two null checks in the try and catch becuase the Custom Editor needs a different kind of null check since it's not doing it at runtime
    //->We have to check the whole list if there is a stack of items
    public bool isOccupied()
    {
        //If there's only one thing in this inventory slot, we can just check if it's null
        if (maxStack == 1)
        {
            try
            {
                if (itemInstance.myDefinition == null)

                    return false;
                else
                    return true;
            }
            catch
            {
                if (itemInstance == null)
                    return false;
                else
                    return true;
            }
        }

        //If this is a stack of things, we need to check if all the slots are full
        else
        {
            if (itemInstances.Count < maxStack)
                return false;
            return true;
        }
    }

    //Grabs the bottom-most item from the list of items or the item in the slot
    public ItemInstance StoredItem()
    {
        int bp = 1;
        if (maxStack == 1)
        {
            return itemInstance;
        }
        else
        {
            return itemInstances[0];
        }
    }

    //Copies the ItemInstance's data into this inventory slot
    public void StoreItem(ItemInstance newItem)
    {
        int bp = 1;
        if (maxStack == 1)
        {
            itemInstance = newItem.Data();
            
        }
        else if (maxStack > 1)
        {
            itemInstances.Add(newItem.Data());
        }
    }

    public void EquipItem(Hand myHand, bool isStartItem = false, Offhand myOffhand = null)
    {
        //Cannot equip consumables
        if (maxStack > 1 || itemInstance.itemType == EItemType.Consumable)
            return;

        //Attach the item to the equipped's hand, instantiate it      
        if (itemInstance.myDefinition.prefab != null)
        {
            ItemObject equippedItem = itemInstance.Spawn(false);
            equippedItem.honkEntity = this.itemInstance;
            equippedItem.transform.SetParent(myHand.transform, false);
            equippedItem.transform.SetLocalPositionAndRotation(
             (itemInstance.myDefinition as WeaponDefinition).weaponEquippedPosition,
             Quaternion.Euler((itemInstance.myDefinition as WeaponDefinition).weaponEquippedRotation)
            );
            
            equippedItem.transform.localScale = (itemInstance.myDefinition as WeaponDefinition).weaponEquippedScale;

            //if (equippedItem.GetComponentInChildren<OffhandConnector>() != null)
            //{
            //    OffhandConnector connector = equippedItem.GetComponentInChildren<OffhandConnector>();
            //    connector.transform.SetParent(myOffhand.transform, false);
            //    myOffhand.OnObjectConnect(equippedItem, false);
            //}


            //Component.Destroy(equippedItem.GetComponent<Rigidbody>());
            
            if (itemInstance.itemType == EItemType.Weapon)
            {
                WeaponObject theObject = equippedItem as WeaponObject;

                if (theObject == null)
                    return;

                theObject.honkEntity.weaponHolder = myHand.honkEntity;
                theObject.honkEntity.myHand = myHand;

                if ((itemInstance as WeaponInstance).weaponHolder == null)
                {
                    Debug.LogWarning("WeaponHolder was null a second time!");
                    itemInstance.myDefinition.prefab.GetComponent<WeaponObject>().honkEntity.weaponHolder = myHand.honkEntity;
                }
                
                if(isStartItem)
                {
                    if (!GameManager.Instance.shouldLoadSavedData)
                    {
                        theObject.honkEntity.RegenerateDamageData();
                    }
                    //equippedWeapon.RegenerateDamageData();
                }
            }
        }
    }

    //Destroy everything in the player's hand, includng this item's world object
    public void UnequipItem(Hand myHand)
    {
        //Cannot equip consumables
        if (maxStack > 1 || itemInstance.itemType == EItemType.Consumable)
            return;

        foreach (Transform child in myHand.transform)
        {
            GameObject.Destroy(child.gameObject);
        }
    }

    //Drops the item from the player's inventory and spawns it in front of the player
    public void RemoveItem(bool dropItem = false)
    {
        //If there's a stack of items, just remove one from the stack
        if (maxStack > 1)
        {
            if (itemInstances.Count > 0)
            {
                itemInstances.RemoveAt(itemInstances.Count - 1);
            }
            return;
        }
        //If there's only one item in this slot, remove it and drop it if needed
        else
        {
            if (dropItem)
            {
                Transform playerPosition = GameObject.FindGameObjectWithTag("Player").transform;

                Vector3 itemPosition = new Vector3();

                LayerMask layerMask = LayerMask.GetMask("Obstruct");

                RaycastHit obstruction;
                Physics.Raycast(playerPosition.position, playerPosition.forward, out obstruction, 2.0f, layerMask);

                if(obstruction.collider != null)
                {
                    itemPosition = obstruction.point;
                    itemPosition.y = playerPosition.position.y;
                }
                else
                {
                    itemPosition = playerPosition.position + (playerPosition.forward * 2);
                }

                ItemObject droppedObject = GameObject.Instantiate(itemInstance.myDefinition.prefab, itemPosition, playerPosition.rotation, GroundItemContainer.Instance.transform).GetComponent<ItemObject>();
                
                droppedObject.Init(itemInstance);

                if (droppedObject.TryGetComponent<GroundItem>(out GroundItem item))
                {
                    item.isDropped = true;
                }

                //Try to throw the object
                try
                {
                    Rigidbody droppedRigidbody = droppedObject.GetComponent<Rigidbody>();
                    droppedRigidbody.AddExplosionForce(1000.0f, playerPosition.position, 10.0f);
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
}

//The class which contains and manages inventory slots
[System.Serializable]
public class Inventory
{
    [Newtonsoft.Json.JsonProperty] private int inventorySize;
    [Newtonsoft.Json.JsonIgnore]public int InventorySize { get { return inventorySize; } set { inventorySize = value; } }
    [Newtonsoft.Json.JsonIgnore][SerializeField] public HonkInstance owner;
    [Newtonsoft.Json.JsonProperty] private List<InventorySlot> inventorySlots = new List<InventorySlot>();
    [Newtonsoft.Json.JsonIgnore][SerializeField] public List<InventorySlot> Contents { get { return inventorySlots; } }

    //Default constructor for an inventory slot
    public Inventory(int inventorysize = 8)
    {
        inventorySize = Mathf.Clamp(inventorysize, 1, 16);
    }

    //Initializes the inventory slots
    public void Init(HonkInstance owner)
    {

        foreach(InventorySlot i in inventorySlots)
        {
            i.owner = owner;
        }
        int toMake = inventorySize - inventorySlots.Count;
        //substract already created slots created by loading save data
        for (int x = 0; x < toMake; x++)
        {
            inventorySlots.Add(new InventorySlot(owner));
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
            if (inventorySlot.StoredItem() == item)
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