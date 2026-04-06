// File Created: 11/09/202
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
// +Added EItemType to distinguish between derived classes
// Ver. 0.06: 17/10/2025: Michael Vogl
// +Migrated EItemType to SharedMisc.
// +Removed itemQuantity
// +Changed itemDurability and itemType to { get; set; }

// Ver 0.0.7: 21/10/2025: Felix Turgeon
// -Removed GetOwner, as it's no longer needed and was only used by me
// +Made Data virtual to be overridden by the consumable class

// Ver. 0.0.8: 22/10/2025: Michael Vogl
// +EItemType is now initialized in Init()
// +ItemInstance now inherits from HonkCore
// +Removed myDefinition
// +Added override for myDefinition, which will return myDefinition casted as an ItemDefinition automatically

// Ver. 0.0.9: 23/10/2025: Michael Vogl
// +Added nullable tag
// +Added comments to mirror other instance structures
// +Enabled nullable for this script

// Ver. 0.0.10: 02/12/2025: Michael Vogl
// +Added isDropped bool

// Ver. 0.0.11: 02/12/2025: Thomas Rozon
// + Added GroundEffect VisualEffect

// Ver. 0.0.12: 20/01/2026: Felix Turgeon
// +Added support for saving and loading inventory

// Ver. 0.0.13: 21/01/2026: Felix Turegeon
// +Added ItemInstanceJsonConverter 

// Ver. 0.0.14: 22/01/2026: Felix Turegeon
// +updated ItemInstanceJsonConverter to use GameResourceManager

// Ver. 0.0.15: 03/02/2026: Filipe Botelho
// +added EItemRarity itemRarity
// +added itemRarity to Data()

// Ver. 0.0.16: 09/02/2026: Felix Turegeon
// -Removed custom getter and setter for item rarity
// Ver. 0.0.17: 05/04/2026: Felix Turegeon
// -Updated serialization and deserialization of weapons
#nullable enable
using ItemsGeneric;
using Newtonsoft.Json;
using System;
using UnityEngine;
using UnityEngine.VFX;
using static PlayerObject;
[System.Serializable]
[JsonConverter(typeof(ItemInstanceJsonConverter))]
public class ItemInstance : HonkCore
{
    ///                 Base Class Overrides            ///
    //Automatically cast myDefinition as an ItemDefinition
    [JsonIgnore]
    public new ItemDefinition myDefinition
    {
        get => (ItemDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

    //ItemObject to maintain parity with other instance types
    [Newtonsoft.Json.JsonIgnore]
    public ItemObject? honkObject { get; set; } = null;

    ///                 Additional item Data            ///
    [JsonIgnore] public int itemDurability { get; protected set; }
    public EItemType itemType { get; protected set; }
    [Newtonsoft.Json.JsonIgnore] public GameObject? Owner;

    [JsonIgnore] public int itemId;
    [JsonIgnore] public bool isDropped;
    public EItemRarity itemRarity;
    virtual public void Use(GameObject? target = null) 
    { 
        Debug.Log("Use Abstract");
    }
    virtual public void UpdateItem() { }

    //Initializes the ItemInstance by giving it the attributes of its given definition
    //-Separate from ItemInstance constructor so that it can be run whenever if needed
    public void Init(ItemDefinition definition)
    {
        myDefinition = definition;
        itemType = myDefinition.itemType;
    }

    //Constructor for an ItemInstance
    public ItemInstance(ItemDefinition definition)
    {
        Init(definition);
        this.itemId = UnityEngine.Random.Range(0, 32768);
    }
    //used for JSON deserialization
    public void SetOwner(GameObject owner)
    {
        Owner = owner;
    }

    virtual public ItemInstance Data()
    {
        return new ItemInstance(this.myDefinition as ItemDefinition)
        {
            myDefinition = this.myDefinition,
            itemDurability = this.itemDurability,
            itemType = (EItemType)this.itemType,
            itemRarity = this.itemRarity
            //Owner = this.Owner
        };
    }

    virtual public ItemObject Spawn(bool dropped = true)
    {
        Debug.Log("Spawned Object");
        ItemObject newItemObject = GameObject.Instantiate(myDefinition.prefab).GetComponent<ItemObject>();

        newItemObject.Init(this);

        newItemObject.honkEntity = this;
        this.honkObject = newItemObject;

        isDropped = dropped;

        return newItemObject;
    }
    [Newtonsoft.Json.JsonIgnore]
    public VisualEffect groundEffect;
}

public class ItemInstanceJsonConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(ItemInstance);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        var storedVal = reader.Value;
        {
            WeaponInstanceStorageClass? wisc = null;
            try
            {
                wisc = serializer.Deserialize<WeaponInstanceStorageClass>(reader);
            }
            catch (Exception e) { }
            if (wisc != null)
            {
                GameResourceManager.Instance.TryGetDefinitionByID(wisc.weapDef, out ItemDefinition id);

                var inst =  new WeaponInstance(id as WeaponDefinition);
                inst.DamageData = wisc.damageData;
                return inst;
            }
            else
            {
                if(storedVal == null) { return null; }
                string value = storedVal as string;
                GameResourceManager.Instance.TryGetDefinitionByID(value, out ItemDefinition id);

                if (id is WeaponDefinition)
                {
                    return new WeaponInstance(id as WeaponDefinition);
                }
                else if (id is ConsumableDefinition)
                {
                    return new ConsumableInstance(id as ConsumableDefinition);
                }
                else if (id is ItemDefinition)
                {
                    return new ItemInstance(id);
                }
                else
                {
                    throw new JsonSerializationException("Object is not of type ItemInstance");
                }
            }
        }
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        if(value is WeaponInstance wI)
        {
            var storage = new WeaponInstanceStorageClass(wI.Definition.ID, wI.DamageData);
             serializer.Serialize(writer, storage);
            //writer.WriteValue();
        }
        else
        {
            var item = (ItemInstance)value;
            writer.WriteValue(item.Definition.ID);
        }


    }
}
[JsonObject]
class WeaponInstanceStorageClass
{
    public WeaponInstanceStorageClass(string def,DamageData dd )
    {
        weapDef = def;
        damageData = dd;
    }
    [JsonProperty]public string weapDef;
    [JsonProperty] public DamageData damageData;

}