using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;


// File Created: 12/03/2026
// Author: Samuel Hogan
// This class will be in charge of controlling and coordinating a group of rabbits
// 
// Ver. 0.1.2: 13/03/2026: Samuel Hogan
// + Added CommandRabbitToFireProjectile() function, currently just sends a debug message

public class RabbitGroup : MonoBehaviour
{
    public List<GameObject> rabbits;
    int activeRabbitIndex = 0;
    bool doRabbitFireMessages = true;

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

    public bool CommandRabbitToFireProjectile(int index)
    {
        if(index < 0 || index >= rabbits.Count)
        {
            return false;
        }
        if(doRabbitFireMessages)
        {
            Debug.Log("Rabbit: \"I am firing my projectile\"");
        }

        return true;
    }

    //public void InitializeRabbitList()
    //{
    //    rabbits = new List<GameObject>();


    //}
}
