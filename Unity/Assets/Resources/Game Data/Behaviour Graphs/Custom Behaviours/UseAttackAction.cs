// File created: 10/10/2025:
// Author: Thomas Rozon
// This script handles the execution of the currently selected attack.
//
// Ver 0.01: 10/10/2025: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 27/11/2025: Michael Vogl
// + Purported demise of script
// + Fixed combat by disabling whatever this was trying to call which was always null
//
// Ver 0.02: 19/02/2026: Thomas Rozon
// + Cleaned up script
//
// Ver 0.02: 27/02/2026: Thomas Rozon
// + Made this the universal attack node


using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UseAttack", story: "Uses selected Attack", category: "Action/Combat", id: "bfaf1aa1edf66fede07a0d58672f2fe9")]
public partial class UseAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<int> Index;
    [SerializeReference] public BlackboardVariable<float> cooldown;

    protected override Status OnStart()
    {
        if (Target.Value)
        {
            Inventory enemyAttacks = Self.Value.GetComponent<EnemyObject>().honkEntity.inventory;

            (Self.Value.GetComponent<EnemyObject>().honkEntity.inventory.Contents[Index.Value].StoredItem() as WeaponInstance).Use(Target.Value);
            cooldown.Value = (enemyAttacks.Contents[Index.Value].StoredItem().myDefinition as WeaponDefinition).weaponCooldownTime;
            return Status.Success;
        }

        return Status.Failure;
    }
}