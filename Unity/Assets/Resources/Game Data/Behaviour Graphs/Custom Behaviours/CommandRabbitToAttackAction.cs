using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 13/03/2026
// Author: Samuel Hogan
// Commands the Rabbit at index number ActiveRabbitIndex in rabbitGroup to begin an attack on the player.
//
//
// 17/03/2026
// HOGANADDAHEADERCOMMENT

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CommandRabbitToAttack", story: "Command rabbit at index [activeRabbitIndex] in [rabbitGroup] to attack its target.", category: "Action", id: "33eb67a38bcc5f2bc79718be2e97fd7b")]
public partial class CommandRabbitToAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    protected override Status OnStart()
    {
        if(     ActiveRabbitIndex   != null
            &&  rabbitGroup      != null)
        {
            BehaviorGraphAgent agent = rabbitGroup.Value.rabbits[ActiveRabbitIndex.Value].gameObject.GetComponent<BehaviorGraphAgent>();

            if(agent)
            {
                agent.BlackboardReference.SetVariableValue("AttackState", ERabbitAttackState.Persuing);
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

