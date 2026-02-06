using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

// File created: 09/10/2025:
// Author: Thomas Rozon
// This script updates the blackboardwith the values stored in the enemyInstance
//
// Ver 0.01: 09/10/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 22/10/2025: Michael Vogl
// + Replaced references to EnemyInstance with EnemyObject.honkEntity
//
// Ver 0.03: 22/01/2026: Thomas Rozon
// + Moved HomeLocation to Init so that it doesn't get assigned every frame

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateEnemy", story: "Updates [Agent]", category: "Action", id: "156179d590ca62bb799db7890938b520")]
public partial class UpdateEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> AggressionMeter;
    [SerializeReference] public BlackboardVariable<int> Health;
    [SerializeReference] public BlackboardVariable<float> WeaponCooldown;
    [SerializeReference] public BlackboardVariable<float> StealthTimer;
    [SerializeReference] public BlackboardVariable<EEnemyAggressionState> AggroState;

    private Inventory enemyAttacks;

    protected override Status OnStart()
    {
        AggressionMeter.Value = Agent.Value.GetComponent<EnemyObject>().honkEntity.AggressionMeter;
        Health.Value = Agent.Value.GetComponent<EnemyObject>().honkEntity.GetHealth();

        //check if staggered
        if (Agent.Value.GetComponent<EnemyObject>().IsStaggered)
        {
            if (AggroState.Value != EEnemyAggressionState.Stunned)
            {
                AggroState.Value = EEnemyAggressionState.Stunned;
            }
        }
        else
        {
            if (AggroState.Value == EEnemyAggressionState.Stunned)
            {
                AggroState.Value = EEnemyAggressionState.Attacking;
            }

            enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;


            for (int i = 0; i < enemyAttacks.Contents.Count; i++)
            {
                (enemyAttacks.Contents[i].StoredItem() as WeaponInstance).UpdateItem();
            }

            if (WeaponCooldown > 0)
            {
                WeaponCooldown.Value -= Time.fixedDeltaTime;
                if (WeaponCooldown.Value < 0)
                {
                    WeaponCooldown.Value = 0;
                }
            }

            if (StealthTimer > 0)
            {
                StealthTimer.Value -= Time.fixedDeltaTime;
                if (StealthTimer.Value < 0)
                {
                    StealthTimer.Value = 0;
                }
            }
        }
        return Status.Success;
    }
}

