using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ResurfaceToShoot", story: "[Self] Resurface", category: "Action/Navigation", id: "3cc62b328ceb29becde272f7a1ff969c")]
public partial class ResurfaceToShootAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> EndPOS;
    [SerializeReference] public BlackboardVariable<bool> shouldResurface;
    Vector3 ogPOS;
    Vector3 endPOS;
    float time = 0;
    protected override Status OnStart()
    {
        ogPOS = Self.Value.transform.position;
        endPOS = ogPOS;
        endPOS.y = shouldResurface ? EndPOS.Value.y + 4 : EndPOS.Value.y - 4;
        //endPOS.y = EndPOS.Value.y+4;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //Vector3 newPOS = Self.Value.transform.position;
        //float newY = Mathf.Lerp(ogPOS.y, endPOS.y, 200);
        //newPOS.y = newY;
        //Self.Value.transform.position = newPOS;
        //if(newPOS.y < endPOS.y)
        //    return Status.Running;

        //return Status.Success;

        Vector3 newPOS = Self.Value.transform.position;
        if (shouldResurface)
        {
            if (newPOS.y > endPOS.y)
                return Status.Success;
        }
        else
        { 
            if(newPOS.y < endPOS.y)
                return Status.Success;
        }
        if (time < 2.0f)
        {
            float newY = Mathf.Lerp(ogPOS.y, endPOS.y, time);
            time += Time.deltaTime;
            newPOS.y = newY;
            Self.Value.transform.position = newPOS;
            return Status.Running;
        }

        time = 0.0f;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

