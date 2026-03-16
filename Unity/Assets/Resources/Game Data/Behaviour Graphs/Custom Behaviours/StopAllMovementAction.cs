using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StopAllMovement", story: "Remove Movement from [Self]", category: "Action/Navigation", id: "eec260ffea33fc15fdd28d522bb8622f")]
public partial class StopAllMovementAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> stopMovement;
    [SerializeReference] public BlackboardVariable<float> Speed;
    protected override Status OnStart()
    {
        
        Self.Value.GetComponent<NavMeshAgent>().speed = Speed;
        //Self.Value.GetComponent<NavMeshAgent>().velocity = (stopMovement) ? Vector3.zero : Self.Value.GetComponent<NavMeshAgent>().velocity;
        if (Self.Value.GetComponent<NavMeshAgent>().enabled)
            Self.Value.GetComponent<NavMeshAgent>().isStopped = stopMovement;
        Self.Value.GetComponent<NavMeshAgent>().enabled = !stopMovement;
        Self.Value.GetComponent<Rigidbody>().constraints = (stopMovement)? RigidbodyConstraints.FreezeAll : RigidbodyConstraints.None;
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

