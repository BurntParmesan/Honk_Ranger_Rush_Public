using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Flee", story: "Flees from [player]", category: "Action/Navigation", id: "48e18bbb3b9c7ae65768d0ee65539d84")]
public partial class FleeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    Vector3 destination;
    protected override Status OnStart()
    {
        RunAway();
        return Status.Success;
    }

    void RunAway()
    {
        NavMeshAgent navAgent = Self.Value.GetComponent<NavMeshAgent>();

        if (navAgent.enabled == false)
        {
            navAgent.enabled = true;
        }

        if (navAgent.isOnNavMesh)
        {
            Vector3 direction = Self.Value.transform.position - Player.Value.transform.position;

            NavMeshHit hit;
            navAgent.FindClosestEdge(out hit);
            float distanceFromEdge = Vector3.Distance(hit.position, Self.Value.transform.position);

            float strength = 3 - distanceFromEdge;
            strength = Mathf.Clamp(strength, 0.0f, 3.0f);

            Vector3 navNormal = hit.normal * strength;

            destination = Vector3.Normalize(direction);
            destination += navNormal;
            destination = Self.Value.transform.position + destination * 2;

        
            navAgent.SetDestination(destination);
        }
    }
}

