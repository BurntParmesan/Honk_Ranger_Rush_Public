// File Created: 16/09/2025
// Author: Michael Vogl
// A MonoBehaviour which creates ItemInstances and spawns them into the world as a WorldObject.
// It allows the user to spawn items using an externally supplied item definition, one from the list of definitions by index, 
// one from the list of definitions by name or one from the list of definitions by random. The user can also set the quantity
// of items spawned, and optionally set a transform position and rotation for the item, defaulting to the location of the spawner.
//
// Ver. 0.01: 16/09/2025: Michael Vogl
// + Wrote outline for custom inspector
// + Wrote interfaces for spawning items from various origins
//
// Ver. 0.03: 17/09/2025: Michael Vogl
// + Created ItemInstanceManagement class and added CreateItemInstance function which can be called anywhere
//
// Ver. 0.04: 18/09/2025: Michael Vogl
// + Renamed ItemInstanceManagement to InstanceTools
// + Renamed ItemTools to SharedTools
// + Renamed ItemTools to SharedTools
// + Moved InstanceTools to its own script
//
// Ver. 0.05: 23/10/2025: Michael Vogl
// + Removed references to WorldItem, switching them over to ItemObject after the refactor
//
// Ver. 0.06: 03/02/2026: Filipe Botelho
// + added GroundItemContainer.Instance.transform as a parent of the object
// + added groundItem.isDropped = true when item is spawned
// + added SpawnWeapons
//
// Ver. 0.06: 20/02/2025: Michael Vogl
// + Added a switch statement to read the item type so that the correct Spawn() function is called
//
// Ver. 0.07: 16/02/2026: Filipe Botelho
// + added logic to spawn an item on start if placed in the game world

// Ver. 0.08: 09/02/2026: Felix Turegeon
// +added call to RegenerateDamageData when spawning a weapon
//
// Ver. 0.1.1: 27/02/2026: Samuel Hogan
// + Spawned weapons will adjust their damage, knockback, stagger, and cooldown based on rarity before they are spawned
//
// Ver. 0.1.2: 06/04/2026: Samuel Hogan
// - Removed call to adjust parameters by wqeapon rarity when spawning a weapon, it is now done in RegenerateDamageData()
#nullable enable
using EditorStyles;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using InstanceTools;
using UnityEngine.VFX;
using ItemsGeneric;
using Unity.VisualScripting;
using System.Collections;

public class ItemSpawner : MonoBehaviour
{
    [System.Serializable]
    struct SItemSpawnerData
    {
        public ItemDefinition itemDefinition;
        public EItemRarity ItemRarity; //None will use to progression manager
    }
    [SerializeField] SItemSpawnerData spawnOnStart = new SItemSpawnerData();
    [SerializeField][HideInInspector] private List<ItemDefinition> items = new List<ItemDefinition>();

    struct ItemToSpawnData
    {
        public ItemDefinition itemDefinition;
        public int quantity;
        public Vector3 itemPosition;
    }

    private ItemToSpawnData spawnData = new ItemToSpawnData();

    //////////////////////////////////////////////////////////
    ///                 Item Spawning Interfaces           ///
    //////////////////////////////////////////////////////////

    private void Start()
    {
        if (!spawnOnStart.Equals(new SItemSpawnerData()))
        {
            switch (spawnOnStart.itemDefinition.itemType)
            {
                case EItemType.None:
                    break;
                case EItemType.Generic:
                case EItemType.Consumable:
                case EItemType.Buff:
                    Spawn(spawnOnStart.itemDefinition, 1, transform.position, Quaternion.identity, true, spawnOnStart.ItemRarity);
                    break;
                case EItemType.Weapon:
                    Spawn((WeaponDefinition)spawnOnStart.itemDefinition, 1, transform.position, Quaternion.identity, true, spawnOnStart.ItemRarity);
                    break;
                default:
                    break;
            }
        } 
    }
    //Spawns an item using any external item
    public List<ItemObject> Spawn(ItemDefinition item,  int quantity = 1, Vector3 itemPosition = default(Vector3), Quaternion itemRotation = default(Quaternion), bool isDroped=true,EItemRarity forcedRarity = EItemRarity.None)
    {
        List<ItemObject> itemObjectList = new List<ItemObject>();
        for (int i = 0; i < quantity; i++)
            itemObjectList.Add(SpawnItem(item, itemPosition, itemRotation, isDroped, forcedRarity));
        return itemObjectList; 
    }

    public void DelayedSpawnTrigger(float delay, ItemDefinition item, int quantity = 1, Vector3 itemPosition = default(Vector3), Quaternion itemRotation = default(Quaternion), bool isDroped = true, EItemRarity forcedRarity = EItemRarity.None)
    {
        spawnData.itemDefinition = item;
        spawnData.quantity = quantity;
        spawnData.itemPosition = itemPosition;

        Invoke("DelayedSpawn", delay);
    }

    public void DelayedSpawn()
    {
        Spawn(spawnData.itemDefinition, spawnData.quantity, spawnData.itemPosition);
    }



    public List<WeaponObject> Spawn(WeaponDefinition item, int quantity = 1, Vector3 itemPosition = default(Vector3), Quaternion itemRotation = default(Quaternion), bool isDroped = true, EItemRarity forcedRarity = EItemRarity.None)
    {
        List<WeaponObject> weaponObjectList = new List<WeaponObject>();
        for (int i = 0; i < quantity; i++)
            weaponObjectList.Add(SpawnWeapon(item, itemPosition, itemRotation, isDroped, forcedRarity));
        return weaponObjectList;
    }
    //Spawns an item using the name of an item from this spawner's internal list
    public void Spawn(string name, int quantity = 1, Vector3 itemPosition = default(Vector3), Quaternion itemRotation = default(Quaternion))
    {
        ItemDefinition item = GetItemByName(name);
        if (item != null)
        {
            for (int i = 0; i < quantity; i++)
                SpawnItem(item, itemPosition, itemRotation);
        }
    }

