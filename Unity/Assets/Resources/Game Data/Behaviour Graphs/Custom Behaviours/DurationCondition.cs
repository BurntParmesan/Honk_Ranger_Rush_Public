// File created: 04/04/2026:
// Author: Thomas Rozon
// Condition that repeats for the assigned duration
//
// Ver 0.01: 04/04/2026: Thomas Rozon
// + Creation and implementation of script

using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Duration", story: "Repeats for [duration] seconds", category: "Conditions", id: "6baf711d005d7728d932815dbb739fa3")]
public partial class DurationCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> Duration;

    private float timer = 0;

    public override bool IsTrue()
    {
        if (timer < Duration.Value)
        {
            timer += Time.deltaTime;
            return true;
        }

        timer = 0;
        return false;
    }
}
