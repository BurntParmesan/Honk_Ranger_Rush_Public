
// Ver. 0.02: 26/11/2025: Michael Vogl
// +Added inspector header for debug objects
// +Added Transform for fire position
//
// Ver. 0.03: 03/02/2026: Filipe Botelho
// - removed Init call in Start()
//
// Ver. 0.04: 20/02/2025: Michael Vogl
// +Added init call for weapon overrides in Start

// Ver. 0.05: 09/03/2026: Felix Turgeon
// + added support for proper aoe Attacks
//
// Ver. 0.06: 09/03/2026: Felix Turgeon
// + expanded support for aoe attacks

// Ver  0.07: 03/04/2026: Felix Turgeon
// +Added weapon effect support
using AudioEnums;
using ItemsGeneric;
using PrimordialInterfaces;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.VFX;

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

    Vector3 debugPOS;
    float debugRadius = 0.0f;

    [Header("Weapon Effect Configuration")]
    public GameObject SwingEffect;
    Coroutine WeaponEffectCoroutine;
    //Override base class stuff
    public new WeaponInstance honkEntity
    {
        get => base.honkEntity.IsConvertibleTo<WeaponInstance>(true) ? (WeaponInstance)base.honkEntity : null;
        set => base.honkEntity = value;
    }

    //Initializes the item using data from the WeaponInstance and spawns the WeaponDefinition's prefab
    public void Init(WeaponInstance newInstance)
    {
        base.Init(newInstance);

        if (honkEntity.UsesWeaponDefinitionOverrides)
        {
            honkEntity.myDefinition.OverrideInit(this);
        }
    }

    //When this object is placed instead of spawned, it'll look for an WeaponInstance attached to the same object
    public override void Start()
    {

    }

    public override void Update()
    {
        base.Update();

        OffhandConnector connector = GetComponentInChildren<OffhandConnector>();
        //if (connector != null)
        //{
        //    FixedJoint myJoint = connector.GetComponent<FixedJoint>();
        //    Rigidbody handJoint = myJoint.connectedBody;
        //    Rigidbody myBody = connector.GetComponent<Rigidbody>();
        //    connector.OnOffhandConnectorUpdate();
        //    //handJoint.ClosestPointOnBounds()
        //    if (GameManager.Instance != null && GameManager.Instance.GetPlayer != null)
        //    {
        //        Transform currentTransform = transform;
        //        currentTransform.LookAt(GameManager.Instance.GetPlayer.playerOffhand.transform, transform.forward);
        //        transform.SetLocalPositionAndRotation(transform.position, currentTransform.rotation);
        //        rot = currentTransform.rotation;
        //    }
        //}

        
    }

    public void RotateTowardsOffhand(Transform offhandPos)
    {
        Transform currentTransform = transform;
        currentTransform.SetLocalPositionAndRotation(currentTransform.localPosition, Quaternion.Euler(Vector3.zero));
        currentTransform.LookAt(offhandPos, currentTransform.forward);
        currentTransform.Rotate(new Vector3(90, 0, 0));
        
        transform.SetLocalPositionAndRotation(transform.localPosition, currentTransform.localRotation);
    }

    public void RotateForwards(Transform forward)
    {
        Transform currentTransform = transform;
        currentTransform.SetLocalPositionAndRotation(currentTransform.localPosition, Quaternion.Euler(Vector3.zero));
        currentTransform.LookAt(forward.position + forward.forward * 10, forward.up);
        currentTransform.Rotate(new Vector3(-90, 0, 0));
        transform.SetLocalPositionAndRotation(transform.localPosition, currentTransform.localRotation);
    }

    public void ResetRotation()
    {
        Vector3 resetPos = honkEntity.myDefinition.weaponEquippedPosition;
        Vector3 resetRotation = honkEntity.myDefinition.weaponEquippedRotation;
        transform.SetLocalPositionAndRotation(resetPos, Quaternion.Euler(resetRotation));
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

    public void TriggerAoeAttack(Vector3 position)
    {
        debugPOS = position;
        StartCoroutine(AoeAttack(position));
    }

    IEnumerator AoeAttack(Vector3 position)
    {
        bool hasHit = false;
        var myDefinition = honkEntity.Definition as WeaponDefinition;
        var damageData = honkEntity.DamageData;
        float duration = myDefinition.AOEDuration;
        float radius = myDefinition.AOERadius;

        float intervalCountdown = 0.0f;
        while (duration > 0.0f)
        {
            if (intervalCountdown <= 0.0f)
            {
                intervalCountdown = myDefinition.AOETriggerInterval;

                HitboxEffectController hitboxEffect = honkEntity.weaponHolder.honkObject.gameObject.GetComponent<HitboxEffectController>();

                if (hitboxEffect != null)
                {
                    hitboxEffect.TriggerEffect(myDefinition.attackDuration,new Vector3(radius,radius,radius), position);
                }

                var hitObject = Physics.OverlapSphere(position, radius);
                if (hitObject == null) yield break;
                foreach (Collider hit in hitObject)
                {
                    if (hit.gameObject == gameObject)
                        continue;

                    //preventing friendly fire
                    if (hit.gameObject.GetComponent<HonkObject>() is EnemyObject && honkEntity.weaponHolder.honkObject.GetComponent<HonkObject>() is EnemyObject) continue;
                    if (hit.gameObject.GetComponent<HonkObject>() is PlayerObject && honkEntity.weaponHolder.honkObject.GetComponent<HonkObject>() is PlayerObject) continue;

                    if (hit.gameObject.GetComponent<HonkObject>() is WeaponObject) continue;

                    if (hit.gameObject.TryGetComponent<HonkObject>(out HonkObject honkObject))
                    {
                        honkObject.honkEntity?.ReceiveAttack(damageData);
                        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(myDefinition.audioEntity, myDefinition.audioAction));
                        hasHit = true;
                        if (myDefinition.DestroyAfterSuccessfulHit)
                        {
                            yield break;
                        }
                    }
                    else if (hit.gameObject.TryGetComponent<IHealth>(out IHealth damageObject))
                    {
                        damageObject.ReceiveAttack(damageData);
                        hasHit = true;
                    }
                }
            }
            intervalCountdown -= Time.deltaTime;
            duration -= Time.deltaTime;
            radius += myDefinition.SizeChangePerSecond * Time.deltaTime;
            debugRadius = radius;
            yield return null;
        }

        yield return null;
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