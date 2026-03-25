// File created: 06/02/2026:
// Author: Thomas Rozon
// This script updates the enemy base
//
// Ver 0.01: 06/02/2026: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 23/03/2026: Felix Turgeon
// + Uses stored enemy object instead of searching
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateBase", story: "Updates Base", category: "Action", id: "3523f50601d23f513c6fbcf8257859c6")]
public partial class UpdateBaseAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;
    [SerializeReference] public BlackboardVariable<int> AggressionMeter;
    [SerializeReference] public BlackboardVariable<int> Health; 
    [SerializeReference] public BlackboardVariable<float> StealthTimer;

    protected override Status OnStart()
    {
        AggressionMeter.Value = EnemyObj.Value.honkEntity.AggressionMeter;
        Health.Value = EnemyObj.Value.honkEntity.GetHealth();

        if (StealthTimer > 0)
        {
            StealthTimer.Value -= Time.fixedDeltaTime;
            if (StealthTimer.Value < 0)
            {
                StealthTimer.Value = 0;
            }
        }

        return Status.Success;
    }
}

