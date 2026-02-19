// File created: 17/10/2025:
// Author: Michael Vogl
// Stores information in items specific to consumables

// Ver 0.0.1: 17/10/2025: Michael Vogl
// +Empty implementation to hand off to Felix

// Ver 0.0.2: 17/10/2025: Felix Turgeon
// +Very filled implementation

// Ver 0.0.3: 22/10/2025: Michael Vogl
// +itemType is now a virtual variable overriden by child classes such as this one
// +Unified menuName with other scriptable objects

// Ver 0.0.4: 11/02/2026: Filipe
// TODO maybe create a new definition for breakable/interactible objects and what they can drop
// +dropTable
// +SetupLootReward

// Ver 0.0.5: 13/02/2026: Felix Turgeon
// -removed usings that broke build
using ItemsGeneric;
using System.Collections.Generic;
using UnityEngine;
using static ConsumableInstance;

[CreateAssetMenu(fileName = "Consumable Definition", menuName = "Game Data/Item Definitions/Consumable", order = 3)]
public class ConsumableDefinition : ItemDefinition
{
    public E_ConsumableType consumableType;
    public int consumableValue;
    public override EItemType itemType => EItemType.Consumable;

    //TODO maybe create a new definition for breakable/interactible objects and what they can drop
    public EnemyDropTable dropTable;
    public List<ItemDefinition> SetupLootReward()
    {
        List<ItemDefinition> loot = new List<ItemDefinition>();
        for (int i = 0; i < 3; i++)//TODO hardcoded to 3 for now
        {
            foreach (EnemyDropSection section in dropTable.enemyDrops)
            {
                int lootCountCheck = loot.Count;
                //get loot based on propibility
                if (UnityEngine.Random.Range(0, 100) <= section.sectionRollChance)
                {
                    int cumalativeDropChance = 0;
                    int randomNum = UnityEngine.Random.Range(0, 100);

                    foreach (EnemyDrop drop in section.possibleDrops)
                    {
                        ItemDefinition rewardItem = (drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition);
                        if (randomNum >= cumalativeDropChance && randomNum <= cumalativeDropChance + drop.dropChance && !loot.Contains(rewardItem))
                        {
                            loot.Add(rewardItem);
                            break;
                        }
                        else
                        {
                            cumalativeDropChance += drop.dropChance;
                        }
                    }
                }
                //add loot as a failsafe
                if (lootCountCheck == loot.Count)
                {
                    //find first new item
                    foreach (EnemyDrop drop in section.possibleDrops)
                    {
                        ItemDefinition rewardItem = (drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition);
                        if (!loot.Contains(rewardItem))
                        {
                            loot.Add(rewardItem);
                        }
                    }
                    //if the count is still the same just add the first item in the list as a failsafe
                    if (lootCountCheck == loot.Count)
                    {
                        loot.Add(section.possibleDrops[0].drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition);
                    }
                }
            }
        }
        return loot;
    }
}