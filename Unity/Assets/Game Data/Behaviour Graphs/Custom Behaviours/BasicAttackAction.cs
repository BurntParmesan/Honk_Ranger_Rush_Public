using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 01/10/2025:
// Author: Thomas Rozon
// This script handles the execution of a basic attack action.
//
// Ver 0.01: 01/10/2025: Thomas Rozon
// + Creation of script

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BasicAttack", story: "Attack when [Agent] is within [Distance] of [Player]", category: "Action/Attack", id: "0b99e9adf6ed8c8b73dfaa3dd862af5b")]
public partial class BasicAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

