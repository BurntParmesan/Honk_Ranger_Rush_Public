using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 18/03/2026
// Author: Samuel Hogan
// Updates rabbit parameters for group behaviour

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateRabbit", story: "Update's the [Self] rabbit's values based on [rabbitGroup] .", category: "Action/Combat", id: "b4ed166d1cfaf1da4b32b911bb8eb58b")]
public partial class UpdateRabbitAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> GroupState;
    [SerializeReference] public BlackboardVariable<int> PositionOffPlayerIndex;

    protected override Status OnStart()
    {
        GroupState.Value = RabbitGroup.Value.groupState;

        if (Self.Value.GetComponent<GroupBehaviour>())
        {
            if (PositionOffPlayerIndex.Value != Self.Value.GetComponent<GroupBehaviour>().myIndex)
            {
                // a rabbit was defeated, order much change... or must it?
            }
        }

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

