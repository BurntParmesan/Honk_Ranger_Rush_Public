using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File Created: 15/03/2026
// Author: Samuel Hogan
// Checks if there are any reports in list

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateReports", story: "Updates [Reports] with reports from all rabbits in [RabbitGroup] .", category: "Action/Combat", id: "5297567df1f4754ce43ee953f34a230d")]
public partial class UpdateReportsAction : Action
{
    [SerializeReference] public BlackboardVariable<List<Vector2Int>> Reports;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;

    protected override Status OnStart()
    {
        if(     Reports     != null
            &&  RabbitGroup != null)
        {
            if(Reports.Value == null)
            {
                Reports.Value = new List<Vector2Int>();
            }
            if (RabbitGroup.Value.Reports.Count > 0)
            {
                for(int i = 0; i <  RabbitGroup.Value.Reports.Count; i++)
                {
                    Reports.Value.Add(RabbitGroup.Value.Reports[i]);
                }
            }
        }

        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

