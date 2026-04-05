using System.Collections.Generic;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will assign the "Target" blackboard value to be the nearest enemy
// 
// Ver. 0.02: 25/11/2025: Samuel Hogan
// - removed enemies GameObject List, now using EnemyManager
//
// Ver. 0.1.2: 03/30/2026: Samuel Hogan
// + Now does not take into consideration enemies that are defeated (<= 0 health).
//
// Ver. 0.1.3: 03/30/2026: Samuel Hogan
// + Added safety checks.
// + Now considers the size of the enemy.
//
// Ver. 0.1.4: 03/30/2026: Samuel Hogan
// - Removed error for when enemyManger enemy count is 0 which was incorrectly saying "EnemyManager not found".
//
// Ver. 0.1.5: 01/04/2026: Samuel Hogan
// + Now uses enemy length (z value) to determin their squared length

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindNearestEnemy", story: "Finds the position of the nearest enemy.", category: "Action", id: "baf7aafeaf8e73df28bdb7e4dc4473ed")]
public partial class FindNearestEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    //[SerializeReference] public BlackboardVariable<EnemyManager> enemyManager;

    //List<GameObject> enemies = new List<GameObject>();

    EnemyManager enemyManager;

    protected override Status OnStart()
    {

        // get list of enemies
        //enemies = GameObject.FindFirstObjectByType<EnemyManager>().Enemies;

        // get enemy manager
        enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();

        if(     Self            != null
            &&  Target          != null
            &&  enemyManager    != null
            &&  Self.Value      != null)
        {
            if (enemyManager.Enemies.Count == 0)
            {
                //Debug.LogError("EnemyManager not found");
                return Status.Failure;
            }
            else
            {
                // find lowest distance
                Vector3 selfPosition = Self.Value.transform.position;

                float shortestDistance = float.MaxValue;
                int closestEnemyIndex = 0;
                for (int i = 0; i < enemyManager.Enemies.Count; i++)
                {
                    if (enemyManager.Enemies[i] == null)
                    {
                        continue;
                    }
                    EnemyObject enemy = enemyManager.Enemies[i].GetComponent<EnemyObject>();
                    if (enemy == null)
                    {
                        continue;
                    }
                    //if (enemyManager.Enemies[i].GetComponent<RabbitGroup>())
                    //{
                    //    Debug.LogError("THIS IS A RABBIT GROUP, DO NOT ATTACK IT");
                    //    continue;
                    //}

                    if (enemy.honkEntity.GetHealth() <= 0)
                    {
                        continue;
                    }
                    BoxCollider targetBox = enemy.GetComponent<BoxCollider>();
                    if (targetBox == null)
                    {
                        continue;
                    }
                    float distanceSqr = (selfPosition - enemyManager.Enemies[i].transform.position).sqrMagnitude - ((targetBox.size.z / 2) * targetBox.size.z / 2);
                if (distanceSqr < shortestDistance)
                    {
                        shortestDistance = distanceSqr;
                        closestEnemyIndex = i;
                    }
                }
                // set target
                Target.Value = enemyManager.Enemies[closestEnemyIndex];

            }
            return Status.Success;
        }
        return Status.Failure;
    }
}

