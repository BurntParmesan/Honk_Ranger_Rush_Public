using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CustomWait", story: "Wait between [min] and [max] seconds", category: "Action/Delay", id: "2a20a1f8da6aee1736f1ea319776bc4f")]
public partial class CustomWaitAction : Action
{
    [SerializeReference] public BlackboardVariable<float> Min;
    [SerializeReference] public BlackboardVariable<float> Max;
    [SerializeReference] public BlackboardVariable<bool> isActivated;
    private float m_Timer = 0.0f;

    protected override Status OnStart()
    {
        m_Timer = UnityEngine.Random.Range(Min, Max);
        if (m_Timer <= 0.0f || isActivated)
        {
            return Status.Success;
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        m_Timer -= Time.deltaTime;
        if (m_Timer <= 0 || isActivated)
        {
            return Status.Success;
        }

        return Status.Running;
    }
}

