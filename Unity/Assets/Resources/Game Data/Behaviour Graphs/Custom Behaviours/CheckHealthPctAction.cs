// File created: 22/03/2026:
// Author: Thomas Rozon
// Action that checks a bosses health percentage to see if it's ready to transition
//
// Ver 0.01: 22/03/2026: Thomas Rozon
// + Creation of script

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckHealthPCT", story: "Checks if [HealthPct] is low enough for new phase", category: "Action/Combat", id: "22e66b6e74c902b4a56b129478b8b4aa")]
public partial class CheckHealthPctAction : Action
{
    [SerializeReference] public BlackboardVariable<float> HealthPct;
    [SerializeReference] public BlackboardVariable<int> PhaseCounter;
    [SerializeReference] public BlackboardVariable<int> NumTransitions;

    protected override Status OnStart()
    {
        float pctRequired = 100 / (NumTransitions.Value + 1) * (NumTransitions.Value + 1 - PhaseCounter.Value);
        pctRequired /= 100.0f;

        if (HealthPct.Value < pctRequired)
        {
            return Status.Success;
        }

        return Status.Failure;        
    }
}

