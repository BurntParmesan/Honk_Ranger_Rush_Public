using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using Unity.VisualScripting;
using UnityEngine.Splines;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ScurryAway", story: "Scurries Away", category: "Action/Navigation", id: "65e48c12fbcbfa03c305972244c67b6f")]
public partial class ScurryAwayAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;

    Vector3 boundaryPosition;

    protected override Status OnStart()
    {
        if (NavAgent.Value.enabled == false)
        {
            NavAgent.Value.enabled = true;
        }

        if (NavAgent.Value.isOnNavMesh)
        {
            Vector3 pos = new Vector3(Self.Value.transform.position.x, Self.Value.transform.position.y, Self.Value.transform.position.z);
            Collider[] hitInfos = Physics.OverlapSphere(pos, 60.0f);
            Vector3 closestBoundary = Vector3.positiveInfinity;
            NavMeshHit hit;
            NavAgent.Value.FindClosestEdge(out hit);
        
            NavAgent.Value.SetDestination(hit.position);
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //if(Vector3.Distance(boundaryPosition, Self.Value.transform.position) > 3.0f)
        if(Vector3.Distance(NavAgent.Value.destination, Self.Value.transform.position) > 2.0f)
        {
            return Status.Running;
        }

        return Status.Success;
    }
}

