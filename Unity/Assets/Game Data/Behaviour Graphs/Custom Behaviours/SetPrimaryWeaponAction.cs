using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// File created: 23/11/2025
// Author: Samuel Hogan
// This script will assign the "PrimaryWeapon" blackboard value to be the weapon equipped in the primary weapon slot
// 
// Ver 1.1.2: 29/11/2025: Felix Turgeon
// + Replaced calls to nonexistent playerInstanceProperties
//
// Ver. 1.1.3: 15/01/2026: Samuel Hogan
// + changed version history from 0.#edit number# to #version#.#feature#.#fix#
//
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetPrimaryWeapon", story: "Sets PrimaryWeapon to be the primary weapon.", category: "Action", id: "eead9cd9bc199dd8cab86a46798d0077")]
public partial class SetPrimaryWeaponAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<WeaponDefinition> PrimaryWeapon;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        WeaponInstance weaponInstance = (WeaponInstance)Self.Value.GetComponent<PlayerInstance>().playerInventory.slotA.StoredItem();

        if (weaponInstance != null)
        {
            PrimaryWeapon.Value = weaponInstance.myDefinition;
            Debug.Log("weapon instance set successfully");
            return Status.Success;
        }
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

