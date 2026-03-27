using System;
using Unity.Behavior;
using UnityEngine;
// File created: 08/02/2026
// Author: Thomas Rozon
// Compares the distance between two GameObjects
//
// Ver 0.1.2: 13/03/2026: Samuel Hogan
// + Switched from comparing distance to squared distance.

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckDistanceAdjusted", story: "distance between [Agent] and [Target] [operator] [value]", category: "Conditions", id: "a6482f3576e7d3a28ad1a458c99f6ae7")]
public partial class CheckDistanceAdjustedCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
    [SerializeReference] public BlackboardVariable<float> Value;

    public override bool IsTrue()
    {
        try
        {
            if (Agent.Value.transform == null || Target.Value.transform == null || Target.Value == null || Agent.Value == null)
            {
                return false;
            }
        }
        catch (Exception e)
        {
            return false;
        }
        Collider agentCollider = Agent.Value.GetComponentInChildren<BoxCollider>();
        Collider targetCollider = Target.Value.GetComponent<Collider>();

        Vector3 agentPositionCorrected;
        Vector3 targetPositionCorrected;

        agentPositionCorrected = agentCollider.ClosestPoint(Target.Value.transform.position);
        targetPositionCorrected = targetCollider.ClosestPoint(Agent.Value.transform.position);

        float distance = Vector3.SqrMagnitude(agentPositionCorrected - targetPositionCorrected);
        return ConditionUtils.Evaluate(distance, Operator, Value.Value * Value.Value);
    }
}
