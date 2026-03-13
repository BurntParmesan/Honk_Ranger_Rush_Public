using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 04/03/2026:
// Author: Felix Turgeon
// calculates the dot product between two objects
//

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CalculateDotOfTwoObjects", story: "Dot product of the [Self] and [Player]", category: "Action", id: "a845d5cabe30ee81e28a4136733bb5af")]
public partial class CalculateDotOfTwoObjectsAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> Result;

    protected override Status OnStart()
    {
        if(Self.Value != null && Player.Value != null)
        {
            Vector3 forward = Self.Value.gameObject.transform.TransformDirection(Vector3.forward);
            Vector3 toOther = Vector3.Normalize(Player.Value.gameObject.transform.position - Self.Value.gameObject.transform.position);
            Result.Value = Vector3.Dot(forward, toOther);
        }
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

