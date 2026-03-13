using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 13/03/2026
// Author: Samuel Hogan
// Increments the ActiveRabbitIndex by one, looping if at max.
//


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncrementActiveRabbitIndex", story: "Increments [ActiveRabbitIndex] by 1, looping if at max.", category: "Action/Combat", id: "b9ece2dbf4412a3e56069ae0eab5f9cf")]
public partial class IncrementActiveRabbitIndexAction : Action
{
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;

    protected override Status OnStart()
    {
        if(     ActiveRabbitIndex   != null
            &&  rabbitGroup         != null)
        {
            ActiveRabbitIndex.Value += 1;

            if( ActiveRabbitIndex.Value >= rabbitGroup.Value.rabbits.Count )
            {
                ActiveRabbitIndex.Value -= rabbitGroup.Value.rabbits.Count;
            }
            return Status.Success;
        }

        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

