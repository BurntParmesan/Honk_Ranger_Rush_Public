// File created: 4/11/2025:
// Author: Thomas Rozon
// This script instantiate an item based on the enemies drop table
//
// Ver 0.01: 4/11/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 2/12/2025: Thomas Rozon
// + Added an event call for dropped items
//
// Ver 0.03: 4/12/2025: Thomas Rozon
// + Made items spawn proper
//
// Ver 0.04: 03/02/2026: Filipe Botelho
// + swaped to use ItemSpawner to spawn items

using InstanceTools;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.VFX;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DropItem", story: "[Agent] drops an item", category: "Action", id: "b8bef7138d5edbfb3af63ca7ca996f97")]
public partial class DropItemAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        EnemyObject enemy = Agent.Value.GetComponent<EnemyObject>();

        foreach (EnemyDropSection section in enemy.honkEntity.myDefinition.dropTable.enemyDrops)
        {
            if(UnityEngine.Random.Range(0, 100) <= section.sectionRollChance)
            {
                int cumalativeDropChance = 0;
                int randomNum = UnityEngine.Random.Range(0, 100);

                foreach (EnemyDrop drop in section.possibleDrops)
                {                    
                    if (randomNum >= cumalativeDropChance && randomNum <= cumalativeDropChance + drop.dropChance)
                    {
                        if ((drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition).itemType != ItemsGeneric.EItemType.Weapon)
                        {
                            ProgressionManager.Instance.ItemSpawner.Spawn(drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition, 1, Agent.Value.transform.position, Agent.Value.transform.rotation);
                        }
                        else
                        {
                            ProgressionManager.Instance.ItemSpawner.Spawn(drop.drop.GetComponent<WeaponObject>()._InitDefinition as WeaponDefinition, 1, Agent.Value.transform.position, Agent.Value.transform.rotation);
                        }
                            
                        return Status.Success;
                    }

                    else
                    {
                        cumalativeDropChance += drop.dropChance;
                    }
                }
            }
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

