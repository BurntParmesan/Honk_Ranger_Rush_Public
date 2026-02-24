// File created: 06/02/2026:
// Author: Thomas Rozon
// This script handles initialization of the enemy base.
//
// Ver 0.01: 06/02/2026: Thomas Rozon
// + Creation of script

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
    protected override Status OnStart()
    {
        HomeLocation.Value = Self.Value.GetComponent<EnemyObject>().honkEntity.HomeLocation;
        return Status.Success;
    }
}

