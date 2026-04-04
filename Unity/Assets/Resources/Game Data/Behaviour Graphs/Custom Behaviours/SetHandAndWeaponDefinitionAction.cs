using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
// File Created: 02/04/2026
// Author: Samuel Hogan
// This script will set Hand and WeaponDefinition on the behaviour graph.

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetHandAndWeaponDefinition", story: "Sets [Hand] and [WeaponDefinition] .", category: "Action", id: "dd297d6adc2a46e13f970e6a8d57f6de")]
public partial class SetHandAndWeaponDefinitionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Hand> hand;
    [SerializeReference] public BlackboardVariable<WeaponDefinition> weaponDefinition;

    protected override Status OnStart()
    {
        if(     Self                != null
            &&  hand                != null
            &&  weaponDefinition    != null)
        {
            hand.Value = Self.Value.GetComponentInChildren<Hand>();
            weaponDefinition.Value = (Self.Value.GetComponent<PlayerObject>().honkEntity.playerInventory.slotA.StoredItem() as WeaponInstance).myDefinition;

            if(weaponDefinition.Value == null)
            {
                return Status.Failure;
            }

            return Status.Success;
        }
        return Status.Failure;
    }
}

