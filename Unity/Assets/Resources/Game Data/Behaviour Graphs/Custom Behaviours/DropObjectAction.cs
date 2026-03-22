using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DropObject", story: "Agent: [Agent] Drop Object: [ObjectToDrop]", category: "Action", id: "e6ff7a98f0178ffac806e2048c2cf466")]
public partial class DropObjectAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> ObjectToDrop;

    protected override Status OnStart()
    {
        if (Agent != null && ObjectToDrop != null)
        {
            UnityEngine.Object.Instantiate(ObjectToDrop.Value, Agent.Value.transform.position, Agent.Value.transform.rotation);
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

