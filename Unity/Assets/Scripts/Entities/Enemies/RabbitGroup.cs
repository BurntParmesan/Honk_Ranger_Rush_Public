using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;
using GroupTools;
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
// Ver. 0.1.4: 17/03/2026: Samuel Hogan
// + Added safety checks to RemoveEnemyFromList
// + Added UpdateRabbitList function
//
// Ver. 0.1.5: 18/03/2026: Samuel Hogan
// + Added clockwisePerimeter randomization
// + Added RecieveReport funciton that takes in an SReportToGroup struct
//
// Ver. 0.1.6: 25/03/2026: Samuel Hogan
// + Added countdown to disable the box collider on self so it will not collide with player
// + Sets a random angle off of the player for the first rabbit to be
public class RabbitGroup : EnemyObject
{
    public List<GameObject> rabbits;
    int activeRabbitIndex = 0;
    public ERabbitGroupState groupState;
    bool doRabbitFireMessages = true;
    public List<SReportToGroup> Reports = new List<SReportToGroup>();
    public bool clockwisePerimeter = false;
    public float baseOffsetAngleDEG = 0.0f;
    float countdown = 1.0f;

    public bool isEmpty()
    {
        if (rabbits == null)
        {
            return true;
        }
        return rabbits.Count == 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        if (rabbits == null)
        {
            rabbits = new List<GameObject>();
        }

        clockwisePerimeter = UnityEngine.Random.Range(0, 100) % 2 == 0;

        baseOffsetAngleDEG = UnityEngine.Random.Range(0, 360);
    }

    public override void LateUpdate()
    {
        //base.LateUpdate();
        // do nothing
    }

    public override void Update()
    {
        // do nothing
        if (countdown > 0)
        {
            countdown -= Time.deltaTime;

            if (countdown <= 0)
            {
                GetComponent<BoxCollider>().enabled = false;
            }
        }
    }

    //// Update is called once per frame
    //void Update()
    //{

    //}

    public bool AddEnemyToList(GameObject enemy)
    {
        if (rabbits == null)
        {
            rabbits = new List<GameObject>();
        }

        if (enemy.GetComponent<EnemyObject>() != null)
        {
            rabbits.Add(enemy);
            GroupBehaviour rabbit = enemy.GetComponent<GroupBehaviour>();

            if (rabbit)
            {
                rabbit.SetHomeGroup(this, rabbits.Count - 1);
            }

            return true;
        }

        return false;
    }

    public bool CommandRabbitToFireProjectile(int index)
    {
        if (index < 0 || index >= rabbits.Count)
        {
            return false;
        }
        if (doRabbitFireMessages)
        {
            Debug.Log("Rabbit: \"I am firing my projectile\"");
        }

        return true;
    }

    public void RecieveReport(Vector2Int reportCode)
    {
        SReportToGroup report = new SReportToGroup(reportCode);
        Reports.Add(report);
    }

    public void RecieveReport(SReportToGroup report)
    {
        Reports.Add(report);
    }

    public void RemoveEnemyFromList(int index)
    {
        if (index >= rabbits.Count)
        {
            int BP = 0;
            BP++;
        }

        for (int i = 0; i < rabbits.Count; i++)
        {
            if (rabbits[i] == null)
            {
                rabbits.RemoveAt(i);
                i--;
            }
        }

        //rabbits.RemoveAt(index);

        if (rabbits.Count >= 1)
        {
            for (int i = 0; i < rabbits.Count; i++)
            {
                rabbits[i].GetComponent<GroupBehaviour>().SetMyIndex(i);
            }
        }

    }

    public void UpdateRabbitList()
    {
        for (int i = 0; i < rabbits.Count; i++)
        {
            if (rabbits[i] == null)
            {
                rabbits.RemoveAt(i);
                i--;
            }
        }

        for (int i = 0; i < rabbits.Count; i++)
        {
            rabbits[i].GetComponent<GroupBehaviour>().SetMyIndex(i);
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
