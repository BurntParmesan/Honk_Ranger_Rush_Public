using System;
using Unity.Behavior;
using System.Collections.Generic;
using UnityEngine;
using Action = Unity.Behavior.Action;
using UnityEngine.AI;
using Unity.Properties;
// File created: 13/03/2026
// Author: Samuel Hogan
// Initialized parameters relevant to RabbitGroup
//
//
// Ver. 0.1.2: 18/03/2026: Samuel Hogan
// + Added more values to be initialized
//
// Ver. 0.1.3: 20/03/2026: Samuel Hogan
// + Additionally initializes rabbits as a list of game objects
//
// Ver. 0.1.4: 26/03/2026: Samuel Hogan
// + Added NavAgent to list of initialized variables.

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
    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Rabbits;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;

    protected override Status OnStart()
    {

        if (    isInit                  != null
            &&  ActiveRabbitIndex       != null
            &&  TotalRabbitCount        != null
            &&  rabbitGroup             != null
            &&  AllProjectilesAreFired  != null
            &&  RabbitGroupState        != null
            &&  HomeLocation            != null
            &&  Rabbits                 != null
            &&  NavAgent                != null)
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

                InitialRabbitCount.Value = TotalRabbitCount.Value;

                NavAgent.Value = Self.Value.gameObject.GetComponent<NavMeshAgent>();


                for (int i = 0; i < TotalRabbitCount.Value; i++)
                {
                    RabbitsActive.Value.Add(true);

                    Rabbits.Value.Add(group.rabbits[i]);
                }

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

