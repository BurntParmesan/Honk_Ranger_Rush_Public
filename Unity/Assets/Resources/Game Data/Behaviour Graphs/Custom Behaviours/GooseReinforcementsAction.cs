// File created: 22/03/2026:
// Author: Thomas Rozon
// Action that handles Goose Boss phase transition
//
// Ver 0.01: 22/03/2026: Thomas Rozon
// + Creation of script

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.AI;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GooseReinforcements", story: "Goose Boss [phase] transition", category: "Action/Combat", id: "87b6b84435a8c46c950185fcde5e0bc7")]
public partial class GooseReinforcementsAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Phase;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<EnemyDefinition> GooseR;
    [SerializeReference] public BlackboardVariable<EnemyDefinition> GooseW;

    protected override Status OnStart()
    {
        int maxEnemySpawns = Phase.Value * 2;

        for(int i = 0; i < maxEnemySpawns; i++)
        {
            float angle = 360 / maxEnemySpawns * i;

            Vector3 spawnLocation = Self.Value.transform.position;
            Vector3 direction = new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle));

            spawnLocation += direction * 2;

            EnemyObject spawn;

            if (i % 2 == 0)
            {
                spawn = EnemyManager.Instance.SpawnEnemy(GooseR.Value, spawnLocation).GetComponent<EnemyObject>();
            }

            else
            {
                spawn = EnemyManager.Instance.SpawnEnemy(GooseW.Value, spawnLocation).GetComponent<EnemyObject>();
            }

            BehaviorGraphAgent[] graphs = spawn.GetComponents<BehaviorGraphAgent>();

            foreach(BehaviorGraphAgent graph in graphs)
            {
                graph.enabled = true;
                graph.SetVariableValue<float>("Speed", 3.0f);
            }

            spawn.GetComponent<BoxCollider>().enabled = true;
            spawn.GetComponent<NavMeshAgent>().enabled = true;
        }

        return Status.Success;
    }
}

