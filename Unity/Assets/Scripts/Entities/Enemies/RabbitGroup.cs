using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;


// File Created: 12/03/2026
// Author: Samuel Hogan
// This class will be in charge of controlling and coordinating a group of rabbits
// 


public class RabbitGroup : MonoBehaviour
{
    public List<GameObject> rabbits;
    int activeRabbitIndex = 0;

    public bool isEmpty()
    {
        if(rabbits == null)
        {
            return true;
        }
        return rabbits.Count == 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(rabbits == null)
        {
            rabbits = new List<GameObject>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool AddEnemyToList(GameObject enemy)
    {
        if(rabbits == null)
        {
            rabbits = new List<GameObject>();
        }

        if(enemy.GetComponent<EnemyObject>() != null)
        {
            rabbits.Add(enemy);
            return true;
        }

        return false;
    }

    //public void InitializeRabbitList()
    //{
    //    rabbits = new List<GameObject>();


    //}
}
