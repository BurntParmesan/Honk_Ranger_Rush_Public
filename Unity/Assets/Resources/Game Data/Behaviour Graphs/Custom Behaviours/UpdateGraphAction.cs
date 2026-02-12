using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateGraphs", story: "Updates Graphs", category: "Action/Blackboard", id: "5947100278ac08301d14ab3ae06f0eeb")]
public partial class UpdateSubgraphAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<bool> isAggroed;

    protected override Status OnStart()
    {
        Agent.Value.gameObject.GetComponentInChildren<EnemyBroadcaster>().UpdateGraphs(speed.Value, isAggroed.Value);
        return Status.Success;
    }
}

