using System;
using Unity.Behavior;
using UnityEngine;
using System.Collections.Generic;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 13/03/2026
// Author: Samuel Hogan
// Increments the ActiveRabbitIndex by one, looping if at max.
//
//
// Ver. 0.1.2: 18/03/2026: Samuel Hogan
// + Added check to ensure an active rabbit is selected
// + Uses initial rabbit count instead of rabbits count from rabbitGroup


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncrementActiveRabbitIndex", story: "Increments [ActiveRabbitIndex] by 1, looping if at max.", category: "Action/Combat", id: "b9ece2dbf4412a3e56069ae0eab5f9cf")]
public partial class IncrementActiveRabbitIndexAction : Action
{
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;
    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;

    protected override Status OnStart()
    {
        if(     ActiveRabbitIndex   != null
            &&  rabbitGroup         != null
            &&  InitialRabbitCount  != null
            &&  RabbitsActive       != null)
        {
            ActiveRabbitIndex.Value += 1;

            if (ActiveRabbitIndex.Value >= InitialRabbitCount.Value)
            {
                ActiveRabbitIndex.Value -= InitialRabbitCount.Value;
            }

            while (RabbitsActive.Value[ActiveRabbitIndex.Value] == false)
            {
                ActiveRabbitIndex.Value += 1;
                if (ActiveRabbitIndex.Value >= InitialRabbitCount.Value)
                {
                    break;
                }
            }

            if( ActiveRabbitIndex.Value >= InitialRabbitCount.Value)
            {
                ActiveRabbitIndex.Value -= InitialRabbitCount.Value;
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

