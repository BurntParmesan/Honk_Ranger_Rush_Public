using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ItemInstanceManagement;
using UnityEditor;

// File Created: 11/09/2025
// Author: Michael Vogl
// A MonoBehaviour which creates the item being spawned into the world
//
// Ver. 0.01: 11/09/2025: Michael Vogl
// +Added reference to the item instance
//
// Ver. 0.02: 15/09/2025: Michael Vogl
// +MonoBehaviour now initializes itself if an object is being placed in the world rather than being spawned
// +Wrote custom inspector so that it's easier for everyone to configure objects when they're placed in the world rather than spawned

public class WorldItem : MonoBehaviour
{
    [SerializeField][HideInInspector] public ItemDefinition defaultDefinition;

    private ItemInstance myInstance;
    public ItemInstance MyInstance { get { return myInstance; } }

    //Initializes the item using data from the itemInstance and spawns the ItemDefinition's prefab
    public void Init(ItemInstance newInstance)
    {
        myInstance = newInstance;
    }

    //Constructor for this thing. Calls Init when spawned in
    public WorldItem(ItemInstance newInstance)
    {
        Init(newInstance);
    }

    //When this object is placed instead of spawned, it'll look for an ItemInstance attached to the same object
    public void Start()
    {
        if (myInstance == null)
        {
            if (defaultDefinition != null)
            {
                myInstance = ItemTools.CreateItemInstance(defaultDefinition);
            }
            else
            {
                Debug.LogWarning("No default definition has been set for this item (" + gameObject.name + "). What the heck is this thing!?");
            }
        }
    }
}

//Custom editor extension to help set up the item if it's being placed in the world
[CustomEditor(typeof(WorldItem))]
public class WorldItemEditor : Editor
{
    public override void OnInspectorGUI()
    {
		WorldItem myWorldItem = target as WorldItem;
        DrawDefaultInspector();

        SerializedProperty serializedWorldItem = serializedObject.FindProperty("defaultDefinition");

        if (!EditorApplication.isPlaying)
        {
            GUILayout.Label("Item Configuration", EditorStyles.editorStyles.headerOne);
            EditorGUILayout.HelpBox("This item is being placed in the world rather than spawned. Use this area to configure its' item definition. This area will disappear at runtime once the ItemInstance has been created", MessageType.Info);

            EditorGUILayout.PropertyField(serializedWorldItem, new GUIContent("Vector Object"));

            if (myWorldItem.defaultDefinition != null && myWorldItem.MyInstance == null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Item Details", EditorStyles.editorStyles.bold);
                EditorGUILayout.LabelField("Name: ", myWorldItem.defaultDefinition.itemName);
            }
            else
            {
                EditorGUILayout.HelpBox("No default definition has been set for this item. What the heck is this thing!? There's no item instance! It doesn't exist!", MessageType.Error);
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(myWorldItem);
            }

            serializedObject.ApplyModifiedProperties();
        }    
    }
}