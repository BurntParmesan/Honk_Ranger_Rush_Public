using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BearSwipeAttack", story: "attacks the player with a simple slap", category: "Action/Combat", id: "2af4e672d69a47ab0f6393e5d02d5c1c")]
public partial class BearSwipeAttackAction : Action
{

    protected override Status OnStart()
    {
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

