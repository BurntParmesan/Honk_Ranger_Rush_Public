using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 20/09/2025:
// Author: Thomas Rozon
// This script handles the execution of the FindPlayer action.
// The script will not return success until the player is found
// within the scene.
//
// Ver 0.01: 20/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 06/02/2026: Felix Turgeon
// + reworked check as searching for player wasn't working

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindPlayer", story: "Finds [Player] in Scene", category: "Action", id: "cabe23774d512f7bf4c35ce5d9fb7f71")]
public partial class FindPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {

        if (GameManager.Instance.GetPlayer == null)
        {
            return Status.Running;
        }

        else
        {
            Player.ObjectValue = GameManager.Instance.GetPlayer.gameObject;
            return Status.Success;
        }
    }

    protected override void OnEnd()
    {
    }
}

