// File created: 06/02/2026:
// Author: Thomas Rozon
// This script handles initialization of the enemy base.
//
// Ver 0.01: 06/02/2026: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 04/03/2026: Felix Turgeon
// + Stores reference to enemy object for later use

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitBase", story: "Initialize Base", category: "Action", id: "b40dde240874f2feab8255796f700ee2")]
public partial class InitBaseAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> HomeLocation;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;
    protected override Status OnStart()
    {
        EnemyObj.Value = Self.Value.GetComponent<EnemyObject>();

        HomeLocation.Value = EnemyObj.Value.honkEntity.HomeLocation;
        return Status.Success;
    }
}

