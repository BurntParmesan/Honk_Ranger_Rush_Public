using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using GroupTools;
//
// File created: 18/03/2026
// Author: Samuel Hogan
// + Sends reports to the rabbit group for group coordination.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ReportToGroup", story: "[Self] will report code [number] to [RabbitGroup] .", category: "Action/Combat", id: "87b087d646cd2f5ec745eda0f80163e1")]
public partial class ReportToGroupAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<EReportToGroupType> ReportType;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;

    protected override Status OnStart()
    {
        SReportToGroup report = new SReportToGroup(ReportType, Self.Value.GetComponent<GroupBehaviour>().myIndex);
        RabbitGroup.Value.RecieveReport(report);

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

