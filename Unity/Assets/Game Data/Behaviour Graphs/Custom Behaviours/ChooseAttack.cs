// File created: 10/10/2025:
// Author: Thomas Rozon
// This script chooses an attack for a basic enemy based on custom logic.
//
// Ver 0.01: 10/10/2025: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 27/11/2025: Michael Vogl
// + Rebirth of script
// + Hijacked this script and turned it into the attack node due to values not being passed to UseAttackAction

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChooseAttack", story: "Decides which attack to use", category: "Action/Combat", id: "17dcaa40dc7439a9d33e4cf54057e8a3")]
public partial class ChooseAttack : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<int> AttackIndex;

    Inventory enemyAttacks;

    protected override Status OnStart()
    {
        enemyAttacks = Self.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {        
        if (enemyAttacks != null)
        {
            int temp = UnityEngine.Random.Range(0, enemyAttacks.InventorySize);
            AttackIndex.Value = temp;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

