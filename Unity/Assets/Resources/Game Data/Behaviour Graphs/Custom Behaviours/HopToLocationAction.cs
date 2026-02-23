using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
using Action = Unity.Behavior.Action;

// File created: 09/10/2025:
// Author: Thomas Rozon
// This script handles the execution of the HopToLocation action. 
// The agent will hop to the location while following a path given
// to it by a NavMeshAgent
//
// Ver 0.01: 09/10/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 016/02/2026: Thomas Rozon
// + Added check to see if agent is on the navMesh

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "HopToLocation", story: "[Agent] hops toward [location]", category: "Action/Navigation", id: "d11b2ac48968d33b1de7f394572d596d")]
public partial class HopToLocationAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Location;

    private NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
        navAgent.speed = 0;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (navAgent.isOnNavMesh)
        {
            navAgent.SetDestination(Location);
            Vector3 AgentPos = Agent.Value.transform.position;
            Vector3 TargetPos = Location;

            BoxCollider Collider = Agent.Value.GetComponent<BoxCollider>();

            Vector3 difference = AgentPos - Location;

            difference.Normalize();
            difference.y = AgentPos.y + Collider.size.y;
            Rigidbody rb = Agent.Value.GetComponent<Rigidbody>();

            rb.AddExplosionForce(300, AgentPos + (difference), 3, 1);
            rb.freezeRotation = true;
        }
        return Status.Success;
    }
}