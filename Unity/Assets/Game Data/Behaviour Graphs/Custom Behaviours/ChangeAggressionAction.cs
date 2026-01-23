using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChangeAggression", story: "Changes the aggression level", category: "Action/Combat", id: "349902879ef153dfe78b012101e7271c")]
public partial class ChangeAggressionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> self;
    [SerializeReference] public BlackboardVariable<GameObject> player;
    [SerializeReference] public BlackboardVariable<float> aggroScalar;
    [SerializeReference] public BlackboardVariable<int> aggroMeter;
    [SerializeReference] public BlackboardVariable<int> aggroDistance;

    protected override Status OnStart()
    {
        float distance = Vector3.Distance(self.Value.transform.position, player.Value.transform.position);
        distance = Mathf.Clamp(distance, 0.0f, aggroDistance.Value);

        float difference = aggroDistance.Value - distance;
        //difference /= aggroDistance.Value;

        difference *= aggroScalar.Value * Time.fixedDeltaTime;

        aggroMeter.Value += (int)difference;

        return Status.Success;
    }
}