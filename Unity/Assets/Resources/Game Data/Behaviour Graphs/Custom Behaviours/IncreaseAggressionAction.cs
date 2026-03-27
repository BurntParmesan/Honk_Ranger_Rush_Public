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
//
// Ver 0.04: 24/03/2026: Felix Turgeon
// + Removed some  calls to get component to improve performance
//
// Ver 0.05: 26/03/2026: Felix Turgeon
// + Increased the rate of aggression

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncreaseAggression", story: "Increase Aggresion by [value]", category: "Action/Combat", id: "eb2e05038d7ca67de988ba7294396158")]
public partial class IncreaseAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> self;
    [SerializeReference] public BlackboardVariable<GameObject> player;
    [SerializeReference] public BlackboardVariable<float> value;
    [SerializeReference] public BlackboardVariable<int> aggroDistance;
    [SerializeReference] public BlackboardVariable<int> aggroScalar;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;

    protected override Status OnStart()
    {     
        if (EnemyObj.Value.honkEntity != null)
        {
            float distance = Vector3.Distance(self.Value.transform.position, player.Value.transform.position);
            distance = Mathf.Clamp(distance, 0.0f, aggroDistance.Value);

            float difference = self.Value.gameObject.GetComponentInChildren<SphereCollider>().radius - distance;
            difference /= aggroDistance.Value;
            difference *= value.Value * Time.fixedDeltaTime;

            difference = (Mathf.Pow(difference, 3) + 9001.0f) / ((float)aggroScalar / 100.0f);

            EnemyObj.Value.honkEntity.AggressionMeter += (int)difference;
            EnemyObj.Value.honkEntity.AggressionMeter = Mathf.Clamp(EnemyObj.Value.honkEntity.AggressionMeter, 0, 1000);

            return Status.Success;
        }

        return Status.Running;
    }
}

