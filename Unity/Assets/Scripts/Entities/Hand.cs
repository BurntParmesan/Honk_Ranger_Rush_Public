// File Created: 02/10/2025
// Author: Michael Vogl
// This is just here so that I can do a GameObject.GetComponent()
//
// Ver. 0.01: 02/10/2025: Michael Vogl
// +Exists for the sake of existing
//
// Ver. 0.02: 06/11/2025: Michael Vogl
// +Added honkEntity as weapon holder
//
// Ver. 0.03: 24/11/2025: Michael Vogl
// +Wrote a custom inspector to make it more clear what the attack field does

#nullable enable
using ItemsGeneric;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.VFX;

public class Hand : MonoBehaviour
{
    //for if we want this hand to only have a specific kind of weapon
    public WeaponDefinition? attack;
    public HonkInstance honkEntity;
    [Header("Weapon Effect Configuration")]
    public GameObject SwingEffect;
    Coroutine WeaponEffectCoroutine;
    public Vector3 InitialHandOffset;
    private void Start()
    {
        InitialHandOffset = honkEntity.honkObject.transform.position - transform.position;
        InitialHandOffset.y = 0;
    }
    public void PlayWeaponEffect(EWeaponType AttackType, float EffectDuration)
    {
        if (SwingEffect)
        {
            SwingEffect.GetComponent<VisualEffect>().enabled = true;
        }

        if (WeaponEffectCoroutine != null)
        {
            StopCoroutine(WeaponEffectCoroutine);
        }
        WeaponEffectCoroutine = StartCoroutine(UpdateWeaponEffect(AttackType, (EffectDuration > 0.0f ? EffectDuration : 0.75f)));

    }

    IEnumerator UpdateWeaponEffect(EWeaponType AttackType, float effectDuration)
    {
        while ((effectDuration -= Time.deltaTime) > 0.0f)
        {
            yield return null;
        }
        StopWeaponEffect(AttackType);
    }

    public void StopWeaponEffect(EWeaponType AttackType)
    {
        if (SwingEffect)
        {
            SwingEffect.GetComponent<VisualEffect>().enabled = false;
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(Hand))]
public class HandEditor : Editor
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

        Hand myObj = (Hand)target;

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.Space(10);

            if (myObj.attack != null)
            {
                EditorGUILayout.HelpBox("This hand can only use a "+myObj.attack.entityName.ToString(), MessageType.Info);
            }
            else
            {
                EditorGUILayout.HelpBox("Optional field \"Attack\" is not set. This hand can use any attack.", MessageType.Info);
            }
        }
        serializedObject.ApplyModifiedProperties();
    }
}
#endif