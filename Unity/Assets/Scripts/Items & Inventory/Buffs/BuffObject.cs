// File Created: 24/11/2025
// Author: Daniel Azevedo
// A class that contains logic for buffs being spawned
// and added to the player
//
// Ver. 0.01: 24/11/2025: Daniel Azevedo
// +Creating the class

using InstanceTools;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class BuffObject : ItemObject
{
    //Pickup movement
    private float startingYPos = 0.0f;
    private float pickupSpeed = 3.0f;
    private float pickupVariance = 0.5f;
    private float yIncrease = 1.5f;
    private float rotationSpeed = 100.0f;

    //Override base class stuff
    public new BuffInstance honkEntity
    {
        get => (BuffInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    public override void Start()
    {
        startingYPos = transform.position.y + yIncrease;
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

    private void FixedUpdate()
    {
        //Sin movement and rotation for the pickup
        Vector3 pos = transform.position;
        pos.y = Mathf.Sin(pickupSpeed * Time.time) * pickupVariance + startingYPos;
        transform.position = pos;

        Vector3 rot = transform.rotation.eulerAngles;
        rot.y += Time.fixedDeltaTime * rotationSpeed;
        transform.rotation = Quaternion.Euler(rot);
    }

    private void OnTriggerEnter(Collider overlaper)
    {
        if (overlaper.tag == "Player")
        {
            PlayerInstance player = GameManager.Instance.PlayerInstance;
            if (player != null)
            {
                honkEntity.OnBuffPickUp(player);
                Destroy(this.gameObject);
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
