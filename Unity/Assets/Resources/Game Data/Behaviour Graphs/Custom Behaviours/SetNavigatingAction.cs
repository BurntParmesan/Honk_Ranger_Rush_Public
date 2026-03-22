using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

// File created: 14/10/2025:
// Author: Thomas Rozon
// Sets whether the Agent is navigating
//
// Ver 0.01: 14/10/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 22/03/2026: Thomas Rozon
// + Added check to see if the NavAgent is disabled

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetNavigating", story: "Sets Navigation", category: "Action/Navigation", id: "021a4a13423b0b32a2ee7ce97f1b65ee")]
public partial class StopNavigatingAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<bool> isNavigating;
    [SerializeReference] public BlackboardVariable<float> Speed;

    protected override Status OnStart()
    {
        NavMeshAgent navAgent = Agent.Value.GetComponent<NavMeshAgent>();

        if(navAgent.enabled == false)
        {
            navAgent.enabled = true;
        }

        if (isNavigating)
        {
            navAgent.speed = Speed.Value;
        }

        else
        {
            navAgent.speed = 0;
        }

        

        return Status.Success;
    }
}