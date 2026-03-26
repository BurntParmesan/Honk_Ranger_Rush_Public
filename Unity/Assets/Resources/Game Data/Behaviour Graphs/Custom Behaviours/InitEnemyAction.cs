// File created: 01/11/2025:
// Author: Thomas Rozon
// This script handles initialization of the enemy.
//
// Ver 0.01: 01/11/2025: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 06/11/2025: Thomas Rozon
// + Now assigns self to hand
//
// Ver 0.03: 26/11/2025: Michael Vogl
// + Swapped damageData to newly consolidated DamageData variable
//
// Ver 0.04: 22/01/2026: Thomas Rozon
// + Moved HomeLocation from Update so that it doesn't get assigned every frame
//
// Ver 0.05: 06/02/2026: Thomas Rozon
// + Moved HomeLocation to InitBase action
//
// Ver. 0.1.1: 11/03/2026: Samuel Hogan
// + Added true argument to self.honkEntity.inventory.Contents[i].EquipItem call
//
// Ver. 0.1.2: 18/03/2026: Felix Turgeon
// + Changed J to I when setting inventory content values
//
// Ver 0.1.3: 24/03/2026: Felix Turgeon
// + Removed some  calls to get component to improve performance

using InstanceTools;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitEnemy", story: "Initialize Enemy", category: "Action", id: "ee4a6e9bc30ed26cb85e790d38cd0511")]
public partial class InitEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Hands;
    [SerializeReference] public BlackboardVariable<int> Health;
    [SerializeReference] public BlackboardVariable<Animator> Animator;
    [SerializeReference] public BlackboardVariable<AnimatorOverrideController> AnimatorOverride;
    string enemyTag = "Enemy";
    int enemyLayer = 13;
    protected override Status OnStart()
    {
        EnemyObj.Value = Self.Value.GetComponent<EnemyObject>();

        for (int i = 0; i < Hands.Value.Count; i++)
        {
            for (int j = 0; j < EnemyObj.Value.honkEntity.myDefinition.attacks.Count; j++)
            {
                Hand hand = Hands.Value[i].GetComponent<Hand>() ;
                hand.honkEntity = EnemyObj.Value.honkEntity;
                if (hand.attack == EnemyObj.Value.honkEntity.myDefinition.attacks[j])
                {
                    EnemyObj.Value.honkEntity.inventory.Contents[j].StoreItem(SharedTools.CreateWeaponInstance(hand.attack));
                    EnemyObj.Value.honkEntity.inventory.Contents[j].EquipItem(hand, true);
                    (EnemyObj.Value.honkEntity.inventory.Contents[j].StoredItem() as WeaponInstance).myHand = hand;
                    (EnemyObj.Value.honkEntity.inventory.Contents[j].StoredItem() as WeaponInstance).DamageData.attackOrigin = (EnemyObj.Value.honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance);
                }
            }
        }
        if(Health!=null)
            Health.Value = EnemyObj.Value.honkEntity.GetHealth();
        if(AnimatorOverride!=null)
            EnemyObj.Value.OverrideAnimatorController(AnimatorOverride);
        if (Animator != null)
            Animator.Value = EnemyObj.Value.GetComponent<Animator>();

        SetEnemyTagsAndLayer(EnemyObj.Value.transform);

        NavAgent.Value = Self.Value.GetComponent<NavMeshAgent>();
        return Status.Success;
    }
    void SetEnemyTagsAndLayer(Transform parentTransform)
    {
        parentTransform.gameObject.tag = enemyTag;
        parentTransform.gameObject.layer = enemyLayer;
        foreach (Transform childTransform in parentTransform)
        {
            SetEnemyTagsAndLayer(childTransform);
        }
    }
}

