using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// 20/03/2026
// Sets all rabbits to the "persuing" ERabbitAttackState, used to avoid bugs when only one rabbit remains.
//
// Ver. 0.1.1: 25/03/2026: Samuel Hogan
// + Switched from ERabbitAttackState enum to EEnemyAggressionState enum

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CommandAllRabbitsAttack", story: "Commands all remaining [rabbits] in [rabbitGroup] to attack [Player] .", category: "Action/Combat", id: "b78de3e3fb3d67166841b59370b4bccc")]
public partial class CommandAllRabbitsAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> Rabbits;
    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;

    protected override Status OnStart()
    {
        if (rabbitGroup != null
            && RabbitsActive != null
            && InitialRabbitCount != null
            && Rabbits != null)
        {

            for (int i = 0; i < InitialRabbitCount.Value; i++)
            {
                if (RabbitsActive.Value[i])
                {
                    BehaviorGraphAgent agent = Rabbits.Value[i].gameObject.GetComponent<BehaviorGraphAgent>();

                    if (agent)
                    {
                        agent.BlackboardReference.SetVariableValue("AggroState", EEnemyAggressionState.Pursuing);
                    }
                }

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

