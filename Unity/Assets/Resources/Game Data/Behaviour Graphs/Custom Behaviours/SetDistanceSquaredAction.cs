using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;
using Action = Unity.Behavior.Action;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will assign the "DistanceToTargetSquared" blackboard value to be equal to the distance between self and the target squared
// 
// Ver. 0.1.2: 30/03/2026: Samuel Hogan
// + Added safety checks.
//
// Ver. 0.1.3: 01/04/2026: Samuel Hogan
// + Now takes into account the size of the enmemy

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetDistanceSquared", story: "Sets [Self] [DistanceToTargetSquared] to be the distance from self to [Target] squared.", category: "Action", id: "0823ee48c53d96cdccdb97076ab24e0b")]
public partial class SetDistanceSquaredAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> DistanceToTargetSquared;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        if (    Self                    != null
            &&  DistanceToTargetSquared != null
            &&  Target                  != null
            &&  Self.Value              != null
            &&  Target.Value            != null)
        {
            BoxCollider targetBox = Target.Value.GetComponent<BoxCollider>();
            if (targetBox == null)
            {
                return Status.Failure;
            }
            float distSquared = (Self.Value.transform.position - Target.Value.transform.position).sqrMagnitude - ((targetBox.size.z / 2) * targetBox.size.z / 2);
            DistanceToTargetSquared.Value = distSquared;
            return Status.Success;
        }
        return Status.Failure;
    }
}

