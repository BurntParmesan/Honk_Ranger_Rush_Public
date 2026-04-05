using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;
// File created: 20/03/2026
// Author: Samuel Hogan
// Sets the active rabbit to the "waiting" AttackState.
//
// Ver. 0.1.1: 25/03/2026: Samuel Hogan
// + Switched from ERabbitAttackState enum to EEnemyAggressionState enum
//
// Ver. 0.1.2: 01/04/2026: Samuel Hogan
// + Sets AwaitingReport to false if a rabbit is commanded to retreat.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CommandRabbitToRetreat", story: "Command rabbit at index [ActiveRabbitIndex] in [rabbitGroup] to retreat from [Target] .", category: "Action/Combat", id: "bb813199bd865befda7729d52b01c9f3")]
public partial class CommandRabbitToRetreatAction : Action
{
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;
    [SerializeReference] public BlackboardVariable<int> TotalRabbitCount;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Rabbits;
    [SerializeReference] public BlackboardVariable<bool> AwaitingReport;
    protected override Status OnStart()
    {

        if (ActiveRabbitIndex   != null
        &&  rabbitGroup         != null
        &&  RabbitsActive       != null
        &&  InitialRabbitCount  != null
        &&  TotalRabbitCount    != null
        &&  Rabbits             != null
        &&  AwaitingReport      != null)
        {
            int reps = 0;

            do
            {
                if (RabbitsActive.Value[ActiveRabbitIndex.Value] == false)
                {
                    ActiveRabbitIndex.Value += 1;
                    if (ActiveRabbitIndex.Value >= InitialRabbitCount.Value)
                    {
                        ActiveRabbitIndex.Value -= InitialRabbitCount.Value;
                    }

                }
                reps++;
            } while (RabbitsActive.Value[ActiveRabbitIndex.Value] == false && reps < 2);



            BehaviorGraphAgent agent = Rabbits.Value[ActiveRabbitIndex.Value].gameObject.GetComponent<BehaviorGraphAgent>();

            if (agent)
            {
                agent.BlackboardReference.SetVariableValue("AggroState", EEnemyAggressionState.Waiting);
                AwaitingReport.Value = false;
                return Status.Success;
            }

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

