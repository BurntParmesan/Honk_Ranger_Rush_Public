using System;
using Unity.Behavior;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.Rendering.DebugUI;
// File created: 27/03/2026:
// Author: Samuel Hogan
// This script checks the distance between two game objects using square magnitude, based on the centre of the game objects.

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckDistanceSquared", story: "Distance between [Self] and [Target] is [operator] [amount] .", category: "Conditions", id: "c78cfe5e92b29a945eabda5beb15ffaa")]
public partial class CheckDistanceSquaredCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
    [SerializeReference] public BlackboardVariable<float> Amount;

    public override bool IsTrue()
    {
        try
        {
            if (Self.Value.transform == null || Target.Value.transform == null || Target.Value == null || Self.Value == null)
            {
                return false;
            }
        }
        catch (Exception e)
        {
            return false;
        }
        float distance = Vector3.SqrMagnitude(Self.Value.transform.position - Target.Value.transform.position);
        return ConditionUtils.Evaluate(distance, Operator, Amount.Value * Amount.Value);
    }
}
