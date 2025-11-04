// File created: 29/10/2025:
// Author: Thomas Rozon
// This script holds a scriptable object that will be
// used to populate levels

using System.Collections.Generic;
using UnityEngine;
using StatList;

[CreateAssetMenu(fileName = "[NodeType]_EnemyData", menuName = "Game Data/Entity Definitions/Enemy Data")]

public class EnemyData : ScriptableObject
{
    public bool hasElite = false;
    public bool hasBoss = false; 
    public float enemyMinCoveragePercentage = 0;
    public float enemyMaxCoveragePercentage = 100;

    Vector2 maximumDangerRange = Vector2.zero;  
    public Vector2 MaximumDangerRange { get { return maximumDangerRange; } set { maximumDangerRange = value; } }
    float currentDanger = 0;
    public float CurrentDanger { get { return currentDanger; } set { currentDanger = value; } }
    public List<EnemySpawningData> enemiesToSpawn = new List<EnemySpawningData>();    
}
