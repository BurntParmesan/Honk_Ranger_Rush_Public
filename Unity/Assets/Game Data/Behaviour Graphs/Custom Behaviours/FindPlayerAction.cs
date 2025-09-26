using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindPlayer", story: "Finds [Player] in Scene", category: "Action", id: "cabe23774d512f7bf4c35ce5d9fb7f71")]
public partial class FindPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player = null;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Player.ObjectValue = GameObject.FindGameObjectWithTag("Player");

        if (Player.ObjectValue == null)
        {
            return Status.Running;
        }

        else
        {
            return Status.Success;
        }
    }

    protected override void OnEnd()
    {
    }
}

