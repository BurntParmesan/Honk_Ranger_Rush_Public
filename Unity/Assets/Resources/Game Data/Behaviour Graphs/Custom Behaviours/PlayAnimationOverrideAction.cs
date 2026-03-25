using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayAnimationOverride", story: "Agent: [Agent] Animator Override: [AnimationOverride] Play Animation: [Animation]", category: "Action/Animation", id: "89468fab13ae4e9985d74632d8962163")]
public partial class PlayAnimationOverrideAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<AnimatorOverrideController> AnimationOverride;
    [SerializeReference] public BlackboardVariable<EAnimation> Animation;
    [SerializeReference] public BlackboardVariable<int> bodyLayer;
    [SerializeReference] public BlackboardVariable<bool> lockLayer;
    [SerializeReference] public BlackboardVariable<bool> bypassLock;
    [SerializeReference] public BlackboardVariable<float> lockDuration;
    [SerializeReference] public BlackboardVariable<float> crossfade;
    //[SerializeReference] public BlackboardVariable<bool> reverseAnimation;
    protected override Status OnStart()
    {
        if (Agent == null)
        {
            return Status.Uninitialized;
        }
        crossfade.Value = crossfade.Value <= 0 ? 0.2f : crossfade.Value;
        if (Agent.Value.TryGetComponent(out HonkObject honkObject))
        {
            //float animationSpeed = reverseAnimation ? -1 : 1;
            float lockTime = -1;
            if (lockDuration!=null)
                lockTime = lockDuration.Value;
            honkObject.OverrideAnimatorController(AnimationOverride.Value);
            honkObject.Play(Animation.Value, bodyLayer.Value, lockLayer.Value, bypassLock.Value, crossfade.Value,1, lockTime);
        }
        else if (Agent.Value.TryGetComponent(out Animator animator))
        {
            animator.runtimeAnimatorController = AnimationOverride.Value;
            animator.Play(Enum.GetName(typeof(EAnimation), Animation.Value), bodyLayer.Value);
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

