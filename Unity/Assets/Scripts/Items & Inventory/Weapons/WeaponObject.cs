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

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();
    }

    private void OnCollisionEnter(Collision collision)
    {

        // Check if the thing you hit is an entity
        HonkObject otherEntity;
        if (collision.gameObject.TryGetComponent<HonkObject>(out otherEntity))
        {
            if (otherEntity.honkEntity is PlayerInstance)
            {
                honkEntity.OnHitTarget(otherEntity.honkEntity);
            }
        }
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