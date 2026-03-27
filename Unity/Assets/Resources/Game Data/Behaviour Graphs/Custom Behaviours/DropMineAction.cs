// File created: 19/03/2026:
// Author: Thomas Rozon
// Handles dropping a landmine
//
// Ver 0.01: 19/03/2026: Thomas Rozon
// + Creation of script

using InstanceTools;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Drop Mine", story: "Drops mine", category: "Action/Combat", id: "5e62cc91dfb5ac796e3193a1b9f7ca4e")]
public partial class DropMineAction : Action
{
    [SerializeReference] public BlackboardVariable<WeaponDefinition> definition;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        WeaponInstance weapon = SharedTools.CreateWeaponInstance(definition);
        weapon.Spawn();
        weapon.honkObject.transform.position = new Vector3(Self.Value.transform.position.x, Self.Value.transform.position.y + 1.0f, Self.Value.transform.position.z);
        weapon.honkObject.GetComponent<GooseMine>().holder = Self.Value.GetComponent<EnemyObject>().honkEntity;

        return Status.Success;
    }
}

