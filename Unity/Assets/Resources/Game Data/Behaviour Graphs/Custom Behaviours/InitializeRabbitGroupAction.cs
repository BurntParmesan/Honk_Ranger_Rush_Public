using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 13/03/2026
// Author: Samuel Hogan
// Initialized parameters relevant to RabbitGroup
//

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Initialize Rabbit Group", story: "Initializes the [self] Rabbit Group and parameters.", category: "Enemy", id: "604dbd0b8d478983b6b7267e7d4d5483")]
public partial class InitializeRabbitGroupAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> isInit;
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<int> TotalRabbitCount;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    [SerializeReference] public BlackboardVariable<bool> AllProjectilesAreFired;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> RabbitGroupState;
    [SerializeReference] public BlackboardVariable<Vector3> HomeLocation;

    protected override Status OnStart()
    {

        if (    isInit                  != null
            &&  ActiveRabbitIndex       != null
            &&  TotalRabbitCount        != null
            &&  rabbitGroup             != null
            &&  AllProjectilesAreFired  != null
            &&  RabbitGroupState        != null
            &&  HomeLocation            != null)
        {
            RabbitGroup group = Self.Value.gameObject.GetComponent<RabbitGroup>();

            if (group != null)
            {
                rabbitGroup.Value = group;

                ActiveRabbitIndex.Value = 0;

                TotalRabbitCount.Value = rabbitGroup.Value.rabbits.Count;

                isInit.Value = true;

                AllProjectilesAreFired.Value = false;

                HomeLocation.Value = Self.Value.transform.position;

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

