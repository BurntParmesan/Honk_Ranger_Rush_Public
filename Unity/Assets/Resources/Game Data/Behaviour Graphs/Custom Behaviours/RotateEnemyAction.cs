using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RotateEnemy", story: "Rotates Enemy", category: "Action/Combat", id: "550b672214bd541d25ed0e73447f9f58")]
public partial class RotateEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> angle;


    protected override Status OnStart()
    {
        Self.Value.transform.eulerAngles = new Vector3(0, Self.Value.transform.eulerAngles.y + angle.Value, 0);

        return Status.Success;
    }
}

