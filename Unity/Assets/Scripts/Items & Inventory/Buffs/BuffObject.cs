// File Created: 24/11/2025
// Author: Daniel Azevedo
// A class that contains logic for buffs being spawned
// and added to the player
//
// Ver. 0.01: 24/11/2025: Daniel Azevedo
// +Creating the class
//
// Ver. 0.02: 02/12/2025: Thomas Rozon
// + Moved FixedUpdate into GroundItem script

using InstanceTools;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class BuffObject : ItemObject
{
    //Override base class stuff
    public new BuffInstance honkEntity
    {
        get => (BuffInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    public override void Start()
    {        
        this.Init(SharedTools.CreateBuffInstance((BuffDefinition)_InitDefinition));
    }

    public void Init(BuffInstance myBuffInstance)
    {
        base.Init(myBuffInstance);
    }

    public override void Update()
    {
        base.Update();
    }



    private void OnTriggerEnter(Collider overlaper)
    {
        if (overlaper.tag == "Player")
        {
            PlayerInstance player = GameManager.Instance.PlayerInstance;
            if (player != null)
            {
                honkEntity.OnBuffPickUp(player);
                Destroy(this.transform.parent.gameObject);
            }
        }
    }    
}

#if UNITY_EDITOR
[CustomEditor(typeof(BuffObject))]
public class BuffObjectEditor : ItemObjectEditor
{
    SerializedProperty honkEntityProp;

    protected virtual void OnEnable()
    {
        base.OnEnable();
        honkEntityProp = serializedObject.FindProperty("_honkEntity");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        base.OnInspectorGUI();

        BuffObject myObj = (BuffObject)target;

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
