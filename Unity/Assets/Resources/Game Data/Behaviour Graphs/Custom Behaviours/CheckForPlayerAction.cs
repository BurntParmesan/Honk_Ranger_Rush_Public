// File created: 06/10/2025:
// Author: Thomas Rozon
// Keeps track of the status of the player. If player is null,
// the Agent is set to inactive until it finds the player
//
// Ver 0.01: 06/10/2025: Thomas Rozon
// + Creation and implementation of script

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckForPlayer", story: "Check if [player] is valid", category: "Action", id: "f5ca8e9a81a2956867c0b401972e7a8a")]
public partial class CheckForPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<EEnemyState> State;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Player.ObjectValue == null)
        {
            State.Value = EEnemyState.Inactive;            
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}