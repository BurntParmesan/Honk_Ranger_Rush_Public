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

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FaceTarget", story: "[Agent] faces [Target]", category: "Action/Navigation", id: "d070873dfa908ded6146b80bb7729d81")]
public partial class FaceTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<bool> faceTarget;

    NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(!Target.Value)
        {
            return Status.Failure;
        }
       
        Vector3 targetPosition = navAgent.steeringTarget;

        Agent.Value.transform.LookAt(Target.Value.transform.position);

        if (faceTarget)
        {
            Agent.Value.transform.eulerAngles = new Vector3(0, Agent.Value.transform.eulerAngles.y, 0);
        }

        else
        {
            Agent.Value.transform.eulerAngles = new Vector3(0, Agent.Value.transform.eulerAngles.y + 180, 0);
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

