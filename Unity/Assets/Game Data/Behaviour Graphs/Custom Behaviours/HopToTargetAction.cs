using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Hop to target", story: "[Agent] hops toward a [Target]", category: "Action/Navigation", id: "2e4d789cf692155ffa58030302cc2091")]

public partial class HopToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    float distance = 1.0f;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 AgentPos = Agent.Value.transform.localPosition;
        Vector3 TargetPos = Target.Value.transform.localPosition;

        if (Vector3.Distance(AgentPos, TargetPos) >= 5)
        {
            Vector3 difference = AgentPos - TargetPos;

            difference.Normalize();
            difference.y = 0;

            Rigidbody rb = Agent.Value.GetComponent<Rigidbody>();

            rb.AddExplosionForce(10, AgentPos + (difference * distance), distance, 20.0f);
        }

        else if (Vector3.Distance(AgentPos, TargetPos) < 5)
        {
            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

