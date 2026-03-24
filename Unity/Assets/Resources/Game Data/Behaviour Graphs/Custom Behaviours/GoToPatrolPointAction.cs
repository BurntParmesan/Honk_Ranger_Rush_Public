using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GoToPatrolPoint", story: "Navigate to a patrol point", category: "Action/Navigation", id: "c70febfd8afc85e913fca7ff8282e83d")]
public partial class GoToPatrolPointAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> homeLocation;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;


    protected override Status OnStart()
    {
        if(NavAgent.Value.isActiveAndEnabled && NavAgent.Value.isOnNavMesh)
        {
            Vector3 patrolPoint = new Vector3(homeLocation.Value.x + UnityEngine.Random.Range(-10, 10), 0, homeLocation.Value.z + UnityEngine.Random.Range(-10, 10));
            NavAgent.Value.destination = patrolPoint;
        }


        return Status.Success;
    }
}

