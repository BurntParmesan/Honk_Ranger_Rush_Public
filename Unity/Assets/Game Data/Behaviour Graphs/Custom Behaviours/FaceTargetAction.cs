using System;
using TMPro;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FaceTarget", story: "[Agent] faces Target", category: "Action/Transform", id: "d070873dfa908ded6146b80bb7729d81")]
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

        navAgent.enabled = true;
        navAgent.SetDestination(Target.Value.transform.position);
        Vector3 targetPosition = navAgent.steeringTarget;

        Agent.Value.transform.LookAt(targetPosition);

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

