using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine.AI;

// File created: 09/10/2025:
// Author: Thomas Rozon
// This script updates the enemy
//
// Ver 0.01: 09/10/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 22/10/2025: Michael Vogl
// + Replaced references to EnemyInstance with EnemyObject.honkEntity
//
// Ver 0.03: 22/01/2026: Thomas Rozon
// + Moved HomeLocation to Init so that it doesn't get assigned every frame
//
// Ver 0.04: 06/02/2026: Thomas Rozon
// + Moved enemy base specific code to UpdateBaseAction
//
// Ver 0.05: 04/03/2026: Felix Turgeon
// + Added health percentage

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateEnemy", story: "Updates Enemy", category: "Action", id: "156179d590ca62bb799db7890938b520")]
public partial class UpdateEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> WeaponCooldown;
    [SerializeReference] public BlackboardVariable<float> HealthPCT;
    [SerializeReference] public BlackboardVariable<EEnemyAggressionState> AggroState;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<int> health;
    [SerializeReference] public BlackboardVariable<string> healthlog;
    private Inventory enemyAttacks;

    protected override Status OnStart()
    {      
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
                Agent.Value.GetComponent<NavMeshAgent>().speed = Speed.Value;
                AggroState.Value = EEnemyAggressionState.Pursuing;
            }

            enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;


            for (int i = 0; i < enemyAttacks.Contents.Count; i++)
            {
                (enemyAttacks.Contents[i].StoredItem() as WeaponInstance).UpdateItem();
            }

            if (WeaponCooldown > 0)
            {
                WeaponCooldown.Value -= Time.deltaTime;
                if (WeaponCooldown.Value < 0)
                {
                    WeaponCooldown.Value = 0;
                }
            }            
        }
        if(health != null)
            health.Value = Agent.Value.GetComponent<EnemyObject>().honkEntity.GetHealth();
        if (HealthPCT != null)
        {
            HealthPCT.Value = ((float)Agent.Value.GetComponent<EnemyObject>().honkEntity.GetHealth()) / ((float)Agent.Value.GetComponent<EnemyObject>().honkEntity.entityStats.healthMax);
            healthlog.Value = HealthPCT.Value.ToString();

        }
        return Status.Success;
    }
}