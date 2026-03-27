using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
// File Created: 15/03/2026
// Author: Samuel Hogan
// Moves to a random position within a certain range of a specific gameObject
//
// Ver. 0.1.2: 27/03/2026: Samuel Hogan
// + navAgent is now a blackboard variable instead of a private member.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GoToPatrolPointOffTarget", story: "Navigates [self] to a point within [Range] units of [PatrolCentre] .", category: "Action/Navigation", id: "13d0abaa83e87be8140fa883f75a1c1e")]
public partial class GoToPatrolPointOffTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Range;
    [SerializeReference] public BlackboardVariable<GameObject> PatrolCentre;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> navAgent;
    //private NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        if(     Self            != null
            &&  Range           != null
            &&  PatrolCentre    != null
            &&  navAgent        != null)
        {
            //navAgent.Value = Self.Value.GetComponent<NavMeshAgent>();
            if (navAgent.Value.isActiveAndEnabled && navAgent.Value.isOnNavMesh)
            {
                Vector3 patrolPoint = new Vector3(PatrolCentre.Value.transform.position.x + UnityEngine.Random.Range(-Range, Range), 0, PatrolCentre.Value.transform.position.z + UnityEngine.Random.Range(-Range, Range));
                navAgent.Value.destination = patrolPoint;
            }


        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

