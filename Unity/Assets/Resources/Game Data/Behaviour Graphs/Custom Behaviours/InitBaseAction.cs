// File created: 06/02/2026:
// Author: Thomas Rozon
// This script handles initialization of the enemy base.
//
// Ver 0.01: 06/02/2026: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 04/03/2026: Felix Turgeon
// + Stores reference to enemy object for later use
//
// Ver 0.03: 24/03/2026: Felix Turgeon
// + added some  calls to get component to improve performance
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.Rendering.DebugUI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitBase", story: "Initialize Base", category: "Action", id: "b40dde240874f2feab8255796f700ee2")]
public partial class InitBaseAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> HomeLocation;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;
    protected override Status OnStart()
    {
        EnemyObj.Value = Self.Value.GetComponent<EnemyObject>();
        NavAgent.Value = Self.Value.GetComponent<NavMeshAgent>();
        if(EnemyObj.Value.honkEntity.HomeLocation != null)
        {
            HomeLocation.Value = EnemyObj.Value.honkEntity.HomeLocation;

        }
        return Status.Success;
    }
}

