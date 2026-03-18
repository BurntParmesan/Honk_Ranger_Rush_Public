using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using static UnityEngine.GraphicsBuffer;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FacePosition", story: "[Agent] faces [Position]", category: "Action/Navigation", id: "ba8da73526888ebf58ee7dcc599e3eb3")]
public partial class FacePositionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<bool> faceTarget;
    [SerializeReference] public BlackboardVariable<float> RotationSpeed;
    Vector3 targetPos;
    Vector3 originPos;
    float time = 0.0f;

    protected override Status OnStart()
    {
        Vector3 pos = Position;

        if (faceTarget.Value)
        {
            targetPos = new Vector3(pos.x, 0, pos.z);
        }

        else
        {
            targetPos = new Vector3(-pos.x, 0, -pos.z);
        }

        float distanceToTarget = Vector3.Distance(Agent.Value.transform.position, targetPos);

        originPos = (Agent.Value.transform.forward * distanceToTarget) + Agent.Value.transform.position;
        //Debug.DrawLine(originPos, Agent.Value.transform.position, Color.red, 3.0f);
        originPos.y = 0.0f;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (time < 1.0f)
        {
            Agent.Value.transform.LookAt(Vector3.Lerp(originPos, targetPos, time));

            if (RotationSpeed != null && RotationSpeed.Value != 0)
            {
                time += Time.deltaTime * RotationSpeed.Value;
            }

            else
            {
                time += Time.deltaTime;
            }

            Agent.Value.transform.eulerAngles = new Vector3(0, Agent.Value.transform.eulerAngles.y, 0);
            return Status.Running;
        }

        time = 0.0f;

        return Status.Success;
    }
}

