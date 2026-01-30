// File created: 22/01/2026:
// Author: Thomas Rozon
// This script checks if the player is in range to activate the enemy.
//
// Ver 0.01: 22/01/2026: Thomas Rozon
// + Creation of script
//

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckPlayerOverlap", story: "Checks if the [Player] is Activation Range", category: "Action", id: "5271f54d4591823b3cb61b15b70342b6")]
public partial class CheckPlayerOverlapAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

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

