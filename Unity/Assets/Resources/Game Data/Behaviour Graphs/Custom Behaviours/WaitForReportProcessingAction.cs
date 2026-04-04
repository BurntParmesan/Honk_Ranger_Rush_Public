using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File Created: 02/04/2026
// Author: Samuel Hogan
// Checks if there are any reports waiting to be processed.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitForReportProcessing", story: "Stops if there are any [Reports] .", category: "Action", id: "499092d27b41f7ea9a07e33aa3fdbe2b")]
public partial class WaitForReportProcessingAction : Action
{
    [SerializeReference] public BlackboardVariable<List<Vector2Int>> Reports;

    protected override Status OnStart()
    {
        if(Reports != null)
        {
            if(Reports.Value.Count == 0)
            {
                return Status.Success;
            }
            else
            {
                return Status.Failure;
            }
        }
        Debug.LogError("Reports invalid");
        return Status.Failure;
    }

}

