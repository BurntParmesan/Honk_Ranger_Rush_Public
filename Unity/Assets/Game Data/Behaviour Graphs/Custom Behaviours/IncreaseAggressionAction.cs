using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 06/10/2025:
// Author: Thomas Rozon
// This script increases the aggression of the Agent
//
// Ver 0.01: 06/10/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 22/10/2025: Michael Vogl
// + Replaced EnemyInstance with EnemyObject.honkEntity
//
// Ver 0.03: 06/11/2025: Felix Turgeon
// + Replaced aggression with AggressionMeterIncreaseRate for difficulty settings
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncreaseAggression", story: "Increase Aggresion by [value]", category: "Action/Combat", id: "eb2e05038d7ca67de988ba7294396158")]
public partial class IncreaseAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Value;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    EnemyInstance instance;

    protected override Status OnStart()
    {
        instance = Agent.Value.GetComponent<EnemyObject>().honkEntity;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (instance != null)
        {
            int aggressionDiff =(int)(((float)Value.Value) * instance.AggressionMeterIncreaseRate);
            if (instance.AggressionMeter + aggressionDiff < 1000)
            {
                instance.AggressionMeter += aggressionDiff;
            }

            else
            {
                instance.AggressionMeter = 1000;
            }

            //Debug.Log(instance.AggresionMeter);

            return Status.Success;
        }

        return Status.Failure;
    }
}

