using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayAnimation", story: "Agent: [Agent] Play Animation: [Animation]", category: "Action/Animation", id: "4178cd8b5f7cce1a8723a56f07371b1c")]
public partial class PlayAnimationAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<EAnimation> Animation;
    [SerializeReference] public BlackboardVariable<int> bodyLayer;
    [SerializeReference] public BlackboardVariable<bool> lockLayer;
    [SerializeReference] public BlackboardVariable<bool> bypassLock;
    [SerializeReference] public BlackboardVariable<float> lockDuration;
    [SerializeReference] public BlackboardVariable<float> crossfade;
    protected override Status OnStart()
    {
        if (Agent == null)
        {
            return Status.Uninitialized;
        }
        crossfade.Value = crossfade.Value <= 0 ? 0.2f : crossfade.Value;
        if (Agent.Value.TryGetComponent(out HonkObject honkObject))
        {
            float lockTime = lockDuration.Value;
            honkObject.Play(Animation.Value, bodyLayer.Value, lockLayer.Value, bypassLock.Value, crossfade.Value, 1, lockTime);
        }
        else if (Agent.Value.TryGetComponent(out Animator animator))
        {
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

