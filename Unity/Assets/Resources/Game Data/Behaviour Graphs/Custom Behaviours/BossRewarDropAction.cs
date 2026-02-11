using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.VFX;
using static System.Collections.Specialized.BitVector32;
using System.Collections.Generic;
using static UnityEngine.Rendering.DebugUI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BossRewarDrop", story: "[Agent] Drop Boss Reward ", category: "Action/Combat", id: "cb4f1d4e5c2c76d1f5d6a6a35081c7ff")]
public partial class BossRewarDropAction : Action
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
            if (UnityEngine.Random.Range(0, 100) <= section.sectionRollChance)
            {
                int cumalativeDropChance = 0;
                int randomNum = UnityEngine.Random.Range(0, 100);

                foreach (EnemyDrop drop in section.possibleDrops)
                {
                    if (randomNum >= cumalativeDropChance && randomNum <= cumalativeDropChance + drop.dropChance)
                    {
                        if ((drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition).itemType != ItemsGeneric.EItemType.Weapon)
                        {
                            ProgressionManager.Instance.ItemSpawner.Spawn(drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition, 1, Agent.Value.transform.position, Agent.Value.transform.rotation, ItemsGeneric.EItemRarity.Legendary);
                        }
                        else
                        {
                            ProgressionManager.Instance.ItemSpawner.Spawn(drop.drop.GetComponent<WeaponObject>()._InitDefinition as WeaponDefinition, 1, Agent.Value.transform.position, Agent.Value.transform.rotation, ItemsGeneric.EItemRarity.Legendary);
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

