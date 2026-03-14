using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File created: 13/03/2026
// Author: Samuel Hogan
// Commands the Rabbit at index number ActiveRabbitIndex in rabbitGroup to fire its projectile.
//

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CommandRabbitToFireProjectile", story: "Commands Rabbit number [ActiveRabbitIndex] in [rabbitGroup] to fire projectile.", category: "Action/Combat", id: "cd49b2cfda0920905e7caf224cd83c97")]
public partial class CommandRabbitToFireProjectileAction : Action
{
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;

    protected override Status OnStart()
    {

        if(     ActiveRabbitIndex   != null
            &&  rabbitGroup     != null)
        {

            rabbitGroup.Value.CommandRabbitToFireProjectile(ActiveRabbitIndex);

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

