using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static InstanceTools.SharedTools;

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

public class EnemyManager : MonoBehaviour
{
    //public List<GameObject> spawnPositions = new List<GameObject>();

    public int dangerValue;
    public EnemyDefinition rabbitDefinition;
    public EnemyDefinition porcupineDefinition;
    public EnemyDefinition bearDefinition;

    private List<GameObject> enemies = new List<GameObject>();
    public List<GameObject> Enemies { get { return enemies; } }

    private Level level = null;
    //bool spawned = false;
    //float temp = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
        //if(temp >= 10 && spawned)
        //{
        //    DespawnEnemies();
        //    temp = 0;
        //}

        //else if(temp >= 10 && !spawned)
        //{            
        //    SpawnEnemies();
        //    temp = 0;
        //}

        //else
        //{
        //    temp += Time.fixedDeltaTime;
        //}
    }

    public void SpawnEnemies()
    {
        level = GameObject.FindFirstObjectByType<Level>();

        Debug.Log("Enemies Spawned");

        foreach (LevelTile tile in level.Tiles)
        {
            //if (tile.transform.position != transform.position)
            if(tile.GetTileType() != ETileType.Entrance && tile.GetTileType() != ETileType.Exit)
            {
                GameObject tempGO = null;

                int temp = Random.Range(0, 3);

                if (temp % 3 == 0)
                {
                    tempGO = Instantiate(rabbitDefinition.prefab, tile.transform);
                    tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(rabbitDefinition));
                }

                else if (temp % 3 == 1)
                {
                    tempGO = Instantiate(porcupineDefinition.prefab, tile.transform);
                    tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(porcupineDefinition));
                }

                else if (temp % 3 == 2)
                {
                    tempGO = Instantiate(bearDefinition.prefab, tile.transform);
                    tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(bearDefinition));
                }

                enemies.Add(tempGO);
            }
        }

        //spawned = true;
    }

    public void DespawnEnemies()
    {
        foreach (GameObject go in enemies)
        {
            GameObject.Destroy(go);
        }
        enemies.Clear();

        //spawned = false;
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
