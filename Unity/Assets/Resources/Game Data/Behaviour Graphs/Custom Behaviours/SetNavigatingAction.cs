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

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetNavigating", story: "Sets Navigation", category: "Action/Navigation", id: "021a4a13423b0b32a2ee7ce97f1b65ee")]
public partial class StopNavigatingAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<bool> isNavigating;
    [SerializeReference] public BlackboardVariable<float> Speed;

    protected override Status OnStart()
    {
        //Agent.Value.GetComponent<NavMeshAgent>().isStopped = !isNavigating;

        if(isNavigating)
        {
            Agent.Value.GetComponent<NavMeshAgent>().speed = Speed.Value;
            //if (Agent.Value.GetComponent<NavMeshAgent>().isOnNavMesh)
            //    Agent.Value.GetComponent<NavMeshAgent>().isStopped = false;
        }

        else
        {
            Agent.Value.GetComponent<NavMeshAgent>().speed = 0;
            //Agent.Value.GetComponent<NavMeshAgent>().velocity = Vector3.zero;
            //if(Agent.Value.GetComponent<NavMeshAgent>().isOnNavMesh)
            //    Agent.Value.GetComponent<NavMeshAgent>().isStopped =true;
        }

        return Status.Success;
    }
}