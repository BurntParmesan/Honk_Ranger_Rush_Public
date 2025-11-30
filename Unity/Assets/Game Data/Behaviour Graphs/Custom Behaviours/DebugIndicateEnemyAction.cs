using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will be used for debugging purposes to indicate what enemy is currently stored in Target
// 

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Debug_IndicateEnemy", story: "Uses an indication to show [Target] and direction vector.", category: "Action", id: "800622392c08561cce31e71a64651f21")]
public partial class DebugIndicateEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //Target.Value.transform.localScale = new Vector3(1, -1, 1);
        Target.Value.transform.position = new Vector3(Target.Value.transform.position.x, 20000, Target.Value.transform.position.z);
        Target.Value.SetActive(false);
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

