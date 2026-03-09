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


using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UseAttack", story: "Uses selected Attack", category: "Action/Combat", id: "bfaf1aa1edf66fede07a0d58672f2fe9")]
public partial class UseAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> Index;
    [SerializeReference] public BlackboardVariable<float> Cooldown;

    Inventory enemyAttacks;

    protected override Status OnStart()
    {
        enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        enemyAttacks.Contents[Index.Value].StoredItem().Use();
        Cooldown.Value = (enemyAttacks.Contents[Index.Value].StoredItem().myDefinition as WeaponDefinition).weaponCooldownTime;
        //.weaponCooldownTime; // TODO: use instance definition
        //.myDefinition as WeaponDefinition).weaponCooldownTime;
        return Status.Success;
    }
}