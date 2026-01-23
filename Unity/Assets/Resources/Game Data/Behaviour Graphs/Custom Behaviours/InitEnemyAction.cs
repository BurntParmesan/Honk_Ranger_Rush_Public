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

using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.XR;
using Action = Unity.Behavior.Action;
using InstanceTools;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitEnemy", story: "initialize [self]", category: "Action", id: "ee4a6e9bc30ed26cb85e790d38cd0511")]
public partial class InitEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Hands;


    protected override Status OnStart()
    {
        EnemyObject self = Self.Value.GetComponent<EnemyObject>();

        for (int i = 0; i < Hands.Value.Count; i++)
        {
            for (int j = 0; j < self.honkEntity.myDefinition.attacks.Count; j++)
            {
                Hand hand = Hands.Value[i].GetComponent<Hand>();
                hand.honkEntity = self.honkEntity;
                if (hand.attack == self.honkEntity.myDefinition.attacks[j])
                {
                    self.honkEntity.inventory.Contents[i].StoreItem(SharedTools.CreateWeaponInstance(hand.attack));
                    self.honkEntity.inventory.Contents[i].EquipItem(hand);
                    (self.honkEntity.inventory.Contents[i].StoredItem() as WeaponInstance).myHand = hand;
                    (self.honkEntity.inventory.Contents[i].StoredItem() as WeaponInstance).DamageData.attackOrigin = (self.honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance);
                }
            }
        }

        /*
        foreach (InventorySlot slot in honkEntity.inventory.Contents)
        {
            go through each element in the hands variable in the blackboard
            grab this enemy's attacks in its definition and iterate through it
            each hand will have a weapon definition. keep iterating until the hand's weapon definition matches the attack definitions
            call equip on that inventory slot and equip it to the hand using [item].EquipItem(the good hand);
        }
        */

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

