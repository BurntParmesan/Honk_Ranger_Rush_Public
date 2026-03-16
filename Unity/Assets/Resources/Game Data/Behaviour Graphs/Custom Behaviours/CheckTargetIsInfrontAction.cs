using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using static UnityEngine.GraphicsBuffer;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckTargetIsInfront", story: "Check if [Target] is Infront [TargetIsInfront] of [Self]", category: "Action", id: "9fb35b216df8cfacb9b836d4ef55db4a")]
public partial class CheckTargetIsInfrontAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<bool> TargetIsInfront;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        Vector3 toTarget = (Target.Value.transform.position - Self.Value.transform.position).normalized;

        if (Vector3.Dot(toTarget, Self.Value.transform.forward) > 0)
        {
            TargetIsInfront.Value = true;
        }
        else
        {
            TargetIsInfront.Value = false;
        }
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

