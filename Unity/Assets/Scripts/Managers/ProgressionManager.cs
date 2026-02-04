using ItemsGeneric;
using System.Collections.Generic;
using UnityEngine;
// File Created: 26/02/03
// Author: Filipe Botelho
// This file will track progression of the player and adjust the rarity of an item that spawns in the game
public class ProgressionManager : MonoBehaviour
{
    struct SItemRarityProbability
    {
        public EItemRarity itemRarity;
        public int probability;
        public int probabilityLimit;
    }    
    List<SItemRarityProbability> itemProbabilitieList;
    public static ProgressionManager Instance { get; private set; }

    public ItemSpawner ItemSpawner { get; private set; }

    private void OnEnable()
    {
        //Set this instance of the GameManager as the primary
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        ItemSpawner = new ItemSpawner();
        setupProbability();
    }

    void setupProbability()
    {
        itemProbabilitieList = new List<SItemRarityProbability>();
        foreach (EItemRarity rarity in System.Enum.GetValues(typeof(EItemRarity)))
        {
            if (rarity == EItemRarity.MAX || rarity == EItemRarity.None)
            {
                continue;
            }
            SItemRarityProbability probability = new SItemRarityProbability();
            probability.itemRarity = rarity;
            probability.probability = 100;//TODO make SO for this
            probability.probabilityLimit = -1;//TODO make SO for this
            itemProbabilitieList.Add(probability);
        }
    }

    public void IncrementItemProgression()
    { 
        
    }
    public EItemRarity RequestItemRarity()
    {
        int totalWeights = 0;
        Dictionary<SItemRarityProbability, int> rarityWeights = new Dictionary<SItemRarityProbability, int>();
        foreach (var item in itemProbabilitieList)
        {
            totalWeights += item.probability;
            rarityWeights.Add(item, totalWeights);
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
}
