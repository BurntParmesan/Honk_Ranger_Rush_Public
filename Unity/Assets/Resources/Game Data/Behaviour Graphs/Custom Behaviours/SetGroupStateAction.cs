using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetGroupState", story: "Sets [Self] 's [RabbitGroupState] to [state] .", category: "Action/Combat", id: "975e96007cdaef202cfc956eb27317dc")]
public partial class SetGroupStateAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> RabbitGroupState;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> State;

    protected override Status OnStart()
    {

        RabbitGroup group = Self.Value.GetComponent<RabbitGroup>();

        if (group != null)
        {
            group.groupState = RabbitGroupState.Value;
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

