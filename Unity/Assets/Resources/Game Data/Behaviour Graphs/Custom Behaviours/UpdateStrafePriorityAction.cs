using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateStrafePriority", story: "Update [Self] left/right [StrafePriority] based on nearby obstacles.", category: "Action", id: "14659ff13f8bc153fa69e677132f0f9f")]
public partial class UpdateStrafePriorityAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<List<float>> StrafePriority;
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        StrafePriority.Value[0] = 0;
        StrafePriority.Value[1] = 0;

        Vector2 leftDirection   = Self.Value.transform.forward;
        Vector2 rightDirection  = Self.Value.transform.forward;

        leftDirection   = new Vector2(  -leftDirection.y, leftDirection.x);
        rightDirection  = new Vector2(  rightDirection.y, -rightDirection.x);




        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

