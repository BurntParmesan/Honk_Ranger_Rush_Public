using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 05/11/2025:
// Author: Filipe Botelho
// This script will give XP to the Player 
//

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GiveXPAction", story: "Give XP to [Player]", category: "Action/Combat", id: "43a8ea866fb61a89e044a6ff19e717cf")]
public partial class GiveXpAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if
        (
            Player.Value.TryGetComponent<PlayerObject>(out PlayerObject player)
            &&
            Self.Value.TryGetComponent<EnemyObject>(out EnemyObject enemy)
        )
        {
            player.honkEntity.ReceiveXP(enemy.honkEntity.entityStats.experiencePoints);
        }

        return Status.Success;
    }
}