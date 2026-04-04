using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;
// File Created: 02/04/2026
// Author: Samuel Hogan
// Edge case catcher: if no rabbits are attacking and a report is being awaited, will set awaiting report to false so a rabbit can be ordered to attack.
//
// Ver. 0.1.2: 04/04/2026: Samuel Hogan
// + Added check in case RabbitsActive[i] is true but Rabbits[i] is null

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckIfRabbitAttacking", story: "Sets [AwaitingReport] based on if the one remaining rabbit is attacking.", category: "Action/Combat", id: "c344e6daa6e754bfe89f45faa6aa044c")]
public partial class CheckIfRabbitAttackingAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> AwaitingReport;
    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Rabbits;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;

    protected override Status OnStart()
    {
        if (    AwaitingReport      != null
            &&  RabbitsActive       != null
            &&  Rabbits             != null
            &&  InitialRabbitCount  != null)
        {
            for (int i = 0; i < InitialRabbitCount.Value; i++)
            {
                if (RabbitsActive.Value[i] && Rabbits.Value[i])
                {
                    BehaviorGraphAgent agent = Rabbits.Value[i].gameObject.GetComponent<BehaviorGraphAgent>();

                    if (agent)
                    {
                        EEnemyAggressionState state;
                        agent.BlackboardReference.GetVariableValue<EEnemyAggressionState>("AggroState", out state);// == EEnemyAggressionState.Attacking || EEnemyAggressionState.Pursuing;
                        AwaitingReport.Value = (state == EEnemyAggressionState.Attacking || state == EEnemyAggressionState.Pursuing);
                    }
                }
            }


            return Status.Success;
        }
        return Status.Failure;
    }
}

