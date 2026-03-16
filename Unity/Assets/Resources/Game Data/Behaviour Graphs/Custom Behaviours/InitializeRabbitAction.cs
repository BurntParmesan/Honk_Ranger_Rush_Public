using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File Created: 15/03/2026
// Author: Samuel Hogan
// Initializes self, rabbit specific

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitializeRabbit", story: "Initializes the [Self] Rabbit.", category: "Action", id: "c242df7a5618a84774b731f39935e7b5")]
public partial class InitializeRabbitAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> isInit;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> RabbitGroupState;

    protected override Status OnStart()
    {
        if (isInit != null
            //&& ActiveRabbitIndex != null
            //&& TotalRabbitCount != null
            && rabbitGroup != null
            //&& AllProjectilesAreFired != null
            && RabbitGroupState != null
            /*&& HomeLocation != null*/)
        {
            RabbitGroup group = Self.Value.gameObject.GetComponent<GroupBehaviour>().homeGroup;

            if(group != null )
            {
                rabbitGroup.Value = group;

                RabbitGroupState.Value = ERabbitGroupState.Waiting;

                isInit.Value = true;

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

