using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File Created: 15/03/2026
// Author: Samuel Hogan
// Moves self to the perimeter around the player

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToPerimeterAroundPlayer", story: "Moves [self] to perimeter around [Player] .", category: "Action/Navigation", id: "969eb59938e2ce88be60da21e10169c1")]
public partial class MoveToPerimeterAroundPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    protected override Status OnStart()
    {

        // TODO: define perimeter around player, navigate to it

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

