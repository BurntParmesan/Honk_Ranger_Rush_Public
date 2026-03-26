using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

// File created: 14/10/2025:
// Author: Thomas Rozon
// This script handles the execution of the ChaseTarget action.
// The agent will navigate back to its home location
//
// Ver 0.01: 14/10/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 24/03/2026: Felix Turgeon
// + Removed some  calls to get component to improve performance

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NavigateHome", story: "[Agent] Navigates to [Home]", category: "Action/Navigation", id: "e50c313d0682d7ba37cc76ca2a499f5d")]
public partial class NavigateHomeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Home;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;


    protected override Status OnStart()
    {
        NavAgent.Value.destination = Home.Value;

        return Status.Success;
    }
}