// File created: 23/09/2025:
// Author: Thomas Rozon
// This script is responsible for managing enemies
//
// Ver 0.01: 23/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 26/09/2025: Samuel Hogan
// + modified SpawnEnemies function to find first object by type of level instead of levelGenerator's level
//
// Ver 0.03: 27/09/2025: Thomas Rozon
// + Removed unnecessary lines and cleaned up script. Also now checks if the block is the first in the sequence and doesn't spawn enemies there
//
// Ver. 0.04: 02/10/2025: Samuel Hogan
// + replaced all instances of "block" with "tile"
//
// Ver 0.05: 05/10/2025: Thomas Rozon
// + Added a method to despawn all enemies
//
// Ver 0.06: 06/10/2025: Thomas Rozon
// + Added a method to reset the aggression on all enemies
//
// Ver 0.07: 07/10/2025: Thomas Rozon
// + Fixed the issue of enemies spanwing on entry and exit tiles
//
// Ver 0.08: 22/10/2025: Michael Vogl
// + Replaced enemy prefabs with enemy definitions
//
// Ver 0.08: 24/10/2025: Michael Vogl
// + Enemies are now properly initialized using their definitions and SharedTools.CreateEnemyInstance
//
// Ver 0.09: 29/10/-2025: Thomas Rozon
// + Now uses a scriptable object to spawn enemies
//
// Ver 0.10: 27/10/2025: Filipe Botelho
// + changed the Instantiate of enemies from tile.transform into tile.transform.position,Quaternion.identity so they don't scale with the tile size
//

using NUnit.Framework;
using StatList;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static EnemyData;
using static InstanceTools.SharedTools;

[System.Serializable]
struct EnemySpawningTemplates
{
    [SerializeField] public ENodeType nodeType;
    [SerializeField] public List<EnemyVariantData> enemyVariantData;
}

[System.Serializable]
struct EnemyVariantData
{
    [SerializeField] public EBiome biome;
    [SerializeField] public EnemyData enemyData;
}

public class EnemyManager : MonoBehaviour
{
    private List<GameObject> enemies = new List<GameObject>();
    public List<GameObject> Enemies { get { return enemies; } }

    EnemyData enemyData;


    [SerializeField]
    List<EnemySpawningTemplates> templates;

    private Level level = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    EnemyData SelectEnemyDataScriptableObject(ENodeType nodeType, EBiome currentBiome)
    {
        List<EnemyData> temp = new List<EnemyData>();

        foreach (var template in templates)
        {
            if (template.nodeType == nodeType)
            {
                foreach (var data in template.enemyVariantData)
                {
                    if (data.biome == currentBiome)
                    {
                        temp.Add(data.enemyData);
                    }
                }

                int randomIndex = Random.Range(0, temp.Count);

                return temp[randomIndex];
            }
        }
        return null;
    }

    public void SpawnEnemies(ENodeType nodeType, EBiome currentBiome)
    {
        enemyData = SelectEnemyDataScriptableObject(nodeType, currentBiome);
        enemyData.CurrentDanger = 0;
        level = GameObject.FindFirstObjectByType<Level>();
        List<int> currentPopulation = new List<int>();
        int maxLevelPopulation = 0;
        float maxTileDanger = 0;
        float maxTotalDanger = 0;

        for(int i = 0; i < enemyData.enemiesToSpawn.Count(); i++)
        {
            maxTileDanger += enemyData.enemiesToSpawn[i].dangerValue;
        }

        maxTotalDanger = level.Tiles.Count() * enemyData.enemiesToSpawn.Count() * maxTileDanger;

        enemyData.MaximumDangerRange = new Vector2((int)(maxTotalDanger * (enemyData.enemyCoveragePercentage / 100)), maxTotalDanger);

        Debug.Log("Enemies Spawned");

        for (int i = 0; i < level.Tiles.Count; i++)
        {            
            foreach (EnemySpawningData enemy in enemyData.enemiesToSpawn)
            {
                currentPopulation.Add(0);

                if (level.Tiles[i].GetTileType() != ETileType.Entrance && level.Tiles[i].GetTileType() != ETileType.Exit)
                {
                    maxLevelPopulation += enemy.maxPopulation;
                }
            }
        }

        //do
        {
            for(int i = 0; i < level.Tiles.Count; i++)
            {
                if (level.Tiles[i].GetTileType() != ETileType.Entrance && level.Tiles[i].GetTileType() != ETileType.Exit)
                {
                    for (int j = 0; j < enemyData.enemiesToSpawn.Count(); j++)//(EnemySpawningData enemy in enemyData.enemiesToSpawn)
                    {
                        for (int k = 0; k < enemyData.enemiesToSpawn[j].maxPopulation; k++)
                        {
                            int temp = Random.Range(0, 100);

                            if (temp <= enemyData.enemiesToSpawn[j].probability 
                                && currentPopulation[i * enemyData.enemiesToSpawn.Count() + k] < enemyData.enemiesToSpawn[j].maxPopulation 
                                && enemyData.CurrentDanger + enemyData.enemiesToSpawn[j].dangerValue < enemyData.MaximumDangerRange.y)
                            {
                                GameObject tempGO = Instantiate(enemyData.enemiesToSpawn[j].definition.prefab, level.Tiles[i].transform.position, Quaternion.identity);
                                tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(enemyData.enemiesToSpawn[j].definition));
                                enemies.Add(tempGO);
                                currentPopulation[i * enemyData.enemiesToSpawn.Count() + k]++;
                                enemyData.CurrentDanger += enemyData.enemiesToSpawn[j].dangerValue;
                            }
                        }
                    }
                }
            }
        } //while (enemyData.CurrentDanger < enemyData.MaximumDangerRange.x);
    }

    public void DespawnEnemies()
    {
        foreach (GameObject go in enemies)
        {
            GameObject.Destroy(go);
        }
        enemies.Clear();
    }

    public void ResetAggression()
    {
        foreach(GameObject enemy in enemies)
        {
            enemy.GetComponent<EnemyInstance>().AggressionMeter = 0;
            enemy.GetComponent<NavMeshAgent>().isStopped = true;
        }
    }
}
