using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ReportToGroup", story: "[Self] will report code [number] to [RabbitGroup] .", category: "Action/Combat", id: "87b087d646cd2f5ec745eda0f80163e1")]
public partial class ReportToGroupAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<int> Number;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;

    protected override Status OnStart()
    {
        RabbitGroup.Value.RecieveReport(new Vector2Int(Number, Self.Value.GetComponent<GroupBehaviour>().myIndex));

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

