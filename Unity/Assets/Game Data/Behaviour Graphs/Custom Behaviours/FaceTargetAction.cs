using System;
using TMPro;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FaceTarget", story: "[Transform] faces [Target]", category: "Action/Transform", id: "d070873dfa908ded6146b80bb7729d81")]
public partial class FaceTargetAction : Action
{

    [SerializeReference] public BlackboardVariable<Transform> Transform;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<bool> faceTarget;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 targetPosition = Target.Value.position;

        Transform.Value.LookAt(targetPosition);

        if (faceTarget)
        {
            Transform.Value.eulerAngles = new Vector3(0, Transform.Value.eulerAngles.y, 0);
        }

        else
        {
            Transform.Value.eulerAngles = new Vector3(0, Transform.Value.eulerAngles.y + 180, 0);
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

