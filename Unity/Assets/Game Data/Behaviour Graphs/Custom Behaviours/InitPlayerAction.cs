using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using InstanceTools;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitPlayer", story: "Initializes [Self]", category: "Action", id: "eb0e597cf6fc3dd2430c7c064f6b5d87")]
public partial class InitPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        PlayerObject self = Self.Value.GetComponent<PlayerObject>();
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

