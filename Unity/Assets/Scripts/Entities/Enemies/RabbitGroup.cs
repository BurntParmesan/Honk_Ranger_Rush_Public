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
//
// Ver. 0.1.3: 15/03/2026: Samuel Hogan
// + Changed from MonoBehaviour to EnemyObject
// + Added Reports list
// + Set home groups of all rabbits when they are added to the list
// + Added RecieveReport() function to add incoming reports to the list
//
// 17/03/2026
// HOGANADDAHEADERCOMMENT
public class RabbitGroup : EnemyObject
{
    public List<GameObject> rabbits;
    int activeRabbitIndex = 0;
    public ERabbitGroupState groupState;
    bool doRabbitFireMessages = true;
    public List<Vector2Int> Reports = new List<Vector2Int>();

    public bool isEmpty()
    {
        if(rabbits == null)
        {
            return true;
        }
        return rabbits.Count == 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        if(rabbits == null)
        {
            rabbits = new List<GameObject>();
        }
    }

    public override void LateUpdate()
    {
        //base.LateUpdate();
        // do nothing
    }

    public override void Update()
    {
        // do nothing
    }

    //// Update is called once per frame
    //void Update()
    //{

    //}

    public bool AddEnemyToList(GameObject enemy)
    {
        if(rabbits == null)
        {
            rabbits = new List<GameObject>();
        }

        if(enemy.GetComponent<EnemyObject>() != null)
        {
            rabbits.Add(enemy);
            GroupBehaviour rabbit = enemy.GetComponent<GroupBehaviour>();

            if(rabbit)
            {
                rabbit.SetHomeGroup(this, rabbits.Count - 1);
            }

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

    public void RecieveReport(Vector2Int reportCode)
    {
        Reports.Add(reportCode);
    }

    public void RemoveEnemyFromList(int index)
    {
        if(index >= rabbits.Count)
        {
            int BP = 0;
            BP++;
        }

        for(int i = 0; i < rabbits.Count; i++)
        {
            if (rabbits[i] == null)
            {
                rabbits.RemoveAt(i);
                i--;
            }
        }

        //rabbits.RemoveAt(index);

        if(rabbits.Count >= 1)
        {
            for(int i = 0; i < rabbits.Count; i++)
            {
                rabbits[i].GetComponent<GroupBehaviour>().SetMyIndex(i);
            }
        }

    }

    public void UpdateRabbitList()
    {
        for(int i = 0; i < rabbits.Count; i++)
        {
            if (rabbits[i] == null)
            {
                rabbits.RemoveAt(i);
                i--;
            }
        }
    }

    //public override void RecieveDamage(DamageData damageData)
    //{

    //}

    //public void InitializeRabbitList()
    //{
    //    rabbits = new List<GameObject>();


    //}
}
