using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 05/10/2025:
// Author: Thomas Rozon
// This is a temp action
//
// Ver 0.01: 05/10/2025: Thomas Rozon
// + Creation and implementation of script

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "TempAction", story: "Temporary action", category: "Action/Debug", id: "807900c746668fa354eb8511694d1938")]
public partial class TempAction : Action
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

