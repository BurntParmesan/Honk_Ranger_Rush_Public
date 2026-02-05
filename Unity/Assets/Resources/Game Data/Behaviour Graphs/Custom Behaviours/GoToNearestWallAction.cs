using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GoToNearestWall", story: "Navigates to nearest wall", category: "Action/Navigation", id: "37c668d0d284e3475c947d8a24924dcc")]
public partial class GoToNearestWallAction : Action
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

