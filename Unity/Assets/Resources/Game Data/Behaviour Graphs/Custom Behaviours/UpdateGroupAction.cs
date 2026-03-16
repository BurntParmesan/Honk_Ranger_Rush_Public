using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateGroup", story: "Updates the [Self] [RabbitGroup] .", category: "Action/Combat", id: "e30ce9bf2aff2ead1e0ab74824dfab49")]
public partial class UpdateGroupAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;
    [SerializeReference] public BlackboardVariable<bool> GroupIsEmpty;
    [SerializeReference] public BlackboardVariable<int>TotalRabbitCount;

    protected override Status OnStart()
    {
        if(     Self                != null
            &&  RabbitGroup         != null
            &&  GroupIsEmpty        != null
            &&  TotalRabbitCount    != null)
        {
            //if (RabbitGroup.Value.rabbits.Count == 0)
            //{
            //    GroupIsEmpty.Value = true;
            //}
            TotalRabbitCount.Value = RabbitGroup.Value.rabbits.Count;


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

