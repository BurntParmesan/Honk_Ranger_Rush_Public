// File created: 4/11/2025:
// Author: Thomas Rozon
// This script defines the scriptable object for the EnemyDropTable
//
// Ver 0.01: 4/11/2025: Thomas Rozon
// + Creation and implementation of script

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