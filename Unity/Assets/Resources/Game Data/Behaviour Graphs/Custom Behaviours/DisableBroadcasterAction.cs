using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DisableBroadcaster", story: "Enemy [Agent] disable Broadcaster", category: "Action", id: "98dea0e1589d64e5cf9a4cf749cfb281")]
public partial class DisableBroadcasterAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        EnemyBroadcaster broadcast = Agent.Value.GetComponentInChildren<EnemyBroadcaster>();
        if (broadcast!=null)
        {
            broadcast.enabled = false;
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

