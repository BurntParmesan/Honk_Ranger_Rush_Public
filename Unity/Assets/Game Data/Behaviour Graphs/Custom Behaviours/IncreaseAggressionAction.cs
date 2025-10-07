using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncreaseAggression", story: "Increase Aggresion by [value]", category: "Action/Combat", id: "eb2e05038d7ca67de988ba7294396158")]
public partial class IncreaseAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Value;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Agent.Value.GetComponent<EnemyInstance>().AggresionMeter += Value.Value;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

