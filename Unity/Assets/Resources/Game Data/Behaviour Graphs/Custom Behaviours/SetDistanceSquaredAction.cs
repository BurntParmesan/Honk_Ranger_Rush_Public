using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will assign the "DistanceToTargetSquared" blackboard value to be equal to the distance between self and the target squared
// 

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetDistanceSquared", story: "Sets [Self] [DistanceToTargetSquared] to be the distance from self to [Target] squared.", category: "Action", id: "0823ee48c53d96cdccdb97076ab24e0b")]
public partial class SetDistanceSquaredAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> DistanceToTargetSquared;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        float distSquared = (Self.Value.transform.position - Target.Value.transform.position).sqrMagnitude;
        DistanceToTargetSquared.Value = distSquared;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

