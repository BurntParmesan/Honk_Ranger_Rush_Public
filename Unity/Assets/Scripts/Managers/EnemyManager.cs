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
// Ver 0.09: 29/10/2025: Thomas Rozon
// + Now uses a scriptable object to spawn enemies
//
// Ver 0.10: 30/10/2025: Thomas Rozon
// + Completed implementation of Revamp
//
// Ver 0.11: 27/10/2025: Filipe Botelho
// + changed the Instantiate of enemies from tile.transform into tile.transform.position,Quaternion.identity so they don't scale with the tile size
//
// Ver 0.12: 30/10/2025: Thomas Rozon
// + Figured out why the loop to fill the level wasn't working. Now we good
// + Added methods for each combat node type
//
// Ver 0.13: 06/11/2025: Thomas Rozon
// + Figured out why the loop to fill the level wasn't working. Now we good
//
// Ver. 0.14: 06/11/25: Felix Turgeon
// + added ApplyDifficultyModifiers function to modify enemy density in levels
//
// Ver. 0.15: 06/11/26: Filipe Botelho
// + switched calculation for Boss spawn POS to pull the data from the SO
//
// Ver 0.16: 23/01/26: Thomas Rozon
// + Made this a singleton
//
// Ver 0.17: 12/02/26: Filipe Botelho
// + added function SpawnEnemy to spawn a single enemy
// Ver 0.18: 05/02/26: Filipe Botelho
// + added AdjustEnemyLevel, Progression Manager levels up enemies
//
// Ver 0.19: 11/03/2026: Felix Turgeon
// + Added final boss level type support
//
// Ver 0.20: 11/03/26: Thomas Rozon
// + Added DebugEnemyData for testing specific enemy
// + Added SpawnEnemy method for spawning one specfic enemy
//
// Ver 0.21: 13/03/26: Thomas Rozon
// + Added GameObject return value
//
// Ver. 0.1.1: 12/03/2026: Samuel Hogan
// + Added Intantiation of RabbitGroups and call to add rabbits to rabbit group when created
//
// Ver. 0.1.2: 13/03/2026: Samuel Hogan
// + Added parameters to RabbitGroup instantiation so that they are positioned in the centre of the tile.
//
// Ver. 0.1.3: 29/03/2026: Samuel Hogan
// + Changed RabbitGroup spawn location from level tile position to room position when generating elite nodes.
//
// Ver. 0.1.4: 04/04/2026: Thomas Rozon
// + Added numEnemyTypes int


using StatList;
using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using static InstanceTools.SharedTools;
using static TutorialManager;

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

