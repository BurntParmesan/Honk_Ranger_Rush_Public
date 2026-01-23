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


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateEnemy", story: "Updates [Agent]", category: "Action", id: "156179d590ca62bb799db7890938b520")]
public partial class UpdateEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> AggressionMeter;
    [SerializeReference] public BlackboardVariable<int> Health;
    [SerializeReference] public BlackboardVariable<Vector3> HomeLocation;
    [SerializeReference] public BlackboardVariable<float> WeaponCooldown;

    private Inventory enemyAttacks;

    protected override Status OnStart()
    {
        AggressionMeter.Value = Agent.Value.GetComponent<EnemyObject>().honkEntity.AggressionMeter;
        Health.Value = Agent.Value.GetComponent<EnemyObject>().honkEntity.GetHealth();
        HomeLocation.Value = Agent.Value.GetComponent<EnemyObject>().honkEntity.HomeLocation;

        enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;

        for(int i = 0; i < enemyAttacks.Contents.Count; i++)
        {
            (enemyAttacks.Contents[i].StoredItem() as WeaponInstance).UpdateItem();
        }

        if(WeaponCooldown > 0)
        {
            WeaponCooldown.Value -= Time.deltaTime;
            if(WeaponCooldown.Value < 0)
            {
                WeaponCooldown.Value = 0;
            }

        }
        

        return Status.Success;
    }
}

