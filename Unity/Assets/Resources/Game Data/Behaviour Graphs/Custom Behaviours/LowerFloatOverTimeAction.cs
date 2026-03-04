// File created: 04/03/2026:
// Author: Felix Turgeon
// Decrements a value over time

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "LowerFloatOverTime", story: "lowers a [Value] over time", category: "Action", id: "371b96b37817b3fd21ec4c628a122271")]
public partial class LowerFloatOverTimeAction : Action
{
    [SerializeReference] public BlackboardVariable<float> Value;
    [SerializeReference] public BlackboardVariable<float> DecreaseRate;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Value.Value -= DecreaseRate * Time.deltaTime;

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

