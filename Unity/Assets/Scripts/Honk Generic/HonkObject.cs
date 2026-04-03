// File Created: 10/16/2025
// Author: Michael Vogl
// A script for an object in the game world which an instance inhabits

// Ver 0.0.1: 10/16/2025: Michael Vogl
// +Base imlpementation after refactor
// +Migrated damage updating to this class

// Ver 0.0.2: 10/22/2025: Felix Turgeon
// +added null check to honkEntity EntityStats update

// Ver 0.0.3: 10/22/2025: Michael Vogl
// +Added second constructor for converting a HonkCore to a HonkEntity

// Ver 0.0.4: 10/23/2025: Michael Vogl
// +Removed constructors and replaced them with Init()
// +Rewrote custom inspector for default definitions
// +Initialize ourselves if nobody has done it for us

// Ver 0.0.5: 27/23/2025: Michael Vogl
// +Added null check to honkEntity so that the editor doesn't complain

// Ver 0.0.6 10/27/2025: Felix Turgeon
// +Added a lateUpdate function and moved calls to UpdateDamageData into there

// Ver 0.0.7 11/08/2025: Felix Turgeon
// +Removed initialization of instance entity stats in Init

// Ver 0.0.8 01/27/2026: Filipe Botelho
// +switched from MonoBehaviour to AnimatorManager
// Ver  0.0.9: 03/04/2026: Felix Turgeon
// +Added stun effect position as variable instead of searching for transform every time
#nullable enable
using InstanceTools;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.VFX;

public class HonkObject : AnimatorManager
{
    // HonkInstance is the class for the soul/object this object is being inhabited by
    [SerializeField] public HonkEntity honkEntityField;
    [SerializeField][HideInInspector] public HonkDefinition? _InitDefinition;
    public GameObject StunEffectPrefab;
    public GameObject StunEffectPosition;
    public virtual HonkEntity honkEntity
    {
        get => honkEntityField;
        set => honkEntityField = value;
    }

    private Coroutine StaggerCoroutine;

    public bool IsStaggered { get; private set; }
    public float staggerImmunityTime { get; private set; }
    public void Init(HonkCore mySoul)
    {
        honkEntity = (HonkEntity)mySoul;        
    }

    public virtual void Start()
    {
        if (honkEntity == null)
        {
            Debug.Log(gameObject.name + " has no honkEntity (typeof(" + typeof(This).ToString() + ")). Creating one...");
            Init(new HonkInstance(_InitDefinition));
            staggerImmunityTime = 0.0f;
        }
    }

    //Updates in standard deltaTime
    virtual public void Update()
    {
        base.Update();
        if (honkEntity == null)
        {
            Debug.Log(gameObject.name + " has no honkEntity (typeof(" + typeof(This).ToString() + ")). Creating one...");
            Init(new HonkInstance(_InitDefinition));
        }
        if(staggerImmunityTime >= 0.0f && !IsStaggered)
        {
            staggerImmunityTime -= Time.deltaTime;
        }
    }
    virtual public void LateUpdate()
    {
        honkEntity?.EntityStats().UpdateDamageData();
    }

    public void TriggerStagger(float staggerDuration)
    {
        //dont trigger stagger if it's already happening
        if(!IsStaggered && staggerImmunityTime <= 0.0f)
        {
            if(StaggerCoroutine != null)
            {
                StopCoroutine(StaggerCoroutine);
            }
            StaggerCoroutine = StartCoroutine(Stagger(staggerDuration));
        }
    }

    private IEnumerator Stagger(float staggerDuration)
    {
        IsStaggered = true;
        GameObject effect = null;
        //this transform should be parented to the head bone
        if (StunEffectPosition != null)
        {
            Transform t = StunEffectPosition.transform;

            if (GameResourceManager.Instance.TryGetObjectFromPool(StunEffectPrefab, out effect))
            {
                effect.transform.SetParent(t,false);
                effect.SetActive(true);
            }
        }
        yield return new WaitForSeconds(staggerDuration);
        honkEntity?.entityStats.ResetStagger();
        IsStaggered = false;
        staggerImmunityTime = honkEntity.entityStats.staggerImmunityTimeMax;
        if(effect!= null)
        {
            effect.SetActive(false);
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(HonkObject))]
public class HonkObjectEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        HonkObject myHonkObject = (HonkObject)target;
        SerializedProperty honkEntityProp = serializedObject.FindProperty("_InitDefinition");

        DrawDefaultInspector();

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Entity Configuration", EditorStyles.editorStyles.bold);

            EditorGUILayout.HelpBox(
                "Assign a HonkDefinition to define what this world object represents.\n" +
                "This section is editor-only and disappears in Play Mode.",
                MessageType.Info);

            EditorGUILayout.PropertyField(honkEntityProp, new GUIContent("Honk Definition"));

            if (myHonkObject._InitDefinition != null)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Definition Preview", EditorStyles.editorStyles.bold);
                EditorGUILayout.LabelField("Name:", myHonkObject._InitDefinition.entityName);
            }
            else
            {
                EditorGUILayout.HelpBox("No HonkDefinition set!",MessageType.Error);
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(myHonkObject);
            }
        }
        serializedObject.ApplyModifiedProperties();
    }
}
#endif