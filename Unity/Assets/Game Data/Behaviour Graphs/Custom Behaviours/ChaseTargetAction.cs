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
        //Vector3 pos = Agent.Value.transform.position;
        //bool bingus = navAgent.Warp(new Vector3(pos.x, 0, pos.z));
        //Debug.Log(bingus);
        //navAgent.speed = 30.0f;
        //navAgent.baseOffset = Agent.Value.GetComponent<BoxCollider>().size.z / 4;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (GetDistanceXZ() < 5)
        {
            navAgent.isStopped = true;
            return Status.Success;
        }

        else
        {
            navAgent.isStopped = false;
        }

        navAgent.destination = Target.Value.transform.position;

        //NavMeshSurface surface = navAgent.GetComponent<NavMeshSurface>();
        //if (surface == null)
        //{
        //    Debug.Log("Surface not found");
        //    return Status.Running;
        //}

        //surface.tag = Agent.Value.tag;

        if(!navAgent.isOnNavMesh)
        {
            Vector3 pos = Agent.Value.transform.position;
            bool bingus = navAgent.Warp(new Vector3(pos.x, pos.y + 1, pos.z));
            Debug.Log("Agent not on surface");
        }

        navAgent.destination = Target.Value.transform.position;

        return Status.Running;

    }

    private float GetDistanceXZ()
    {
        Vector3 agentPosition = new Vector3(Agent.Value.transform.position.x, Agent.Value.transform.position.y, Agent.Value.transform.position.z);
        return Vector3.Distance(agentPosition, Target.Value.transform.position);
    }
}

