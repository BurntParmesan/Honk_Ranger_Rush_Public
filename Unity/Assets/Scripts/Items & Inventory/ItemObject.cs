// File Created: 22/09/2025
// Author: Michael Vogl
// Reimplementation of WorldItem
//
// Ver. 0.01: 22/09/2025: Michael Vogl
// +Basic implementation of an ItemObject, migrating the code from WorldItem
//
// Ver. 0.02: 23/09/2025: Michael Vogl
// +Added myAnimator to support item animations

using InstanceTools;
using NUnit.Framework;
using PrimordialInterfaces;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using System.Collections.Generic;

public class ItemObject : HonkObject
{
    public Animator myAnimator;

    //Override base class stuff
    ItemInstance _honkEntity;
    public new ItemInstance honkEntity
    {
        get => (ItemInstance)_honkEntity;
        set => _honkEntity = value;
    }
    public ItemObject(ItemInstance mySoul) : base(mySoul)
    {
        honkEntity = mySoul;
        honkEntity.honkObject = this;
        Init(mySoul);
    }

    //Initializes the item using data from the itemInstance and spawns the ItemDefinition's prefab
    public void Init(ItemInstance newInstance)
    {
        honkEntity = newInstance;
    }

    //When this object is placed instead of spawned, it'll look for an ItemInstance attached to the same object
    public virtual void Start()
    {
        //Initialize honk entity
        if (honkEntity == null)
        {
            if (honkEntity != null)
            {
                honkEntity = SharedTools.CreateItemInstance(honkEntity.myDefinition);
            }
            else
            {
                Debug.LogWarning("No default definition has been set for this item (" + gameObject.name + "). What the heck is this thing!?");
            }
        }

        myAnimator = gameObject.GetComponent<Animator>();
    }
}

#if UNITY_EDITOR
//Custom editor extension to help set up the item if it's being placed in the world
[CustomEditor(typeof(ItemObject))]
public class ItemObjectEditor : Editor
{
    public override void OnInspectorGUI()
    {
        ItemObject myItemObject = target as ItemObject;
        DrawDefaultInspector();

        SerializedProperty serializedItemObject = serializedObject.FindProperty("defaultDefinition");

        if (!EditorApplication.isPlaying)
        {
            GUILayout.Label("Item Configuration", EditorStyles.editorStyles.headerOne);
            EditorGUILayout.HelpBox("This item is being placed in the world rather than spawned. Use this area to configure its' item definition. This area will disappear at runtime once the ItemInstance has been created", MessageType.Info);

            EditorGUILayout.PropertyField(serializedItemObject, new GUIContent("Vector Object"));

            if (myItemObject.honkEntity.myDefinition != null && myItemObject.honkEntity == null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Item Details", EditorStyles.editorStyles.bold);
                EditorGUILayout.LabelField("Name: ", myItemObject.honkEntity.myDefinition.name);
            }
            else
            {
                EditorGUILayout.HelpBox("No default definition has been set for this item. What the heck is this thing!? There's no item instance! It doesn't exist!", MessageType.Error);
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(myItemObject);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif