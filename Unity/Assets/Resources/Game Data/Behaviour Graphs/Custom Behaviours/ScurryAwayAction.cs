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
    Vector3 boundaryPosition;

    protected override Status OnStart()
    {
        Vector3 pos = new Vector3(Self.Value.transform.position.x, Self.Value.transform.position.y, Self.Value.transform.position.z);
        Collider[] hitInfos = Physics.OverlapSphere(pos, 60.0f);
        Vector3 closestBoundary = Vector3.positiveInfinity;
        NavMeshHit hit;
        Self.Value.GetComponent<NavMeshAgent>().FindClosestEdge(out hit);
        Self.Value.GetComponent<NavMeshAgent>().SetDestination(hit.position);

        //foreach (Collider hitInfo in hitInfos)
        //{
        //    if (hitInfo.CompareTag("Boundary"))
        //    {
        //        if(Vector3.Distance(Self.Value.transform.position, hitInfo.transform.position) < Vector3.Distance(Self.Value.transform.position, closestBoundary))
        //        {
        //            closestBoundary = hitInfo.transform.position;
        //        }
        //    }
        //}

        //boundaryPosition = closestBoundary;

        //if (Self.Value.GetComponent<NavMeshAgent>().isOnNavMesh)
        //{
        //    Self.Value.GetComponent<NavMeshAgent>().SetDestination(closestBoundary);
        //}

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //if(Vector3.Distance(boundaryPosition, Self.Value.transform.position) > 3.0f)
        if(Vector3.Distance(Self.Value.GetComponent<NavMeshAgent>().destination, Self.Value.transform.position) > 2.0f)
        {
            return Status.Running;
        }

        return Status.Success;
    }
}

