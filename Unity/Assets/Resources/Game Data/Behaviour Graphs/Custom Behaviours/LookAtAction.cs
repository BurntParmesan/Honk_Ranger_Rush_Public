using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "LookAt", story: "Agent: [Agent] Look at Taget: [Target]", category: "Action", id: "09b1c4e1912bf8764ddfbc7395738747")]
public partial class LookAtAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {

        if (Agent.Value.TryGetComponent<NavMeshAgent>(out NavMeshAgent navMeshAgent))
        {
            navMeshAgent.updateRotation = false;
            Agent.Value.transform.LookAt(Target.Value.transform);
            navMeshAgent.updateRotation = true;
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

