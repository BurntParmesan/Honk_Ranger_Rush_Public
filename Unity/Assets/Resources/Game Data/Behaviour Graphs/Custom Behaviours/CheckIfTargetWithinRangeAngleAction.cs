using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 03/30/2026
// Author: Samuel Hogan
// This script will set TargetIsInRange to true if the player is both within attacking range and AutoAttackNoAimThresholdDEG degrees in either direction of the player's direction
// 
// Ver 0.1.2: 03/30/2026: Samuel Hogan
// - removed enemy hitbox size consideration, this is now done in the FindNearestEnemyAction node.
//
// Ver. 0.1.3: 30/03/2026: Samuel Hogan
// + Subract 2PI from the difference if it is greater than 2PI
// + tried to fix it, was unsuccesful
//
// Ver. 0.1.4: 02/04/2026 Samuel Hogan
// + Readjusts if difference is greater than 180 degrees or less that -180 degrees.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckIfTargetWithinRangeAngle", story: "Checks if [Target] is within attacking range of [Self] , sets [TargetIsInRange] appropriately.", category: "Action", id: "8b7269128f1abb300c1ed03def75151b")]
public partial class CheckIfTargetWithinRangeAngleAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> TargetIsInRange;
    [SerializeReference] public BlackboardVariable<float> AutoAttackNoAimThresholdDEG;
    [SerializeReference] public BlackboardVariable<float> DistanceToTargetSquared;
    [SerializeReference] public BlackboardVariable<float> WeaponRangeSquared;
    protected override Status OnStart()
    {
        if(     Target                      != null
            &&  Self                        != null
            &&  TargetIsInRange             != null
            &&  AutoAttackNoAimThresholdDEG != null
            &&  DistanceToTargetSquared     != null
            &&  WeaponRangeSquared          != null)
        {
            //BoxCollider targetBox = Target.Value.GetComponent<BoxCollider>();
            //if (targetBox == null)
            //{
            //    return Status.Failure;
            //}
            TargetIsInRange.Value = false;
            if (DistanceToTargetSquared.Value <= WeaponRangeSquared.Value /*+ ((targetBox.size.x / 2) * targetBox.size.z / 2)*/)
            {
                Vector2 posOffPlayer = Target.Value.transform.position - Self.Value.transform.position;
                float angleOffPlayer = Mathf.Atan2(posOffPlayer.y, posOffPlayer.x);

                float angleDifference = angleOffPlayer - (Self.Value.transform.rotation.eulerAngles.y * Mathf.Deg2Rad);

                //if (angleDifference >= Mathf.PI * 2)
                //{
                //    angleDifference -= Mathf.PI * 2;
                //}

                while (angleDifference < -Mathf.PI)
                {
                    angleDifference += Mathf.PI;
                }

                while(angleDifference > Mathf.PI)
                {
                    angleDifference -= Mathf.PI;
                }


                if (Mathf.Abs(angleDifference) <= AutoAttackNoAimThresholdDEG.Value * Mathf.Deg2Rad)
                {
                    TargetIsInRange.Value = true;
                }
            }
            return Status.Success;
        }
        return Status.Failure;
    }
}

