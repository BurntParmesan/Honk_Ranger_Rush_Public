using System;
using Unity.Behavior;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.Rendering.DebugUI;
// File created: 25/03/2026
// Author: Samuel Hogan
// Compares the distance between Self and a position that is PositionOffPlayer off of Target.

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "DistanceToPositionOffTargetComparison", story: "[Self] is [Operator] [threshold] of [positionOffPlayer] relative to [Target] .", category: "Conditions", id: "b261d458b5f4539146bbc889d70aabe0")]
public partial class DistanceToPositionOffTargetComparisonCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Threshold;
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
    [SerializeReference] public BlackboardVariable<Vector3> PositionOffPlayer;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    public override bool IsTrue()
    {
        try
        {
            if (Self.Value.transform == null || Target.Value.transform == null || Target.Value == null || Target.Value == null)
            {
                return false;
            }
        }
        catch (Exception e)
        {
            return false;
        }

        Vector3 targetPos = Target.Value.transform.position + PositionOffPlayer.Value;

        float distance = Vector3.SqrMagnitude(Self.Value.transform.position - targetPos);

        return ConditionUtils.Evaluate(distance, Operator, Threshold.Value * Threshold.Value);
    }
    

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
