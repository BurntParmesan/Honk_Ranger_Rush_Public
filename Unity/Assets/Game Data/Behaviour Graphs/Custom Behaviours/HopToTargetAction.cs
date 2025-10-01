using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Action = Unity.Behavior.Action;
using UnityEngine.AI;
using static UnityEditor.PlayerSettings;
using Unity.AI.Navigation;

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
              
        navAgent.destination = Target.Value.transform.position;
        navAgent.speed = 0;
        //Vector3 pos = Agent.Value.transform.position;
        //bool bingus = navAgent.Warp(new Vector3(pos.x, 0, pos.z));
        
        //Debug.Log(bingus);
        return Status.Running;        
    }

    protected override Status OnUpdate()
    {
        navAgent.enabled = true;
        //if (!navAgent.enabled)        
        navAgent.SetDestination(Target.Value.transform.position);
        Vector3 AgentPos = Agent.Value.transform.position;
        Vector3 TargetPos = navAgent.destination;

        BoxCollider Collider = Agent.Value.GetComponent<BoxCollider>();

        int mask = ~LayerMask.GetMask("Enemy");

        //if (!Physics.Raycast(AgentPos, -Vector3.up, Collider.size.z / 2, mask))
        //{
        //    //Debug.Log("Not on ground");
        //    //navAgent.enabled = true;
        //    return Status.Running;
        //}

        if (Vector3.Distance(AgentPos, TargetPos) > 5 )
        {        
            Vector3 difference = AgentPos - navAgent.steeringTarget;            
            difference.Normalize();
            difference.y = AgentPos.y + Collider.size.y;

            navAgent.enabled = false;
            Rigidbody rb = Agent.Value.GetComponent<Rigidbody>();

            rb.AddExplosionForce(300, AgentPos + (difference), 3, 1);
            rb.freezeRotation = true;

            //navAgent.enabled = true;
            //Debug.DrawLine(AgentPos, AgentPos + difference, Color.red, 15.0f);
            //Debug.Log("Normalized Difference: " + difference);
        }

        return Status.Success;
    }
}

