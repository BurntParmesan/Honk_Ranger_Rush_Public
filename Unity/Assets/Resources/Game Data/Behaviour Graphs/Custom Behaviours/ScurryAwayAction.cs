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
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    Vector3 boundaryPosition;

    protected override Status OnStart()
    {
        Vector3 pos = new Vector3(Self.Value.transform.position.x, Self.Value.transform.position.y - 30, Self.Value.transform.position.z);
        RaycastHit[] hitInfos = Physics.SphereCastAll(pos, 30.0f, Vector3.up, 60);
        Vector3 closestBoundary = Vector3.positiveInfinity;

        foreach (RaycastHit hitInfo in hitInfos)
        {
            if (hitInfo.collider.CompareTag("Boundary"))
            {
                if(Vector3.Distance(Self.Value.transform.position, hitInfo.transform.position) < Vector3.Distance(Self.Value.transform.position, closestBoundary))
                {
                    closestBoundary = hitInfo.transform.position;
                }
            }
        }


        boundaryPosition = closestBoundary;
        Self.Value.GetComponent<NavMeshAgent>().SetDestination(closestBoundary);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(Vector3.Distance(boundaryPosition, Self.Value.transform.position) > 3.0f)
        {
            return Status.Running;
        }

        return Status.Success;
    }
}

