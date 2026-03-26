using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetAnimationOverride", story: "Agent: [Agent] set Animator Override: [AnimatorOverride]", category: "Action/Animation", id: "16004ddb5d44f80f7b876ca0e9e760e3")]
public partial class SetAnimationOverrideAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<AnimatorOverrideController> AnimatorOverride;

    protected override Status OnStart()
    {
        if (Agent.Value.TryGetComponent(out HonkObject honkObject))
        {
            if(AnimatorOverride!=null)
                honkObject.OverrideAnimatorController(AnimatorOverride.Value);
            if (honkObject.TryGetComponent<Animator>(out Animator animator))
            {
                animator.runtimeAnimatorController = AnimatorOverride;
            }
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

