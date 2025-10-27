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

    //Initializes the item using data from the itemInstance and spawns the ItemDefinition's prefab
    public void Init(ItemInstance newInstance)
    {
        base.Init(newInstance);

        honkEntity.honkObject = this;
    }

    //When this object is placed instead of spawned, it'll look for an ItemInstance attached to the same object
    public override void Start()
    {
        base.Start();
        //Initialize honk entity
        if (honkEntity == null)
            Init(SharedTools.CreateItemInstance(honkEntity.myDefinition));
    }

    public override void Update()
    {
        base.Update();
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(ItemObject))]
public class ItemObjectEditor : HonkObjectEditor
{
    SerializedProperty honkEntityProp;

    protected virtual void OnEnable()
    {
        honkEntityProp = serializedObject.FindProperty("_honkEntity");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        base.OnInspectorGUI();

        ItemObject myObj = (ItemObject)target;

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Item Configuration", EditorStyles.editorStyles.bold);

            EditorGUILayout.HelpBox("When dropped into the world, this item will initialize using the defined ItemDefinition.", MessageType.Info);

            if (myObj._InitDefinition != null)
            {
                EditorGUILayout.LabelField("Type:", myObj.honkEntity?.myDefinition?.itemType.ToString());
            }
            else
            {
                EditorGUILayout.HelpBox("No ItemDefinition assigned! Cannot initialize in world.", MessageType.Error);
            }
        }
        serializedObject.ApplyModifiedProperties();
    }
}
#endif