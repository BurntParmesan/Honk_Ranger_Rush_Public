using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FireProjectile", story: "Fires a projectile", category: "Action/Combat", id: "3825984ecbcee9298806ec5d3ac1a72d")]
public partial class FireProjectileAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        (Self.Value.GetComponent<EnemyObject>().honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance).DontUseThis();
        return Status.Success;
    }
}

