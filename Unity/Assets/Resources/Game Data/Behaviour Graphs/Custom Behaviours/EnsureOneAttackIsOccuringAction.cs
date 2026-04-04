using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;
// File created: 20/03/2026
// Author: Samuel Hogan
// Ensures that at least one enemy is in an attacking state in case active rabbit and awaiting report get set in a strange way, this is a safety net.
//
// Ver. 0.1.1: 25/03/2026: Samuel Hogan
// + Switched from using ERabbitAttackState to EEnemyAggressionState
//
// Ver. 0.1.2: 27/03/2026: Samuel Hogan
// + if AwaitingReport.Value is true, returns Status.Success instead of Status.Failure now
//
// Ver. 0.1.3: 04/04/2026: Samuel Hogan
// + Added check in case RabbitsActive[i] is true but Rabbits[i] is null

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnsureOneAttackIsOccuring", story: "Ensures that at least one rabbit is attacking", category: "Action/Combat", id: "6d89c4b4ac858ccebed2c723db1e5c86")]
public partial class EnsureOneAttackIsOccuringAction : Action
{

    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Rabbits;
    [SerializeReference] public BlackboardVariable<bool> AwaitingReport;


    protected override Status OnStart()
    {
        if (    RabbitsActive       != null
            &&  Rabbits             != null
            &&  AwaitingReport      != null)
        {
            if(AwaitingReport.Value == true)
            {
                return Status.Success;
            }
            bool atLeastOneAttacker = false;

            for (int i = 0; i < RabbitsActive.Value.Count; i++)
            {
                if (RabbitsActive.Value[i] && Rabbits.Value[i])
                {
                    BehaviorGraphAgent agent = Rabbits.Value[i].gameObject.GetComponent<BehaviorGraphAgent>();

                    if (agent)
                    {
                        agent.BlackboardReference.GetVariableValue<EEnemyAggressionState>("AggroState", out EEnemyAggressionState state);
                        if (state == EEnemyAggressionState.Attacking || state == EEnemyAggressionState.Pursuing)
                        {
                            atLeastOneAttacker = true;
                            return Status.Success;
                        }

                    }
                }
            }
            if (atLeastOneAttacker == false)
            {
                AwaitingReport.Value = false;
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

