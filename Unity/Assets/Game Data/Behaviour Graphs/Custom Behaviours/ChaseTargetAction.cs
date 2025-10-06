using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Experimental.AI;
using UnityEngine.AI;
using Unity.AI.Navigation;

// File created: 25/09/2025:
// Author: Thomas Rozon
// This script handles the execution of the ChaseTarget action.
// The agent will chase the target following a path given by a
// NavMeshAgent.
//
// Ver 0.01: 25/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 02/10/2025: Thomas Rozon
// + Modified script to stop chasing target once it leaves the
//   chasing range
//
// Ver 0.03: 06/10/2025: Thomas Rozon
// + Checks is player is null before

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase Target", story: "[Agent] chases [Target]", category: "Action/Navigation", id: "b3b851a6d94f1928269fa342a0caa313")]
public partial class ChaseTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    //private NavMeshWorld navMesh;
    private NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
        navAgent.isStopped = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(Target.Value == null)
        {
            navAgent.isStopped = true;
            return Status.Failure;
        }

        navAgent.destination = Target.Value.transform.position;

        if(!navAgent.isOnNavMesh)
        {
            Vector3 pos = Agent.Value.transform.position;
            bool bingus = navAgent.Warp(new Vector3(pos.x, pos.y + 1, pos.z));
            Debug.Log("Agent not on surface");
        }

        navAgent.destination = Target.Value.transform.position;

        if (GetDistanceXZ() > 15)
        {
            navAgent.isStopped = true;
            return Status.Success;
        }

        return Status.Running;
    }

    private float GetDistanceXZ()
    {
        Vector3 agentPosition = new Vector3(Agent.Value.transform.position.x, Agent.Value.transform.position.y, Agent.Value.transform.position.z);
        return Vector3.Distance(agentPosition, Target.Value.transform.position);
    }
}