    //Spawns an item using the index of an item in the item list
    public void Spawn(int itemIndex, int quantity = 1, Vector3 itemPosition = default(Vector3), Quaternion itemRotation = default(Quaternion))
    {
        if (itemIndex >= 0 && itemIndex < items.Count)
        {
            for (int i = 0; i < quantity; i++)
                SpawnItem(items[itemIndex], itemPosition, itemRotation);
        }
    }

    //Spawns a random item from the list
    public void SpawnAny(int quantity = 1, Vector3 itemPosition = default(Vector3), Quaternion itemRotation = default(Quaternion))
    {
        for (int i = 0; i < quantity; i++)
            SpawnItem(items[UnityEngine.Random.Range(0, items.Count)], itemPosition, itemRotation);
    }

    //////////////////////////////////////////////////////////
    ///                 Item Spawning                      ///
    //////////////////////////////////////////////////////////

    //Internal function which creates the ItemInstance and spawns the item
    private ItemObject SpawnItem(ItemDefinition item, Vector3 itemPosition, Quaternion itemRotation, bool isDroped = true, EItemRarity forcedRarity = EItemRarity.None)
    {
        ItemInstance newItemInstance = SharedTools.CreateItemInstance(item);

        //If the item position is using the default argument, set it to the spawner's transform 
        if (itemPosition == default(Vector3))
            itemPosition = transform.position;

        if (itemRotation == default(Quaternion))
            itemRotation = transform.rotation;

        ItemObject spawnedItem = Instantiate(newItemInstance.myDefinition.prefab, itemPosition, itemRotation, GroundItemContainer.Instance.transform).GetComponent<ItemObject>();
        spawnedItem.Init(newItemInstance);
        spawnedItem.honkEntity.itemRarity = (forcedRarity == EItemRarity.None) ? ProgressionManager.Instance.RequestItemRarity() : forcedRarity;
        if (isDroped && spawnedItem.TryGetComponent<GroundItem>(out GroundItem groundItem))
        {
            groundItem.isDropped = true;
        }
        return spawnedItem;
    }
    private WeaponObject SpawnWeapon(WeaponDefinition item, Vector3 itemPosition, Quaternion itemRotation, bool isDroped = true, EItemRarity forcedRarity = EItemRarity.None)
    {
        WeaponInstance newItemInstance = SharedTools.CreateWeaponInstance(item);

        //If the item position is using the default argument, set it to the spawner's transform 
        if (itemPosition == default(Vector3))
            itemPosition = transform.position;

        if (itemRotation == default(Quaternion))
            itemRotation = transform.rotation;

        WeaponObject spawnedItem = Instantiate(newItemInstance.myDefinition.prefab, itemPosition, itemRotation, GroundItemContainer.Instance.transform).GetComponent<WeaponObject>();
        spawnedItem.Init(newItemInstance);
        spawnedItem.honkEntity.itemRarity = (forcedRarity == EItemRarity.None) ? ProgressionManager.Instance.RequestItemRarity() : forcedRarity;

        newItemInstance.RegenerateDamageData();

        if (isDroped && spawnedItem.TryGetComponent<GroundItem>(out GroundItem groundItem))
        {
            groundItem.isDropped = true;
        }
        return spawnedItem;
    }
    //////////////////////////////////////////////////////////
    ///                     Utilities                      ///
    //////////////////////////////////////////////////////////

    //Attempts to find and return an item from the list of items by name. Nullable
    public ItemDefinition? GetItemByName(string name)
    {
        foreach (ItemDefinition item in items)
        {
            if (item.name == name) return item;
        }
        
        return null;
    }
}

#if UNITY_EDITOR
//Custom editor tools
[CustomEditor(typeof(ItemSpawner))]
public class ItemSpawnerInspector : Editor
{
    SerializedProperty serializedItems;

    //Populate the list of items using the list of spawnable definitions
    void OnEnable()
    {
        serializedItems = serializedObject.FindProperty("items");
    }

    public override void OnInspectorGUI()
    {
        //Draw the default GUI and update the list of items
        DrawDefaultInspector();
        serializedObject.Update();

        ItemSpawner myItemSpawner = target as ItemSpawner;

        GUILayout.Label("Item Spawner", editorStyles.headerOne);
        GUILayout.Label("Spawnable Items", editorStyles.headerTwo);

        //Creates a list of items that can be spawned in the UI
        for (int i = 0; i < serializedItems.arraySize; i++)
        {
            SerializedProperty element = serializedItems.GetArrayElementAtIndex(i);

            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.PropertyField(element, GUIContent.none);

            if (EditorApplication.isPlaying)
            {
                if (GUILayout.Button("Spawn", GUILayout.Width(60)))
                {
                    var spawner = (ItemSpawner)target;
                    var definition = element.objectReferenceValue as ItemDefinition;
                    if (definition != null)
                    {
                        EItemType ITEM_TYPE = definition.itemType;
                        switch (ITEM_TYPE)
                        {
                            case EItemType.Weapon:
                                Debug.Log("[Spawner]: Spawning "+ definition.name +" as a weapon");
                                spawner.Spawn(definition as WeaponDefinition);
                                break;
                            case EItemType.Consumable:
                            case EItemType.Buff:
                            case EItemType.Generic:
                            case EItemType.None:
                                Debug.Log("[Spawner]: Spawning "+ definition.name +" as an Item");
                                spawner.Spawn(definition);
                                break;
                        }
                    }
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("Add Item"))
        {
            serializedItems.InsertArrayElementAtIndex(serializedItems.arraySize);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
#endif