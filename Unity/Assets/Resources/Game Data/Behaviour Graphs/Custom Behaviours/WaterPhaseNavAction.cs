using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.Splines;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaterPhaseNav", story: "Navigate To [DivePosition]", category: "Action/Combat", id: "85ed73fc180ad8b596777a7a20e7f138")]
public partial class WaterPhaseNavAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<SplineContainer> DivePosition;
    private NavMeshAgent navAgent;
    protected override Status OnStart()
    {
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
       
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (DivePosition.Value == null)
        {
            navAgent.isStopped = true;
            return Status.Failure;
        }
        navAgent.speed = 5;
        navAgent.destination = DivePosition.Value.transform.position;
        float distance = Vector3.Distance(DivePosition.Value.transform.position, Agent.Value.transform.position);
        if (distance <= 5)
        {
            //navAgent.isStopped = true;
            //navAgent.ResetPath();
            return Status.Success;
        }
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

