// File created: 04/03/2026:
// Author: Felix Turgeon
// strafes around the player between two specified distances

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StrafeAroundPlayer", story: "Strafes around the [player] between [MinDistance] and [MaxDistance] away", category: "Action", id: "0e160a9194f281f1509fe58e4646e045")]
public partial class StrafeAroundPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> MinDistance;
    [SerializeReference] public BlackboardVariable<float> MaxDistance;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> MinStepAngle;
    [SerializeReference] public BlackboardVariable<float> MaxStepAngle;

    NavMeshAgent navAgent;
    protected override Status OnStart()
    {
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
        if(navAgent == null) return Status.Failure;
        return Status.Running;

    }

    protected override Status OnUpdate()
    {
        float selectedDist = UnityEngine.Random.Range(MinDistance,MaxDistance+1);
        var direction = 1;
            if(UnityEngine.Random.Range(-1, 2) > 0)
            {
                direction = -1;
            }
            else
            {
                direction = 1;
            } 

            if(navAgent.isActiveAndEnabled && navAgent.isOnNavMesh)
            {
            Vector3 point = Player.Value.gameObject.transform.position;
            //get vector between player and enemy
            Vector3 directiion =  Agent.Value.gameObject.transform.position - point;
            directiion.Normalize();
            directiion *= selectedDist;
            float selectedAngle = UnityEngine.Random.Range(MinStepAngle,MaxStepAngle);
            Quaternion quat = Quaternion.AngleAxis(selectedAngle * direction,Vector3.up);
            directiion = quat * directiion;

            Debug.DrawRay(point,directiion, Color.white, 5.0f);

            navAgent.destination = point + directiion;
            Agent.Value.GetComponent<NavMeshAgent>().speed = Speed.Value/2.0f;

            }


        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

