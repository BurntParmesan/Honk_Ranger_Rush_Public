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
//
// Ver 0.02: 20/10/2025: Michael Vogl
// + Corrected spelling of Aggression so that this script works with the refactor
//
// Ver 0.03: 06/11/2025: Felix Turgeon
// + Replaced aggression with AggressionMeterDecreaseRate for difficulty settings
//
// Ver 0.04: 24/03/2026: Felix Turgeon
// + Removed some  calls to get component to improve performance
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DecreaseAggression", story: "Descrease Aggression by [value]", category: "Action/Combat", id: "4c4274896d7c2aa02daf9e65793d23ee")]
public partial class DecreaseAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> self;
    [SerializeReference] public BlackboardVariable<float> value;
    [SerializeReference] public BlackboardVariable<int> aggroScalar;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;


    protected override Status OnStart()
    {
        if (EnemyObj.Value.honkEntity != null)
        {
            float scalar = 1 * value.Value * Time.fixedDeltaTime;
            scalar = Mathf.Pow(scalar, 3) * ((float)aggroScalar / 100.0f);

            EnemyObj.Value.honkEntity.AggressionMeter -= (int)scalar;
            EnemyObj.Value.honkEntity.AggressionMeter = Mathf.Clamp(EnemyObj.Value.honkEntity.AggressionMeter, 0, 1000);

            return Status.Success;      
        }

        return Status.Running;
    }
}