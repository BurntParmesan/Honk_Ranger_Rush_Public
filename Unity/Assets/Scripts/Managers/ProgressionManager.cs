using ItemsGeneric;
using System.Collections.Generic;
using UnityEngine;
// File Created: 26/02/03
// Author: Filipe Botelho
// This file will track progression of the player and adjust the rarity of an item that spawns in the game

// Ver 0.0.1: 13/02/2026: Felix Turgeon
// -removed usings that broke build
public class ProgressionManager : MonoBehaviour
{
    [System.Serializable]
    struct SItemRarityProbability
    {
        public EItemRarity itemRarity;
        public int probability;         //change of rarity
        public int probabilityIncrement;//how much the rarity probability should increment
        public int probabilityLimit;    //max probility of item rarity
    }

    [SerializeField] List<SItemRarityProbability> itemProbabilitieList; //TODO save to file to track progression
    public static ProgressionManager Instance { get; private set; }
    public ItemSpawner ItemSpawner { get; private set; }
    int difficultyEnemyLevelIncrement { get; set; }//TODO change based on difficulty
    [HideInInspector] public int currentProgressionLevel { get;  private set; } //TODO save to file to track progression
    private void OnEnable()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        ItemSpawner = new ItemSpawner();
        ResetProgression();
    }
    public void IncrementProgression()
    {
        IncrementItemProgression();
        currentProgressionLevel += 1;
    }
    public void ResetProgression()
    {
        difficultyEnemyLevelIncrement = 1;
        currentProgressionLevel = 0;
    }
    //change probability of rarity based on probabilityIncrement
    void IncrementItemProgression()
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
    //return a random rarity based on probability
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
        enemy.LevelUp(difficultyEnemyLevelIncrement + currentProgressionLevel);
    }
}