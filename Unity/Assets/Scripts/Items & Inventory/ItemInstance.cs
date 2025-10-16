using UnityEngine;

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

// Ver. 0.05: 29/09/2025: Aimee Shields
// +Added E_ItemType to distinguish between derived classes

public enum E_ItemType
{
    unknown     = 0,
    weapon      = 1,
    consumable = 2
    //  can add other types later! 
}

[System.Serializable]
public class ItemInstance
{
    [SerializeField]
    private ItemDefinition myDefinition;
    private int itemQuantity;
    private int itemDurability;
    private E_ItemType itemType;
    public ItemDefinition Definition { get { return myDefinition; } }
    public int ItemQuantity { get { return itemQuantity; } }
    public int ItemDurability { get { return itemDurability; } }
    public E_ItemType ItemType { get { return itemType; } set { itemType = value; } }
    public GameObject Owner;
    virtual public void Use(object target = null) { }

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
    public void SetOwner(GameObject owner)
    {
        Owner = owner;
    }

    public object? GetOwner()
    {
        if (Owner.GetComponent<PlayerScript>())
        {
            return Owner.GetComponent<PlayerScript>().myPlayerInstance;
        }
        else if (Owner.GetComponent<EnemyInstance>())
        {
            return Owner.GetComponent<EnemyInstance>();
        }
        else
        {
            return null;
        }
    }

    public ItemInstance Data()
    {
        return new ItemInstance(this.myDefinition)
        {
            myDefinition = this.myDefinition,
            itemQuantity = this.itemQuantity,
            itemDurability = this.itemDurability,
            itemType = (E_ItemType)this.itemType,
            Owner = this.Owner
        };
    }
}