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
[NodeDescription(name: "DisplayRewardScreen", story: "Display Reward Screen to [Player]", category: "Action/Combat", id: "cb4f1d4e5c2c76d1f5d6a6a35081c7ff")]
public partial class DisplayRewardScreenAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        EnemyObject enemy = Agent.Value.GetComponent<EnemyObject>();
        List<ItemDefinition> loot = new List<ItemDefinition> ();
        for (int i = 0; i < 3; i++)
        {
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
                            //TODO check for duplicates
                            loot.Add(drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition);
                            break;
                        }
                        else
                        {
                            cumalativeDropChance += drop.dropChance;
                        }
                    }
                }
            }
        }
        Player.Value.GetComponent<PlayerObject>().playerUI.ShowRewardScreen(loot);

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

