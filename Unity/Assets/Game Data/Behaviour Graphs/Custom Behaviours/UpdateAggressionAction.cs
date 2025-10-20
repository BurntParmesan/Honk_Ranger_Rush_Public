using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateAggression", story: "Updates Aggression", category: "Action/Combat", id: "3989624f3314dde822eec40778596b26")]
public partial class UpdateAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> AggressionMeter;

    protected override Status OnStart()
    {
        AggressionMeter.Value = Agent.Value.GetComponent<EnemyInstance>().AggressionMeter;

        return Status.Success;
    }
}

