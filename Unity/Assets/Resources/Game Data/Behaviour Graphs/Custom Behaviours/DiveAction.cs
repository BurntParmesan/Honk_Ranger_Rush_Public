using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Splines;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Dive", story: "Dive [Self] From Surface to Water", category: "Action", id: "e124403593df8288ac5e9d84c7ac9e50")]
public partial class DiveAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    SplineAnimate walrusAnim;
    protected override Status OnStart()
    {
        walrusAnim = Self.Value.GetComponent<SplineAnimate>();
        
        if (walrusAnim == null)
        {
            return Status.Failure;
        }
        //
        if (!walrusAnim.IsPlaying)
        {
            walrusAnim.Restart(false);
            walrusAnim.Play();
        }
           
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

