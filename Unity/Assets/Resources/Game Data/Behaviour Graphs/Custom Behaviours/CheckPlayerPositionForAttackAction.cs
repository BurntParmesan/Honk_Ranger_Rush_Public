using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using static UnityEngine.GraphicsBuffer;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckPlayerPositionForAttack", story: "Check if [Player] is Infront or Behind or [Self]", category: "Action/Combat", id: "9fb35b216df8cfacb9b836d4ef55db4a")]
public partial class CheckPlayerPositionForAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> TargetIsInfront;

    protected override Status OnStart()
    {
        Vector3 toTarget = (Player.Value.transform.position - Self.Value.transform.position).normalized;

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

