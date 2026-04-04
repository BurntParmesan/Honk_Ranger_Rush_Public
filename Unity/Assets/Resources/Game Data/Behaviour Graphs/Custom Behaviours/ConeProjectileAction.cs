// File Created: 29/03/2026
// Author: Thomas Rozon
// Shoots projectiles in a cone
//
// Ver. 0.01: 29/03/2026: Thomas Rozon
// + Currently shoots 3 prjectiles in a 30 degree cone in front of the enemy

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ConeProjectile", story: "Shoots projectiles in a cone", category: "Action/Combat", id: "ceefa7b14bdd9f96c53de5694d60c2c9")]
public partial class ConeProjectileAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        (Self.Value.GetComponent<EnemyObject>().honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance).DontUseThis(-15.0f);
        (Self.Value.GetComponent<EnemyObject>().honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance).DontUseThis();
        (Self.Value.GetComponent<EnemyObject>().honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance).DontUseThis(15.0f);


        return Status.Success;
    }
}

