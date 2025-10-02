using UnityEngine;

// File created: 23/09/2025:
// Author: Thomas Rozon
// This script is responsible for spawning enemies
//
// Ver 0.01: 23/09/2025: Thomas Rozon
// + Creation and implementation of script
// Ver 0.02: 26/09/2025: Samuel Hogan
// + modified SpawnEnemies function to find first object by type of level instead of levelGenerator's level
// Ver 0.03: 27/09/2025: Thomas Rozon
// + Removed unnecessary lines and cleaned up script. Also now checks if the block is the first in the sequence and doesn't spawn enemies there
//
// Ver. ??? + 0.01: 02/10/2025: Samuel Hogan
// + replaced all instances of "block" with "tile"

public class EnemyManager : MonoBehaviour
{
    //public List<GameObject> spawnPositions = new List<GameObject>();

    public int dangerValue;
    public GameObject rabbitPrefab;
    public GameObject porcupinePrefab;
    public GameObject bearPrefab;

    private Level level = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SpawnEnemies()
    {
        level = GameObject.FindFirstObjectByType<Level>();

        Debug.Log("Enemies Spawned");

        //GameObject tempGO = null;
        //tempGO = Instantiate(rabbitPrefab, level.Blocks[1].transform);


        foreach (LevelBlock block in level.Blocks)
        {
            if (block.transform.position != transform.position)
            {
                GameObject tempGO = null;

                int temp = Random.Range(0, 3);

                if (temp % 3 == 0)
                {
                    tempGO = Instantiate(rabbitPrefab, tile.transform);
                }

                else if (temp % 3 == 1)
                {
                    tempGO = Instantiate(porcupinePrefab, tile.transform);
                }

                else if (temp % 3 == 2)
                {
                    tempGO = Instantiate(bearPrefab, tile.transform);
                }
            }
        }
    }
}
