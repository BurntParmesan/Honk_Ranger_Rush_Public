using ItemsGeneric;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;
// File Created: 26/02/03
// Author: Filipe Botelho
// This file will track progression of the player and adjust the rarity of an item that spawns in the game

public class ProgressionManager : MonoBehaviour
{
    [System.Serializable]
    struct SItemRarityProbability
    {
        public EItemRarity itemRarity;
        public int probability;
        public int probabilityIncrement;
        public int probabilityLimit;
    }

    [SerializeField] List<SItemRarityProbability> itemProbabilitieList; //TODO save to file to track progression

    public static ProgressionManager Instance { get; private set; }
    public ItemSpawner ItemSpawner { get; private set; }
    public int difficultyEnemyLevelIncrement { get; set; }
    int currentEnemyLevel { get; set; }
    private void OnEnable()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        ItemSpawner = new ItemSpawner();
        difficultyEnemyLevelIncrement = 1;//TODO change based on difficulty
        currentEnemyLevel = 0;
    }
    public void IncrementProgression()
    {
        IncrementItemProgression();
        currentEnemyLevel += 1;
    }
    public void ResetProgression()
    { 
        //TODO look into how the overworld map reset on death
    }
    public void IncrementItemProgression()
    {
        for (int i = 0; i < itemProbabilitieList.Count; i++)
        {
            SItemRarityProbability tempItem = new SItemRarityProbability();
            tempItem = itemProbabilitieList[i];
            //check if limit reached
            if
            (
                (itemProbabilitieList[i].probability <= itemProbabilitieList[i].probabilityLimit && itemProbabilitieList[i].probabilityIncrement < 0) //check if limit reached on reduction 
                ||
                (itemProbabilitieList[i].probability >= itemProbabilitieList[i].probabilityLimit && itemProbabilitieList[i].probabilityIncrement > 0) //check if limit reached on increment 
            )
            {
                tempItem.probability = itemProbabilitieList[i].probabilityLimit;
                continue;
            }
            else
            {
                tempItem.probability += itemProbabilitieList[i].probabilityIncrement;
            }
            itemProbabilitieList[i] = tempItem;
        }
    }
    public EItemRarity RequestItemRarity()
    {
        int totalWeights = 0;
        Dictionary<SItemRarityProbability, int> rarityWeights = new Dictionary<SItemRarityProbability, int>();
        foreach (var item in itemProbabilitieList)
        {
            if (item.probability > 0)
            {
                totalWeights += item.probability;
                rarityWeights.Add(item, totalWeights);
            }   
        }
        int result = Random.Range(0, totalWeights+1);
        foreach (var uniqueObject in rarityWeights)
        {
            if (result <= uniqueObject.Value)
            {
                return uniqueObject.Key.itemRarity;
            }
        }
        return EItemRarity.Common;
    }
    public void LevelUpEnemy( EnemyInstance enemy)
    {
        enemy.LevelUp(difficultyEnemyLevelIncrement + currentEnemyLevel);
    }
}