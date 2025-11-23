using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetPrimaryWeaponRange", story: "Sets [PrimaryWeaponRange] to the range of the Primary Weapon.", category: "Action", id: "339b92a15afe1c2a65cd6aabaff298dc")]
public partial class SetPrimaryWeaponRangeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> PrimaryWeaponRangeSquared;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // get PlayerObject from Player GameObject
        PlayerObject pObject = Self.Value.GetComponent<PlayerObject>();

        if(pObject != null )
        {
            // get PlayerInstance from PlayerObject
            PlayerInstance playerInstance = pObject.honkEntity;
            // get WeaponInstance of primary weapon from playerInstance
            WeaponInstance primaryWeapon = (WeaponInstance)playerInstance.primaryEquipped;
            if (primaryWeapon != null)
            {
                PrimaryWeaponRangeSquared.Value = primaryWeapon.myDefinition.rangeLength * primaryWeapon.myDefinition.rangeLength * 4; // range length is currently radius, not length
                Debug.Log("weapon range set successfully");
                return Status.Success;
            }
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

