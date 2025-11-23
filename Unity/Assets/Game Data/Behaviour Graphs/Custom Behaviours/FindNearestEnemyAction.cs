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

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindNearestEnemy", story: "Finds the position of the nearest enemy.", category: "Action", id: "baf7aafeaf8e73df28bdb7e4dc4473ed")]
public partial class FindNearestEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    List<GameObject> enemies = new List<GameObject>();

    protected override Status OnStart()
    {

        // get list of enemies
        enemies = GameObject.FindFirstObjectByType<EnemyManager>().Enemies;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (enemies.Count == 0)
        {
            Debug.LogError("EnemyManager not found");
            return Status.Failure;
        }
        else
        {
            // find lowest distance
            Vector3 selfPosition = Self.Value.transform.position;

            float shortestDistance = float.MaxValue;
            int closestEnemyIndex = 0;
            for (int i = 0; i < enemies.Count; i++)
            {
                float distanceSqr = (selfPosition - enemies[i].transform.position).sqrMagnitude;
                if (distanceSqr < shortestDistance)
                {
                    shortestDistance = distanceSqr;
                    closestEnemyIndex = i;
                }
            }
            // set target
            Target.Value = enemies[closestEnemyIndex];

        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

