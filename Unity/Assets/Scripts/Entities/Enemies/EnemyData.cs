using System.Collections.Generic;
using UnityEngine;
using StatList;

[CreateAssetMenu(fileName = "[NodeType]_EnemyData", menuName = "Game Data/Entity Definitions/Enemy Data")]

public class EnemyData : ScriptableObject
{
    public bool hasElite = false;
    public bool hasBoss = false;

    public List<EnemySpawningData> enemiesToSpawn = new List<EnemySpawningData>();    
}
