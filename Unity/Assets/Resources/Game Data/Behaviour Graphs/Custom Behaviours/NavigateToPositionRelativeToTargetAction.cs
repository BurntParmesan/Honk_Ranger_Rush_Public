using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
//
// File created: 18/03/2026
// Author: Samuel Hogan
// Sets self to naviage to a position relative to another gameobject
//
// Ver. 0.1.1: 27/03/2026: Samuel Hogan
// + navAgent is now a blackboard variable instead of a private member.
//
// Ver. 0.1.2: 29/03/2026: Samuel Hogan
// + Added a check for if Self or Target have been destroyed to prevent errors between levels

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NavigateToPositionRelativeToTarget", story: "Sets [Self] to navigate to [position] relative to [target] .", category: "Action/Navigation", id: "a11cc3a08e68f96fa95b457f506e6ba3")]
public partial class NavigateToPositionRelativeToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> navAgent;
    //private NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        if(     Self            != null
            &&  Position        != null
            &&  Target          != null
            &&  Self.Value      != null
            &&  Target.Value    != null)
        {
            //navAgent = Self.Value.GetComponent<NavMeshAgent>();

            if(Self.Value == null)
            {
                return Status.Failure;
            }

            if (navAgent.Value.isActiveAndEnabled && navAgent.Value.isOnNavMesh)
            {
                Vector3 patrolPoint = Target.Value.transform.position + Position.Value;
                navAgent.Value.destination = patrolPoint;
                return Status.Success;
            }
        }

        return Status.Failure;
    }
}

