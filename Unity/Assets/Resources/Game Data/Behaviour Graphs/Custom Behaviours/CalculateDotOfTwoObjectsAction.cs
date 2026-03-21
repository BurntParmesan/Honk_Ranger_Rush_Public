using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 04/03/2026:
// Author: Felix Turgeon
// calculates the dot product between two objects
//
// Ver. 0.01: 21/03/2026: Felix Turgeon
// + Updated to not care about Y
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
            forward.y = 0f;
            Vector3 playerNoY = new Vector3(Player.Value.gameObject.transform.position.x, 0, Player.Value.gameObject.transform.position.z);
            Vector3 selfNoY = new Vector3(Self.Value.gameObject.transform.position.x, 0, Self.Value.gameObject.transform.position.z);
            Vector3 toOther = Vector3.Normalize(playerNoY - selfNoY);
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

