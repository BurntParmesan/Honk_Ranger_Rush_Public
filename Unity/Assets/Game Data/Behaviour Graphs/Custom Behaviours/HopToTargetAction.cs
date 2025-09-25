using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Action = Unity.Behavior.Action;
using UnityEngine.AI;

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

    private NavMeshAgent m_NavMeshAgent;
    private Vector3 m_LastTargetPosition;
    private Vector3 m_ColliderAdjustedTargetPosition;
    [CreateProperty] private float m_OriginalStoppingDistance = -1f;
    [CreateProperty] private float m_OriginalSpeed = -1f;
    private float m_ColliderOffset;
    private float m_CurrentSpeed;

    //float distance = 1;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {     
        m_ColliderAdjustedTargetPosition = GetPositionColliderAdjusted();        

        float distance = GetDistanceXZ();
        bool destinationReached = distance <= (DistanceThreshold + m_ColliderOffset);

        Vector3 AgentPos = Agent.Value.transform.position;
        Vector3 TargetPos = Target.Value.transform.position;

        BoxCollider Collider = Agent.Value.GetComponent<BoxCollider>();

        int mask = ~LayerMask.GetMask("Enemy");

        if (!Physics.Raycast(AgentPos, -Vector3.up, Collider.size.z / 2, mask))
        {
            //Debug.Log("Not on ground");
            return Status.Running;
        }

        else if (!destinationReached)
        {
            Vector3 difference = AgentPos - m_ColliderAdjustedTargetPosition;

            difference.Normalize();
            difference.y = AgentPos.y + Collider.size.y;

            Rigidbody rb = Agent.Value.GetComponent<Rigidbody>();

            rb.AddExplosionForce(300, AgentPos + (difference), 3, 1);
            rb.freezeRotation = true;

            Debug.DrawLine(AgentPos, AgentPos + difference, Color.red, 15.0f);
            //Debug.Log("Normalized Difference: " + difference);
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
        if (m_NavMeshAgent != null)
        {
            if (m_NavMeshAgent.isOnNavMesh)
            {
                m_NavMeshAgent.ResetPath();
            }
            m_NavMeshAgent.speed = m_OriginalSpeed;
            m_NavMeshAgent.stoppingDistance = m_OriginalStoppingDistance;
        }

        m_NavMeshAgent = null;
    }
    private Vector3 GetPositionColliderAdjusted()
    {
        switch (m_TargetPositionMode.Value)
        {
            case TargetPositionMode.ClosestPointOnAnyCollider:
                Collider anyCollider = Target.Value.GetComponentInChildren<Collider>(includeInactive: false);
                if (anyCollider == null || anyCollider.enabled == false)
                    break;
                return anyCollider.ClosestPoint(Agent.Value.transform.position);
            case TargetPositionMode.ClosestPointOnTargetCollider:
                Collider targetCollider = Target.Value.GetComponent<Collider>();
                if (targetCollider == null || targetCollider.enabled == false)
                    break;
                return targetCollider.ClosestPoint(Agent.Value.transform.position);
        }

        // Default to target position.
        return Target.Value.transform.position;
    }

    private float GetDistanceXZ()
    {
        Vector3 agentPosition = new Vector3(Agent.Value.transform.position.x, m_ColliderAdjustedTargetPosition.y, Agent.Value.transform.position.z);
        return Vector3.Distance(agentPosition, m_ColliderAdjustedTargetPosition);
    }
}

