using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will set TargetIsWithinRange blackboard value to be true if the distance between the target and self 
// 
// Ver. 0.01: 30/11/2025: Samuel Hogan
// - removed previous size check
// + uses WeaponRangeSquared, as it is being set appropriately
//
// Ver. 0.02: 30/11/2025: Samuel Hogan
// + added back enemy size detection
//
// Ver. 0.03: 30/11/2025: Samuel Hogan
// - removed enemy size detection, will be subtracted from distance to enemy

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckIfTargetIsWithinRange", story: "Sets [TargetIsWithinRange] appropriately, using weapon range and [target] size.", category: "Action", id: "6983451d6532bf7f9b01e38b0384295d")]
public partial class CheckIfTargetIsWithinRangeAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> TargetIsWithinRange;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> DistanceToTargetSquared;
    [SerializeReference] public BlackboardVariable<float> WeaponRangeSquared;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //BoxCollider targetBox = Target.Value.GetComponent<BoxCollider>();
        //if (targetBox == null)
        //{
        //    return Status.Failure;
        //}
        // uses squared values for computation time
        if (DistanceToTargetSquared.Value <= WeaponRangeSquared.Value)// + ((targetBox.size.x / 2) * targetBox.size.z / 2)) // uses the corner "radius" of the Target's box collider
        {
            TargetIsWithinRange.Value = true;
        }
        else
        {
            TargetIsWithinRange.Value = false;
        }


        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

