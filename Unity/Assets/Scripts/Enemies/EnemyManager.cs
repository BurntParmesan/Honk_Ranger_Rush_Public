using NUnit.Framework;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;


public class EnemyManager : MonoBehaviour
{
    public List<GameObject> spawnPositions = new List<GameObject>();

    public int dangerValue;
    public GameObject player;
    public GameObject rabbitPrefab;
    public GameObject porcupinePrefab;
    public GameObject bearPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void Awake()
    {
        for (int i = 0; i < spawnPositions.Count; i++)
        {
            GameObject tempGO = null;

            if (i % 3 == 0)
            {
                tempGO = Instantiate(rabbitPrefab, spawnPositions[i].transform);
            }

            else if (i % 3 == 1)
            {
                tempGO = Instantiate(porcupinePrefab, spawnPositions[i].transform);
            }

            else if (i % 3 == 2)
            {
                tempGO = Instantiate(bearPrefab, spawnPositions[i].transform);
            }

            Blackboard blackboard = tempGO.GetComponent<BehaviorGraphAgent>().Graph.BlackboardReference.Blackboard;
            blackboard.Variables.Find(x => x.Name == "Player")?.SetObjectValueWithoutNotify(player);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
