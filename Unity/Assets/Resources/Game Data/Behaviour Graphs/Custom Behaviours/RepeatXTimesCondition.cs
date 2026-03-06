using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "RepeatXTimes", story: "Repeats the node [X] times", category: "Conditions", id: "724ee8d2c87bcc6c794988f0ba54e38b")]
public partial class RepeatXTimesCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> X;
    private float loopsCompleted = 0;

    public override bool IsTrue()
    {
        if(loopsCompleted < X.Value)
        {
            loopsCompleted++;
            return true;
        }

        return false;
    }
}
