using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;
using Action = Unity.Behavior.Action;
// File created: 23/11/2025
// Author: Samuel Hogan
// This script will force the player to use their primary weapon
//
// Ver 0.1: 29/11/2025: Felix Turgeon
// + Replaced calls to nonexistent playerInstanceProperties
//
// Ver 0.2: 30/11/2025: Samuel Hogan
// + now uses OnSlotAForceUse() funciton

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayerBasicAttack", story: "[Self] will use their primary weapon.", category: "Action", id: "7c4ea9cbff27dba13dcf1b721d623716")]
public partial class PlayerBasicAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {

        Self.Value.GetComponent<PlayerObject>().OnSlotAForceUse();

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

