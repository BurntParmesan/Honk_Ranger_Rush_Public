using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;

// File created: 01/10/2025:
// Author: Thomas Rozon
// This script handles the execution of a basic melee attack action.
//
// Ver 0.01: 01/10/2025: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 01/11/2025: Thomas Rozon
// + Now sets the state of the weapon to attacking and uses the weapon
//
// Ver 0.03: 06/11/2025: Thomas Rozon
// + No longer calling SetState since Use if fixed (Thanks Michael)

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BasicAttack", story: "Uses Basic Melee Attack", category: "Action/Combat", id: "0b99e9adf6ed8c8b73dfaa3dd862af5b")]
public partial class BasicAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    EnemyObject self;

    protected override Status OnStart()
    {
        self = Self.Value.GetComponent<EnemyObject>();        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Target.Value)
        {
            //(self.honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance).SetState(WeaponInstance.EWeaponState.Attacking);
            (self.honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance).Use(Target.Value);
            //(self.honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance).SetState(WeaponInstance.EWeaponState.Resting);
            return Status.Success;
        }

        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

