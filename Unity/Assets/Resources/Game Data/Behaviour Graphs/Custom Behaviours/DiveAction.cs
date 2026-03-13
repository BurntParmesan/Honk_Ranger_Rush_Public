using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Splines;
using UnityEngine.AI;
using System.Collections;
using UnityEngine.UI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Dive", story: "Dive [Self] From Surface to Water", category: "Action", id: "e124403593df8288ac5e9d84c7ac9e50")]
public partial class DiveAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> animationLock;
    [SerializeReference] public BlackboardVariable<EBossPhase> phase;
    SplineAnimate walrusAnim;
    bool animationTrigger = false;
    float ACTIVATION_DELAY = 1f;
    float time = 0f;
    protected override Status OnStart()
    {
        walrusAnim = Self.Value.GetComponent<SplineAnimate>();
        
        if (walrusAnim == null)
        {
            return Status.Failure;
        }
        //
        if (animationTrigger == false && walrusAnim.IsPlaying == false)
        {
            Self.Value.GetComponent<NavMeshAgent>().ResetPath();
            time = 0f;
            ACTIVATION_DELAY = walrusAnim.Duration;
            walrusAnim.Restart(false);
            walrusAnim.Play();
            animationTrigger = true;
        }
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (animationTrigger && walrusAnim.IsPlaying == false)
        {
            animationTrigger = false;
            animationLock.Value = false;
            //phase.Value = EBossPhase.Phase2;
            return Status.Success;
        }
        if (time < ACTIVATION_DELAY + 0.1f)
        {
            time += Time.deltaTime;
            return Status.Running;
        }
        animationTrigger = false;
        animationLock.Value = false;
        return Status.Success;
    }
}

