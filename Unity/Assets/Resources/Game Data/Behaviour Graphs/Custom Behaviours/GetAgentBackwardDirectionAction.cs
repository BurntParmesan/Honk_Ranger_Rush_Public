using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GetAgentBackwardDirection", story: "Agent: [Agent] get Backward direction: [backwardDirection]", category: "Action/Find", id: "30f81180bbd06c97fdbabdcad900ce95")]
public partial class GetAgentBackwardDirectionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> BackwardDirection;
    [SerializeReference] public BlackboardVariable<float> Multiplier;
    protected override Status OnStart()
    {
        if (BackwardDirection != null && Agent != null)
        {
            float multi = Multiplier.Value==0.0f ? 1.0f : Multiplier.Value;
            BackwardDirection.Value = -Agent.Value.transform.forward * multi;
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

