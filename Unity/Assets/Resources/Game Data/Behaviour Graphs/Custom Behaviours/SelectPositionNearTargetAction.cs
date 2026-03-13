// File created: 09/03/2026:
// Author: Felix Turgeon
// picks a location near another game object
//
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SelectPositionNearTarget", story: "selects a random [position] near a [target]", category: "Action", id: "489efd121822a5c428e6f266114647ec")]
public partial class SelectPositionNearTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> MaxDistance;
    [SerializeReference] public BlackboardVariable<bool> ignoreY;

    protected override Status OnStart()
    {
        Vector3 startPos = Target.Value.transform.position;

        Vector3 newPos = new Vector3(UnityEngine.Random.Range(startPos.x - MaxDistance, startPos.x + MaxDistance), UnityEngine.Random.Range(startPos.y - MaxDistance, startPos.y + MaxDistance), UnityEngine.Random.Range(startPos.z - MaxDistance, startPos.z + MaxDistance));
        if (ignoreY)
        {
            newPos.y = startPos.y;
        }
        Position.Value = newPos;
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

