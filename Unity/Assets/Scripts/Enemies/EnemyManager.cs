using NUnit.Framework;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using static UnityEngine.Rendering.HighDefinition.ScalableSettingLevelParameter;


public class EnemyManager : MonoBehaviour
{
    //public List<GameObject> spawnPositions = new List<GameObject>();

    public int dangerValue;
    public GameObject tempPlayer;
    public GameObject rabbitPrefab;
    public GameObject porcupinePrefab;
    public GameObject bearPrefab;

    private Level level = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Awake()
    {
        
    }

    public void SpawnEnemies()
    {
        level = GameObject.FindFirstObjectByType<LevelGenerator>().level;
        //GameObject player = null;
        //try
        //{
        //    player = GameObject.FindGameObjectWithTag("Player");
        //    Debug.Log(player.name);
        //}
        //catch 
        //{
        //    Debug.LogError("can't find the fucking thing");
        //}

        Debug.Log("Enemies Spawned");

        //if (player != null)
        {
            foreach (LevelBlock block in level.Blocks)
            {
                GameObject tempGO = null;

                int temp = (int)(Random.value * 10);

                if (temp % 3 == 0)
                {
                    tempGO = Instantiate(rabbitPrefab, block.transform);
                }

                else if (temp % 3 == 1)
                {
                    tempGO = Instantiate(porcupinePrefab, block.transform);
                }

                else if (temp % 3 == 2)
                {
                    tempGO = Instantiate(bearPrefab, block.transform);
                }

                //Blackboard blackboard = tempGO.GetComponent<BehaviorGraphAgent>().Graph.BlackboardReference.Blackboard;
                //blackboard.Variables.Find(x => x.Name == "Player")?.SetObjectValueWithoutNotify(player);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