[System.Serializable]
struct DebugEnemyData
{
    [SerializeField] public bool isActive;
    [SerializeField] public ENodeType nodeType;
    [SerializeField] public int index;
    [SerializeField] public List<EnemyData> enemyDatas;
}

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    public GameObject rabbitGroupPrefab;

    private List<GameObject> enemies = new List<GameObject>();
    public List<GameObject> Enemies { get { return enemies; } }

    public int numEnemyTypes = 0;

    EnemyData enemyData;

    [SerializeField]
    List<EnemySpawningTemplates> templates;

    [SerializeField]
    List<DebugEnemyData> debugEnemyData;

    private Level level = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnEnable()
    {
        //Set this instance of the GameManager as the primary
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    EnemyData SelectEnemyDataScriptableObject(ENodeType nodeType, EBiome currentBiome)
    {
        List<EnemyData> temp = new List<EnemyData>();

        foreach(DebugEnemyData data in debugEnemyData)
        {
            if (nodeType == data.nodeType)
            {
                if (data.isActive)
                {
                    return data.enemyDatas[data.index];
                }
            }
        }        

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

        ApplyDifficultyModifiers();
        switch (nodeType)
        {
            case ENodeType.NormalCombat:
                {
                    SpawnNormalLevel();
                    break;
                }

            case ENodeType.EliteCombat:
                {
                    //SpawnEliteLevel(); do nothin
                    break;
                }

            case ENodeType.Boss:
                {
                    SpawnBossLevel();
                    break;
                }
            case ENodeType.FinalBoss:
                {
                    break;
                }
        }
        AdjustEnemyLevel();
        Debug.Log("Enemies Spawned");
    }

    public void SpawnTutorialEnemies()
    {
        TutorialManager tm = TutorialManager.Instance;
        if (tm == null)
        {
            tm = GameObject.Find("TutorialManager").GetComponent<TutorialManager>();
            if (tm == null)
            {
                Debug.LogError("NoTutorialManager");
                return;
            }
        }
        enemyData = SelectEnemyDataScriptableObject(ENodeType.NormalCombat, EBiome.Forest);

        foreach (TutorialEnemyInfo enemyInfo in tm.tutorialEnemyInfo)
        {
            GameObject tempGO = Instantiate(enemyInfo.enemyDefinition.prefab, enemyInfo.enemyLocation.transform.position, Quaternion.identity, transform);
            tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(enemyInfo.enemyDefinition));
            enemies.Add(tempGO);

            //Buff the shield tutorial bear so player doesnt kill it
            if (enemyInfo.enemyDefinition.name.Contains("bear"))
            {
                StatBuffs bearBuff = new StatBuffs();
                bearBuff.buffList = new System.Collections.Generic.Dictionary<StatList.EStats, int>();
                bearBuff.buffList.Add(EStats.HealthMax, 100000);
                bearBuff.buffList.Add(EStats.Health, 1000000);
                bearBuff.buffList.Add(EStats.Defence, 1000000);
                tempGO.GetComponent<EnemyObject>().honkEntity.AddBuff(bearBuff);
            }
            else if (enemyInfo.enemyDefinition.name.Contains("rabbit"))
            {
                GameObject newRabbitGroup = Instantiate(rabbitGroupPrefab, enemyInfo.enemyLocation.transform.position, Quaternion.identity, transform);
                if (tempGO.GetComponent<EnemyObject>().cleansedVariant.GetComponent<GroupBehaviour>() != null) // checks if the enemy is a rabbit
                {
                    // add it to the appropriate rabbit group
                    StatBuffs bunnyBuff = new StatBuffs();
                    bunnyBuff.buffList = new System.Collections.Generic.Dictionary<StatList.EStats, int>();
                    bunnyBuff.buffList.Add(EStats.HealthMax, 100000);
                    bunnyBuff.buffList.Add(EStats.Health, 1000000);
                    tempGO.GetComponent<EnemyObject>().honkEntity.AddBuff(bunnyBuff);
                    newRabbitGroup.GetComponent<RabbitGroup>().AddEnemyToList(tempGO);
                }
            }
        }
    }

    private void SpawnNormalLevel()
    {
        numEnemyTypes = enemyData.enemiesToSpawn.Count();

        enemyData.CurrentDanger = 0;
        level = GameObject.FindFirstObjectByType<Level>();
        List<int> currentPopulation = new List<int>();
        int maxLevelPopulation = 0;
        float maxTileDanger = 0;
        float maxTotalDanger = 0;

        for (int i = 0; i < enemyData.enemiesToSpawn.Count(); i++)
        {
            for (int j = 0; j < enemyData.enemiesToSpawn[i].maxPopulation; j++)
            {
                maxTileDanger += enemyData.enemiesToSpawn[i].dangerValue;
            }
        }

        //maxTotalDanger = level.Tiles.Count() * maxTileDanger - (maxTileDanger * 2);        

        for (int i = 0; i < level.Tiles.Count; i++)
        {
            if (level.Tiles[i].GetTileType() != ETileType.Entrance && level.Tiles[i].GetTileType() != ETileType.Exit)
            {
                maxTotalDanger += maxTileDanger;
            }

            foreach (EnemySpawningData enemy in enemyData.enemiesToSpawn)
            {
                currentPopulation.Add(0);

                if (level.Tiles[i].GetTileType() != ETileType.Entrance && level.Tiles[i].GetTileType() != ETileType.Exit)
                {
                    maxLevelPopulation += enemy.maxPopulation;
                }
            }
        }

        enemyData.MaximumDangerRange = new Vector2((int)(maxTotalDanger * (enemyData.enemyMinCoveragePercentage / 100)), maxTotalDanger * (enemyData.enemyMaxCoveragePercentage / 100));

        int getMeOut = 0;

        do
        {
            for (int i = 0; i < level.Tiles.Count; i++)
            {
                if (level.Tiles[i].GetTileType() != ETileType.Entrance && level.Tiles[i].GetTileType() != ETileType.Exit)
                {
                    GameObject newRabbitGroup = Instantiate(rabbitGroupPrefab, level.Tiles[i].transform.position,Quaternion.identity, transform);

                    for (int j = 0; j < enemyData.enemiesToSpawn.Count(); j++)
                    {
                        for (int k = 0; k < enemyData.enemiesToSpawn[j].maxPopulation; k++)
                        {
                            int temp = Random.Range(0, 100);

                            if (temp <= enemyData.enemiesToSpawn[j].probability
                                && currentPopulation[i * enemyData.enemiesToSpawn.Count() + j] < enemyData.enemiesToSpawn[j].maxPopulation
                                && enemyData.CurrentDanger + enemyData.enemiesToSpawn[j].dangerValue < enemyData.MaximumDangerRange.y)
                            {
                                GameObject tempGO = Instantiate(enemyData.enemiesToSpawn[j].definition.prefab, level.Tiles[i].transform.position, Quaternion.identity, transform);
                                tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(enemyData.enemiesToSpawn[j].definition));
                                enemies.Add(tempGO);
                                currentPopulation[i * enemyData.enemiesToSpawn.Count() + j]++;
                                enemyData.CurrentDanger += enemyData.enemiesToSpawn[j].dangerValue;

                                if (tempGO.GetComponent<EnemyObject>().cleansedVariant.GetComponent<GroupBehaviour>() != null) // checks if the enemy is a rabbit
                                {
                                    // add it to the appropriate rabbit group
                                    newRabbitGroup.GetComponent<RabbitGroup>().AddEnemyToList(tempGO);
                                }
                            }
                        }
                    }
                    // destroy empty rabbit groups
                    if (newRabbitGroup.GetComponent<RabbitGroup>().isEmpty())
                    {
                        Destroy(newRabbitGroup);
                    }
                }
            }

            getMeOut++;
        } while (enemyData.CurrentDanger < enemyData.MaximumDangerRange.x && getMeOut < 10);
    }

    public List<GameObject> SpawnEliteLevel(List<LevelTile> roomToSpawnIn, float roomRadius)
    {
        enemyData = SelectEnemyDataScriptableObject(ENodeType.EliteCombat, GameManager.Instance.currentBiome);

        enemyData.CurrentDanger = 0;
        level = GameObject.FindFirstObjectByType<Level>();
        List<int> currentPopulation = new List<int>();
        int maxLevelPopulation = 0;
        float maxTileDanger = 0;
        float maxTotalDanger = 0;
        List < GameObject > enemiesSpawned = new List<GameObject>();
        for (int i = 0; i < enemyData.enemiesToSpawn.Count(); i++)
        {
            for (int j = 0; j < enemyData.enemiesToSpawn[i].maxPopulation; j++)
            {
                maxTileDanger += enemyData.enemiesToSpawn[i].dangerValue;
            }
        }

        //maxTotalDanger = level.Tiles.Count() * maxTileDanger - (maxTileDanger * 2);        

        for (int i = 0; i < roomToSpawnIn.Count; i++)
        {
            if (roomToSpawnIn[i].GetTileType() != ETileType.Entrance && roomToSpawnIn[i].GetTileType() != ETileType.Exit)
            {
                maxTotalDanger += maxTileDanger;
            }

            foreach (EnemySpawningData enemy in enemyData.enemiesToSpawn)
            {
                currentPopulation.Add(0);

                if (roomToSpawnIn[i].GetTileType() != ETileType.Entrance && roomToSpawnIn[i].GetTileType() != ETileType.Exit)
                {
                    maxLevelPopulation += enemy.maxPopulation;
                }
            }
        }

        enemyData.MaximumDangerRange = new Vector2((int)(maxTotalDanger * (enemyData.enemyMinCoveragePercentage / 100)), maxTotalDanger * (enemyData.enemyMaxCoveragePercentage / 100));

        int getMeOut = 0;

        do
        {
            for (int i = 0; i < roomToSpawnIn.Count; i++)
            {
                if (roomToSpawnIn[i].GetTileType() != ETileType.Entrance && roomToSpawnIn[i].GetTileType() != ETileType.Exit)
                {
                    GameObject newRabbitGroup = Instantiate(rabbitGroupPrefab, roomToSpawnIn[i].transform.position, Quaternion.identity, transform);

                    for (int j = 0; j < enemyData.enemiesToSpawn.Count(); j++)
                    {
                        for (int k = 0; k < enemyData.enemiesToSpawn[j].maxPopulation; k++)
                        {
                            
                            int temp = Random.Range(0, 100);

                            if (temp <= enemyData.enemiesToSpawn[j].probability
                                && currentPopulation[i * enemyData.enemiesToSpawn.Count() + j] < enemyData.enemiesToSpawn[j].maxPopulation
                                && enemyData.CurrentDanger + enemyData.enemiesToSpawn[j].dangerValue < enemyData.MaximumDangerRange.y)
                            {
                                GameObject tempGO = Instantiate(enemyData.enemiesToSpawn[j].definition.prefab, roomToSpawnIn[i].transform.position, Quaternion.identity, transform);
                                tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(enemyData.enemiesToSpawn[j].definition));
                                tempGO.GetComponentInChildren<EnemyBroadcaster>().GetComponent<SphereCollider>().radius = roomRadius;
                                enemies.Add(tempGO);
                                enemiesSpawned.Add(tempGO);
                                currentPopulation[i * enemyData.enemiesToSpawn.Count() + j]++;
                                enemyData.CurrentDanger += enemyData.enemiesToSpawn[j].dangerValue;

                                if(tempGO.GetComponent<EnemyObject>().cleansedVariant.GetComponent<GroupBehaviour>() != null) // checks if the enemy is a rabbit
                                {
                                    // add it to the appropriate rabbit group
                                    newRabbitGroup.GetComponent<RabbitGroup>().AddEnemyToList(tempGO);
                                }

                            }
                        }
                    }
                    // destroy empty rabbit groups
                    if(newRabbitGroup.GetComponent<RabbitGroup>().isEmpty())
                    {
                        Destroy(newRabbitGroup);
                    }
                }
            }

            getMeOut++;
        } while (enemyData.CurrentDanger < enemyData.MaximumDangerRange.x && getMeOut < 10);
        return enemiesSpawned;
    }

    private void SpawnBossLevel()
    {
        // TODO: Implement spawning of boss level
        level = GameObject.FindFirstObjectByType<Level>();
        //Vector3 bossPOS = level.Tiles[level.Tiles.Count / 2].transform.position;//TODO this is not the center use roomDimensions x/2 y/2

        for (int i = 0; i < enemyData.enemiesToSpawn.Count(); i++)
        {
            Vector3 bossPOS = enemyData.enemiesToSpawn[i].spawnPOS;
            Quaternion bossROT = Quaternion.AngleAxis(enemyData.enemiesToSpawn[i].spawnROT, Vector3.up);
            GameObject tempGO = Instantiate(enemyData.enemiesToSpawn[i].definition.prefab, bossPOS, bossROT, transform);
            tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(enemyData.enemiesToSpawn[i].definition));
            enemies.Add(tempGO);
        }

        //SpawnNormalLevel();
    }
    public List<GameObject> SpawnFinalBoss(List<LevelTile> roomToSpawnIn)
    {
        enemyData = SelectEnemyDataScriptableObject(ENodeType.FinalBoss, GameManager.Instance.currentBiome);
        level = GameObject.FindFirstObjectByType<Level>();
        Vector3 bossPos = roomToSpawnIn[(int)(roomToSpawnIn.Count() / 2)].transform.position;
        List<GameObject> enemiesSpawned = new List<GameObject>();

        for (int i = 0; i < enemyData.enemiesToSpawn.Count(); i++)
        {
            Quaternion bossROT = Quaternion.AngleAxis(enemyData.enemiesToSpawn[i].spawnROT, Vector3.up);
            GameObject tempGO = Instantiate(enemyData.enemiesToSpawn[i].definition.prefab, bossPos, bossROT, transform);
            tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(enemyData.enemiesToSpawn[i].definition));
            enemies.Add(tempGO);
            enemiesSpawned.Add(tempGO);
        }
        return enemiesSpawned;
    }

    public void DespawnEnemies()
    {
        foreach (GameObject go in enemies)
        {
            GameObject.Destroy(go);
        }
        enemies.Clear();
    }

    public void ResetAggression(int aggresionScalar, float timer)
    {
        foreach (GameObject enemy in enemies)
        {
            enemy.GetComponent<EnemyInstance>().AggressionMeter = 0;
            enemy.GetComponent<BehaviorGraphAgent>().SetVariableValue("AggroScalar", aggresionScalar);
            enemy.GetComponent<BehaviorGraphAgent>().SetVariableValue("StealthTimer", timer);
            enemy.GetComponent<NavMeshAgent>().isStopped = true;
        }
    }
    void ApplyDifficultyModifiers()
    {
        if (enemyData != null)
        {
            enemyData.enemyMinCoveragePercentage = (uint)(((float)enemyData.enemyMinCoveragePercentage) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "EnemiesPerLevel"));
            enemyData.enemyMaxCoveragePercentage = (uint)(((float)enemyData.enemyMaxCoveragePercentage) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "EnemiesPerLevel"));
        }
    }
    public GameObject SpawnEnemy(GameObject enemyPrefab, EnemyDefinition enemyDefinition, Vector3 pos, Quaternion rot)
    {
        GameObject tempGO = Instantiate(enemyPrefab, pos, rot, transform);
        tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(enemyDefinition));
        enemies.Add(tempGO);
        return tempGO;
    }

    void AdjustEnemyLevel()
    {
        foreach (var enemy in enemies)
        {
            if (enemy.TryGetComponent<EnemyObject>(out EnemyObject enemyObj))
            {
                ProgressionManager.Instance.LevelUpEnemy(enemyObj.honkEntity);
            }
        }
    }

    public GameObject SpawnEnemy(EnemyDefinition definition, Vector3 position)
    {
        int foo = 0;
        if (definition == null)
            foo++;

        GameObject tempGO = Instantiate(definition.prefab, position, Quaternion.identity, transform);

        tempGO.GetComponent<EnemyObject>().Init(CreateEnemyInstance(definition));
        enemies.Add(tempGO);

        return tempGO;
    }
}
