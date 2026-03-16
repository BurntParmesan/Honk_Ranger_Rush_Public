using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateRabbit", story: "Update's the [Self] rabbit's values based on [rabbitGroup] .", category: "Action/Combat", id: "b4ed166d1cfaf1da4b32b911bb8eb58b")]
public partial class UpdateRabbitAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> GroupState;

    protected override Status OnStart()
    {

        GroupState.Value = RabbitGroup.Value.groupState;

        return Status.Success;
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

