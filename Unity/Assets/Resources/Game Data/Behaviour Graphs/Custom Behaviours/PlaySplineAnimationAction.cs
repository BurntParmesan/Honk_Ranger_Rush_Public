using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Splines;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlaySplineAnimation", story: "Agent: [Agent] Play Spline Animation", category: "Action/Animation", id: "4a4817e3907f55e47cc735c1749fbbf1")]
public partial class PlaySplineAnimationAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<bool> PlaySplineAnimation;
    [SerializeReference] public BlackboardVariable<bool> ActivateNavAgentAfterAnimation;
    SplineAnimate splineAnimate;
    NavMeshAgent navAgent;
    protected override Status OnStart()
    {
        EnemyObject self = Agent.Value.GetComponent<EnemyObject>();
        Agent.Value.TryGetComponent<NavMeshAgent>(out navAgent);
        if (self.cleansedVariant)
        {
            if (PlaySplineAnimation.Value)
            {
                if (self.cleansedVariant.TryGetComponent<SplineAnimate>(out splineAnimate))
                {
                    if (navAgent != null)
                        navAgent.enabled = false;
                    splineAnimate.Play();
                }
            }

        }  
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (splineAnimate != null)
        {
            if (splineAnimate.IsPlaying)
            {
                return Status.Running;
            }
            else if (ActivateNavAgentAfterAnimation.Value)
            {
                if (navAgent != null)
                    navAgent.enabled = true;
            }
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

