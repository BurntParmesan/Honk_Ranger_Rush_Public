using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.XR;
using Action = Unity.Behavior.Action;
// File Created: 02/04/2026
// Author: Samuel Hogan
// This script simulates an attack and will continue if an enemy would be hit by the currently held weapon.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckSimulatedAttack", story: "Simulates an attack and continues if the attack would hit an enemy.", category: "Action/Conditional", id: "6f7141b601687ee440e6a331e4ec018f")]
public partial class CheckSimulatedAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Hand> hand;
    [SerializeReference] public BlackboardVariable<WeaponDefinition> weaponDefinition;

    protected override Status OnStart()
    {
        if(     Self                != null
            &&  hand                != null
            &&  weaponDefinition    != null)
        {

            Vector3 attackPoint = hand.Value.transform.position + (hand.Value.transform.forward * weaponDefinition.Value.weaponRange.z * 0.5f);

            Collider[] hits = Physics.OverlapBox(attackPoint, weaponDefinition.Value.weaponRange / 2.0f, Self.Value.transform.rotation);

            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    if(hit as BoxCollider)
                    {
                        return Status.Success;
                    }

                }



                //if ((BoxCollider)hit)//.GetComponentInParent<EnemyInstance>() != null)
                //{

                //}
            }
        }
        return Status.Failure;
    }
}

