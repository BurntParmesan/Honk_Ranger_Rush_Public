using System;
using TMPro;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

// File created: 17/09/2025:
// Author: Thomas Rozon
// This script handles the execution of the FaceTarget action.
// The script will make the agent face it's target or face away
// from it's target depending on the state of the FaceTarget bool.
//
// Ver 0.01: 17/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 10/02/2026: Thomas Rozon
// + Made it lerp
//
// Ver 0.03: 20/03/2026: Felix Turgeon
// + Fixed issue where looking away from the target wouldnt work if they were too close
// - Todo: Add Time variable

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FaceTarget", story: "[Agent] faces [Target]", category: "Action/Navigation", id: "d070873dfa908ded6146b80bb7729d81")]
public partial class FaceTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<bool> faceTarget;
    [SerializeReference] public BlackboardVariable<float> RotationSpeed;
    Vector3 targetPos;
    Vector3 originPos;
    float time = 0.0f;
    Vector3 dirToFace = Vector3.zero;
    protected override Status OnStart()
    {
        if (!Target.Value)
        {
            return Status.Failure;
        }

        Vector3 pos = Target.Value.transform.position;

        if (faceTarget.Value)
        {
            targetPos = new Vector3(pos.x, 0, pos.z);
        }

        else
        {
            targetPos = new Vector3(-pos.x, 0, -pos.z);
        }

        float distanceToTarget = Vector3.Distance(Agent.Value.transform.position, targetPos);

        originPos = Agent.Value.transform.position + Agent.Value.transform.forward * 10;
        //Debug.DrawLine(originPos, Agent.Value.transform.position, Color.red, 3.0f);
        originPos.y = 0.0f;
        if (faceTarget.Value)
        {
            dirToFace = Target.Value.transform.position - Agent.Value.transform.position;

        }
        else
        {
            dirToFace = Agent.Value.transform.position - Target.Value.transform.position;

        }
        dirToFace.Normalize();
        dirToFace.y = 0;
        targetPos = Agent.Value.transform.position + dirToFace * 10;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (time < 1.0f)
        {
            Agent.Value.transform.LookAt(Vector3.Lerp(originPos, targetPos, time));

            if (RotationSpeed != null && RotationSpeed.Value!=0)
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

