// File Created: 22/10/2025
// Author: Michael Vogl
// Reimplementation of WorldItem
//
// Ver. 0.01: 22/10/2025: Michael Vogl
// +Basic implementation of an ItemObject, migrating the code from WorldItem
//
// Ver. 0.02: 23/10/2025: Michael Vogl
// +Added myAnimator to support item animations
//
// Ver. 0.03: 27/10/2025: Michael Vogl
// +Fixed inheritance and access protection
// +Fixed Init() call to use the proper _InitDefinition
//
// Ver. 0.04: 29/01/2026: Filipe Botelho
// - removed Animator, placed AnimatorOverrideController in WeaponDefinition instead
//
// Ver. 0.05: 03/02/2026: Filipe Botelho
// - removed Init call in Start()

using InstanceTools;
using NUnit.Framework;
using PrimordialInterfaces;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using System.Collections.Generic;
using UnityEngine.VFX;

public class ItemObject : HonkObject
{
    //Override base class stuff
    protected ItemInstance _honkEntity;
    public new ItemInstance honkEntity
    {
        get => _honkEntity;
        set => _honkEntity = value;
    }

    //Initializes the item using data from the itemInstance and spawns the ItemDefinition's prefab
    public void Init(ItemInstance newInstance)
    {
        honkEntity = newInstance;
        honkEntity.honkObject = this;
        if (GetComponent<VisualEffect>())
        {
            honkEntity.groundEffect = GetComponent<VisualEffect>();
        }
    }

    //When this object is placed instead of spawned, it'll look for an ItemInstance attached to the same object
    public override void Start()
    {
        //Initialize honk entity
        //Init(SharedTools.CreateItemInstance((ItemDefinition)_InitDefinition));
        if (honkEntity == null)
        {
            GroundItem myGroundItem = gameObject.AddComponent<GroundItem>();
            myGroundItem.isDropped = true;
            
            Init(SharedTools.CreateItemInstance((ItemDefinition)_InitDefinition));
            honkEntity.isDropped = true;
        }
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