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

    private void OnTriggerEnter(UnityEngine.Collider other)
    {
        
        // Check if the thing you hit is an entity
        HonkObject otherEntity;
        if (other.gameObject.TryGetComponent<HonkObject>(out otherEntity))
        {
            if (otherEntity.honkEntity is PlayerInstance)
            {
                honkEntity.OnHitTarget(otherEntity.honkEntity);
            }
            else if (otherEntity.honkEntity is EnemyInstance)
            {
                honkEntity.OnHitTarget(otherEntity.honkEntity);
                Debug.Log("Hit Enemy!");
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