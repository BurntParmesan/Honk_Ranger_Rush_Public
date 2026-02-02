using System;
using Unity.Behavior;
using UnityEngine;

// File created: 09/10/2025:
// Author: Thomas Rozon
// This script handles the execution of the HopToTarget action. 
// The agent will hop to the target while following a path given
// to it by a NavMeshAgent
//
// Ver 0.01: 09/10/2025: Thomas Rozon
// + Creation and implementation of script

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckLocationDistance", story: "distance between [Transform] and [Location] [Operator] [Threshold]", category: "Conditions", id: "fa948b9da73f71cf9f04c7a0c1937a4b")]
public partial class CheckLocationDistanceCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Transform> Transform;
    [SerializeReference] public BlackboardVariable<Vector3> Location;
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
    [SerializeReference] public BlackboardVariable<float> Threshold;

    public override bool IsTrue()
    {
        if (Transform.Value == null || Location.Value == null)
        {
            return false;
        }

        float distance = Vector3.Distance(Transform.Value.position, Location.Value);
        return ConditionUtils.Evaluate(distance, Operator, Threshold.Value);
    }
}
