using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 06/10/2025:
// Author: Thomas Rozon
// This script decreases the aggression of the Agent
//
// Ver 0.01: 06/10/2025: Thomas Rozon
// + Creation and implementation of script

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DecreaseAggression", story: "Descrease Aggression by [value]", category: "Action/Combat", id: "4c4274896d7c2aa02daf9e65793d23ee")]
public partial class DecreaseAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Value;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    EnemyInstance instance;

    protected override Status OnStart()
    {
        instance = Agent.Value.GetComponent<EnemyInstance>();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (instance != null)
        {
            if (instance.AggresionMeter + Value.Value > 0)
            {
                instance.AggresionMeter -= Value.Value;
            }

            else
            {
                instance.AggresionMeter = 0;
            }

            return Status.Success;
        }

        return Status.Failure;
    }
}