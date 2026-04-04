using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will set Self to aim at Target
// 
//
// Ver. 0.1.2: 01/04/2026: Samuel Hogan
// Correctly aims at the direction of the target relative to self instead of the position of the target

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AimAt", story: "[Self] will aim at [Target]", category: "Action", id: "db38b3440379eee9d85f97a2e3fb98eb")]
public partial class AimAtAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Self.Value.GetComponent<PlayerObject>().InstantRotateToFacePosition(Target.Value.transform.position - Self.Value.transform.position);

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

