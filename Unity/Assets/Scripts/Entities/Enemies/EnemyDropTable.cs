using UnityEngine;
using System.Collections.Generic;
using StatList;

[System.Serializable]
public enum EItemRarity
{
    None,
    Common,
    Rare
}

[CreateAssetMenu(fileName = "Enemy Definition", menuName = "Game Data/Enemy Drop Table")]
public class EnemyDropTable : ScriptableObject
{
    public List<EnemyDropSection> enemyDrops = new List<EnemyDropSection>();
}

[System.Serializable]
public struct EnemyDropSection
{
    public EItemRarity rarity;
    public float sectionRollChance;
    public List<EnemyDrop> possibleDrops;
    
}

[System.Serializable]
public struct EnemyDrop
{
    public GameObject drop;
    public int dropChance;
}