
// Ver. 0.02: 26/11/2025: Michael Vogl
// +Added inspector header for debug objects
// +Added Transform for fire position
//
// Ver. 0.03: 03/02/2026: Filipe Botelho
// - removed Init call in Start()
//
// Ver. 0.04: 02/09/2026: Michael Vogl
// - WeaponObject now checks if it was dropped and will not run the Init call

using InstanceTools;
using UnityEditor;
using UnityEngine;

public class WeaponObject : ItemObject
{
    [Header("Projectile Configuration")]
    public Transform? firePosition;
    [Header("Debug Values")]
    [Range(0.0f, 1.0f)]
    public float alpha = 0.5f;
    public bool gizmosEnabled = true;
    Vector3 size;
    Vector3 pos;
    Quaternion rot = Quaternion.identity;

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
        //TODO: REPLACE THIS WITH A CHECK TO SEE IF IT WAS DROPPED OR NOT. STORE THE DROPPED STATE IN THE INSTANCE
        if (!honkEntity.isDropped)
            this.Init(SharedTools.CreateWeaponInstance((WeaponDefinition)_InitDefinition));
        //I believe Filipe commented this out. I added the if statement in the TODO to see if it fixes the issue. If not, we'll figure something else out
    }

    public override void Update()
    {
        base.Update();
    }

    public void DebugAttackHitbox(Vector3 halfExtents, Vector3 position, Quaternion rotation)
    {
        size = halfExtents;
        pos = position;
        rot = rotation;
    }

    private void OnDrawGizmos()
    {
        if (gizmosEnabled)
        {
            Matrix4x4 originalMatrix = Gizmos.matrix;

            Gizmos.matrix = Matrix4x4.TRS(pos, rot, Vector3.one);

            Gizmos.color = new Color(0.0f, 1.0f, 0.0f, alpha);
            Gizmos.DrawWireCube(Vector3.zero, size * 2);

            Gizmos.matrix = originalMatrix;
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