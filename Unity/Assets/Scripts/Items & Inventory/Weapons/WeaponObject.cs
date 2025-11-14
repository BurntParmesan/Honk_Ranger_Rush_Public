// File Created: 10/16/2025
// Author: Michael Vogl
// A script for an object in the game world which an instance inhabits

// Ver 0.0.1: 10/16/2025: Michael Vogl
// +Base imlpementation after refactor
// +Migrated damage updating to this class

// Ver. 0.0.2 14/11/2025: Michael Vogl
// +Cleaned up code for code review

using InstanceTools;
using UnityEditor;
using UnityEngine;

public class WeaponObject : ItemObject
{
    //Override base class stuff
    public new WeaponInstance honkEntity
    {
        get => (WeaponInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    //Initializes the item using data from the WeaponInstance and spawns the WeaponDefinition's prefab
    public void Init(WeaponInstance newInstance)
    {
        base.Init(newInstance);
    }

    //When this object is placed instead of spawned, it'll look for an WeaponInstance attached to the same object
    public override void Start()
    {
        this.Init(SharedTools.CreateWeaponInstance((WeaponDefinition)_InitDefinition));
    }

    public override void Update()
    {
        base.Update();
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(WeaponObject))]
public class WeaponObjectEditor : ItemObjectEditor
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

        WeaponObject myObj = (WeaponObject)target;

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Weapon Configuration", EditorStyles.editorStyles.bold);

            EditorGUILayout.HelpBox("When dropped into the world, this item will initialize using the defined WeaponDefinition.", MessageType.Info);
        }
        serializedObject.ApplyModifiedProperties();
    }
}
#endif