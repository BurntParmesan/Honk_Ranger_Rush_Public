using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Hop to target", story: "[Agent] hops toward a [Target]", category: "Action/Navigation", id: "2e4d789cf692155ffa58030302cc2091")]

public partial class HopToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    float distance = 0.5f;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 AgentPos = Agent.Value.transform.localPosition;
        Vector3 TargetPos = Target.Value.transform.localPosition;

        BoxCollider Collider = Agent.Value.GetComponent<BoxCollider>();

        if (!Physics.Raycast(AgentPos, -Vector3.up, Collider.size.y / 2))
        {
            return Status.Running;
        }

        else if (Vector3.Distance(AgentPos, TargetPos) > 5)
        {
            Vector3 difference = AgentPos - TargetPos;            

            difference.Normalize();
            difference.y = AgentPos.y + Collider.size.y;

            Rigidbody rb = Agent.Value.GetComponent<Rigidbody>();

            rb.AddExplosionForce(350, AgentPos + (difference * distance), 3, 1);
            rb.freezeRotation = true;

            Debug.DrawLine(AgentPos, AgentPos + difference, Color.red, 15.0f);
            Debug.Log("Normalized Difference: " + difference);
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

