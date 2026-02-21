using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Action = Unity.Behavior.Action;
using UnityEngine.AI;
using Unity.AI.Navigation;

// File created: 17/09/2025:
// Author: Thomas Rozon
// This script handles the execution of the HopToTarget action. 
// The agent will hop to the target while following a path given
// to it by a NavMeshAgent
//
// Ver 0.01: 17/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 02/10/2025: Thomas Rozon
// + Cleaned up the script
//
// Ver 0.03: 06/10/2025: Thomas Rozon
// + Checks is player is null
//
// Ver 0.04: 016/02/2026: Thomas Rozon
// + Added check to see if agent is on the navMesh

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Hop to target", story: "[Agent] hops toward a [Target]", category: "Action/Navigation", id: "2e4d789cf692155ffa58030302cc2091")]

public partial class HopToTargetAction : Action
{
    public enum TargetPositionMode
    {
        ClosestPointOnAnyCollider,      // Use the closest point on any collider, including child objects
        ClosestPointOnTargetCollider,   // Use the closest point on the target's own collider only
        ExactTargetPosition             // Use the exact position of the target, ignoring colliders
    }

    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<TargetPositionMode> m_TargetPositionMode = new(TargetPositionMode.ClosestPointOnAnyCollider);
    [SerializeReference] public BlackboardVariable<float> DistanceThreshold = new BlackboardVariable<float>(0.2f);

    private NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
        navAgent.speed = 0;

        return Status.Running;        
    }

    protected override Status OnUpdate()
    {
        if (Target.Value == null)
        {
            navAgent.isStopped = true;
            return Status.Failure;
        }

        if (navAgent.isOnNavMesh)
        {
            navAgent.SetDestination(Target.Value.transform.position);
            Vector3 AgentPos = Agent.Value.transform.position;
            Vector3 TargetPos = navAgent.destination;

            BoxCollider Collider = Agent.Value.GetComponent<BoxCollider>();

            Vector3 difference = AgentPos - navAgent.steeringTarget;

            difference.Normalize();
            difference.y = AgentPos.y + Collider.size.y;
            Rigidbody rb = Agent.Value.GetComponent<Rigidbody>();

            rb.AddExplosionForce(300, AgentPos + (difference), 3, 1);
            rb.freezeRotation = true;

            Debug.DrawLine(AgentPos, navAgent.steeringTarget, Color.red);
        }
        return Status.Success;
    }
}

