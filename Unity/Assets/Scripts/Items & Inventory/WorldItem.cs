using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// File Created: 11/09/2025
// Author: Michael Vogl
// A MonoBehaviour which creates the item being spawned into the world
//
// Ver. 0.01: 11/09/2025: Michael Vogl
// +Added reference to the item instance
// +

public class WorldItem : MonoBehaviour
{
    private ItemInstance myInstance;
    public ItemInstance MyInstance { get { return myInstance; } }

    //Initializes the item using data from the itemInstance and spawns the ItemDefinition's prefab
    public void Init(ItemInstance newInstance)
    {
        myInstance = newInstance;
        Instantiate(myInstance.Definition.itemPrefab, transform.position, Quaternion.identity);
    }

    public WorldItem(ItemInstance newInstance)
    {
        Init(newInstance);
    }
}