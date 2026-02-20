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
        destination = Self.Value.transform.position - Player.Value.transform.position;
        destination = Vector3.Normalize(destination);
        destination = Self.Value.transform.position + (destination * 5.0f);
        Self.Value.GetComponent<NavMeshAgent>().SetDestination(destination);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(Vector3.Distance(Self.Value.transform.position, destination) > 2)
        {
            return Status.Running;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

