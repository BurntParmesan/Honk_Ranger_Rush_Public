using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 17/03/2026
// Author: Samuel Hogan
// Updates group information
//
// Ver. 0.1.2: 18/03/2026: Samuel Hogan
// + Attempted to add additional values to be updated, proved unneccesary
//
// Ver. 0.1.3: 20/03/2026: Samuel Hogan
// - Removed total rabbit count update, now rabbit count updates from reports, doing so here caused desyncronisations
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateGroup", story: "Updates the [Self] [RabbitGroup] .", category: "Action/Combat", id: "e30ce9bf2aff2ead1e0ab74824dfab49")]
public partial class UpdateGroupAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;
    [SerializeReference] public BlackboardVariable<bool> GroupIsEmpty;
    [SerializeReference] public BlackboardVariable<int>TotalRabbitCount;
    [SerializeReference] public BlackboardVariable<float> AggressionMeter;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> RabbitGroupState;
    [SerializeReference] public BlackboardVariable<bool> ARabbitIsAttacking;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;

    protected override Status OnStart()
    {
        if(     Self                != null
            &&  RabbitGroup         != null
            &&  GroupIsEmpty        != null
            &&  TotalRabbitCount    != null
            &&  AggressionMeter     != null
            &&  RabbitGroupState    != null
            &&  ARabbitIsAttacking  != null
            &&  InitialRabbitCount  != null)
        {
            //if (RabbitGroup.Value.rabbits.Count == 0)
            //{
            //    GroupIsEmpty.Value = true;
            //}

            RabbitGroup.Value.UpdateRabbitList();

            //TotalRabbitCount.Value = RabbitGroup.Value.rabbits.Count;

            RabbitGroupState.Value = RabbitGroup.Value.groupState;

            //AggressionMeter.Value = RabbitGroup.Value.honkEntity.AggressionMeter;

            //for(int i = 0; i < InitialRabbitCount.Value; i++)
            //{

            //}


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

