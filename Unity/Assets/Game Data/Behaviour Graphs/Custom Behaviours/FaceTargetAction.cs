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

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 targetPosition = Target.Value.position;
        //Vector2 targetPos2D = new Vector2(targetPosition.x, targetPosition.z);
        //Vector2 myPos2D = new Vector2(Transform.Value.position.x, Transform.Value.position.z);

        //Vector2 difference = myPos2D - targetPos2D;

        //float angle = Mathf.Tan(difference.y / difference.x);

        //Transform.Value.eulerAngles = new Vector3(0, 0, angle);

        Transform.Value.LookAt(targetPosition);

        Transform.Value.eulerAngles = new Vector3(-90, Transform.Value.eulerAngles.y, 0);

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

