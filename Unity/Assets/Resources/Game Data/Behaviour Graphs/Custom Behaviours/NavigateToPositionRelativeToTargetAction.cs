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

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NavigateToPositionRelativeToTarget", story: "Sets [Self] to navigate to [position] relative to [target] .", category: "Action/Navigation", id: "a11cc3a08e68f96fa95b457f506e6ba3")]
public partial class NavigateToPositionRelativeToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    private NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        if(     Self        != null
            &&  Position    != null
            &&  Target      != null)
        {
            navAgent = Self.Value.GetComponent<NavMeshAgent>();

            if (navAgent.isActiveAndEnabled && navAgent.isOnNavMesh)
            {
                Vector3 patrolPoint = Target.Value.transform.position + Position.Value;
                navAgent.destination = patrolPoint;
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

