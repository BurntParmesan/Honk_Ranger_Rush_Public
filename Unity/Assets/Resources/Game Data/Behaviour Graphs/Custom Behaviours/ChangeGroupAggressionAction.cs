using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using static UnityEngine.Rendering.DebugUI;
// File Created: 17/03/2026
// Author: Samuel Hogan
// Increases or decreases the AggroMeter of the group by the given ammount
//
// Ver. 0.1.1: 27/03/2026: Samuel Hogan
// + Set value that is added to difference to 5 from 3 to match with other aggression changers.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChangeGroupAggression", story: "Increases [AggroMeter] on [self] [RabbitGroup] by [amount] .", category: "Action/Combat", id: "04ff1df116253acb5c6dc41981cb839e")]
public partial class ChangeGroupAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<float> AggroMeter;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;
    [SerializeReference] public BlackboardVariable<float> Amount;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<int> AggroDistance;
    [SerializeReference] public BlackboardVariable<float> AggroScalar;

    protected override Status OnStart()
    {
        if (    AggroMeter      != null
            &&  Self            != null
            &&  RabbitGroup     != null
            &&  Amount          != null
            &&  Player          != null
            &&  AggroDistance   != null)
        {
            if(Amount.Value > 0)
            {

            float distance = Vector3.Distance(Self.Value.transform.position, Player.Value.transform.position);
            distance = Mathf.Clamp(distance, 0.0f, AggroDistance.Value);

            float difference = Self.Value.gameObject.GetComponentInChildren<SphereCollider>().radius - distance;
            difference /= AggroDistance.Value;
            difference *= Amount.Value * Time.fixedDeltaTime;

            difference = (Mathf.Pow(difference, 3) + 5) / ((float)AggroScalar / 100.0f);

            AggroMeter.Value += (int)difference;
            AggroMeter.Value = Mathf.Clamp(AggroMeter.Value, 0, 1000);
            }
            else
            {
                float scalar = 1 * Amount.Value * Time.fixedDeltaTime;
                scalar = Mathf.Pow(scalar, 3) * ((float)AggroScalar / 100.0f);

                AggroMeter.Value += (int)scalar;
                AggroMeter.Value = Mathf.Clamp(AggroMeter.Value, 0, 1000);
            }

            return Status.Success;
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

