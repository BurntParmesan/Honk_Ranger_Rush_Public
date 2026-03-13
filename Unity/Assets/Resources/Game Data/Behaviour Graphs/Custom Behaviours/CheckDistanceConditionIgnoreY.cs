using System;
using Unity.Properties;
using UnityEngine;

namespace Unity.Behavior
{
    [Serializable, GeneratePropertyBag]
    [Condition(
        name: "Check Distance no Y",
        category: "Conditions",
        story: "distance between [Transform] and [Target] [Operator] [Threshold]"
        )]
    internal partial class CheckDistanceNoYCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<Transform> Transform;
        [SerializeReference] public BlackboardVariable<Transform> Target;
        [Comparison(comparisonType: ComparisonType.All)]
        [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
        [SerializeReference] public BlackboardVariable<float> Threshold;

        public override bool IsTrue()
        {
            if (Transform.Value == null || Target.Value == null)
            {
                return false;
            }

            Vector3 transformNoY = Transform.Value.transform.position;
            transformNoY.y = 0;
            Vector3 targetNoY = Target.Value.transform.position;
            targetNoY.y = 0;
            float distance = Vector3.Distance(transformNoY, targetNoY);

            return ConditionUtils.Evaluate(distance, Operator, Threshold.Value);
        }
    }
}
