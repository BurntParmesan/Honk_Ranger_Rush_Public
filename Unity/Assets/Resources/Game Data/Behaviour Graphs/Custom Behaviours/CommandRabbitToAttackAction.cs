using System;
using Unity.Behavior;
using UnityEngine;
using System.Collections.Generic;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 13/03/2026
// Author: Samuel Hogan
// Commands the Rabbit at index number ActiveRabbitIndex in rabbitGroup to begin an attack on the player.
//
// Ver. 0.1.2: 17/03/2026: Samuel Hogan
// + Now correctly sets AttackState instead of RabbitState
//
// Ver. 0.1.3: 18/03/2026: Samuel Hogan
// + Added checks to make sure an active rabbit is "given the command"
//
// Ver. 0.1.4: 20/03/2026: Samuel Hogan
// + Now accesses rabbits directly to "command" them
//
// Ver. 0.1.5: 25/03/2026: Samuel Hogan
// + Switched from ERabbitAttackState enum to EEnemyAggressionState enum

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CommandRabbitToAttack", story: "Command rabbit at index [activeRabbitIndex] in [rabbitGroup] to attack its target.", category: "Action", id: "33eb67a38bcc5f2bc79718be2e97fd7b")]
public partial class CommandRabbitToAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;
    [SerializeReference] public BlackboardVariable<int> TotalRabbitCount;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Rabbits;
    protected override Status OnStart()
    {
        if(     ActiveRabbitIndex   != null
            &&  rabbitGroup         != null
            &&  RabbitsActive       != null
            &&  InitialRabbitCount  != null
            &&  TotalRabbitCount    != null
            &&  Rabbits             != null
            &&  TotalRabbitCount.Value != 0) // cannot work if no rabbits are left
        {

            //while (RabbitsActive.Value[ActiveRabbitIndex.Value] == false)
            //{
            //    ActiveRabbitIndex.Value += 1;

            //    if(ActiveRabbitIndex.Value >= InitialRabbitCount.Value)
            //    {
            //        ActiveRabbitIndex.Value -= InitialRabbitCount.Value;
            //    }
            //}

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

            if(agent)
            {
                agent.BlackboardReference.SetVariableValue("AggroState", EEnemyAggressionState.Pursuing);
                return Status.Success;
            }

            //if(rabbitGroup.Value.rabbits[ActiveRabbitIndex.Value].gameObject.GetComponent<BehaviorGraph>().BlackboardReference.SetVariableValue("RabbitState", ERabbitAttackState.Persuing))
            //{

            //}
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

