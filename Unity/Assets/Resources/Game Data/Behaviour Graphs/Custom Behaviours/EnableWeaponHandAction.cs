using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnableWeaponHand", story: "Agent: [Agent] enable weapon hand: [weaponDefinition]", category: "Action", id: "2406355f8531ebeaa472121c90913133")]
public partial class EnableWeaponHandAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<WeaponDefinition> weaponDefinition;
    [SerializeReference] public BlackboardVariable<bool> disableOtherWeapons;
    protected override Status OnStart()
    {
        WeaponObject[] WeaponObjectList=Agent.Value.GetComponentsInChildren<WeaponObject>();
        if (WeaponObjectList.Length > 0)
        {
            foreach (var weapon in WeaponObjectList)
            {
                if (weaponDefinition.Value == weapon.honkEntity.myDefinition)
                {
                    weapon.GetComponentInChildren<MeshRenderer>().enabled = true;
                    //weapon.GameObject().transform.parent.gameObject.SetActive(true);
                    break;
                }
            }
        }
        if (disableOtherWeapons.Value)
        {
            if (WeaponObjectList.Length > 0)
            {
                foreach (var weapon in WeaponObjectList)
                {
                    if (weaponDefinition.Value != weapon.honkEntity.myDefinition)
                    {
                        weapon.GetComponentInChildren<MeshRenderer>().enabled = false;
                        //weapon.GameObject().transform.parent.gameObject.SetActive(false);
                    }
                }
            }
        }
        //Hand.Value.SetActive(true);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

