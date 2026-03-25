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
    NavMeshAgent navAgent;
    SplineAnimate splineAnimate;
    protected override Status OnStart()
    {
        navAgent = Self.Value.GetComponent<NavMeshAgent>();
        splineAnimate = Self.Value.GetComponent<EnemyObject>().cleansedVariant.GetComponentInChildren<SplineAnimate>();
        if (splineAnimate != null)//not the cleanest solution but it works TODO find a better way in the future
        {
            navAgent.enabled = false;
            splineAnimate.Play();
            return Status.Running;
        }
        
        if (navAgent.enabled == false)
        {
            navAgent.enabled = true;
        }

        if (navAgent.isOnNavMesh)
        {
            Vector3 pos = new Vector3(Self.Value.transform.position.x, Self.Value.transform.position.y, Self.Value.transform.position.z);
            Collider[] hitInfos = Physics.OverlapSphere(pos, 60.0f);
            Vector3 closestBoundary = Vector3.positiveInfinity;
            NavMeshHit hit;
            navAgent.FindClosestEdge(out hit);
        
            navAgent.SetDestination(hit.position);
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (navAgent.enabled == false && splineAnimate != null)
        {
            if (splineAnimate.IsPlaying)
            {
                return Status.Running;
            }
            else
            {
                return Status.Success;
            }
        }
        //if(Vector3.Distance(boundaryPosition, Self.Value.transform.position) > 3.0f)
        if(Vector3.Distance(navAgent.destination, Self.Value.transform.position) > 2.0f)
        {
            return Status.Running;
        }

        return Status.Success;
    }
}

