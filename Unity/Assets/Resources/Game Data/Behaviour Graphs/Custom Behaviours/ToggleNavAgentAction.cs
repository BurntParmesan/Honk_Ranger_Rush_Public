using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ToggleNavAgent", story: "[isEnabled] the Nav Agent: [Agent]", category: "Action", id: "8f1f8f092547661cd31db642fc8e2c79")]
public partial class ToggleNavAgentAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> IsEnabled;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        if (Agent.Value.TryGetComponent<NavMeshAgent>(out NavMeshAgent navMeshAgent))
        {
            navMeshAgent.enabled = IsEnabled.Value;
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

