using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will assign the "CanAttack" blackboard value to be true if the player's primary weapon is in the "Resting" state
// 
// Ver 0.1: 29/11/2025: Felix Turgeon
// + Replaced calls to nonexistent playerInstanceProperties
//

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckCanAttack", story: "Checks if the player is able to attack.", category: "Action/Combat", id: "5b52fe88801d23952c79a4f1f2d43b2f")]
public partial class CheckCanAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> CanAttack;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // get PlayerObject from Player GameObject
        PlayerObject pObject = Self.Value.GetComponent<PlayerObject>();
        if (pObject != null)
        {
            if (pObject.IsStaggered)
            {
                CanAttack.Value = false;
                return Status.Success;
            }
            // get PlayerInstance from PlayerObject
            PlayerInstance playerInstance = pObject.honkEntity;
            // get WeaponInstance of primary weapon from playerInstance
            WeaponInstance primaryWeapon = (WeaponInstance)playerInstance.playerInventory.slotA.StoredItem();
            if (primaryWeapon != null)
            {
                CanAttack.Value = primaryWeapon.GetState() == EWeaponState.Resting;
                Debug.Log("player can attack");
                return Status.Success;
            }
        }
        Debug.LogError("PlayerInstance is null");
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

