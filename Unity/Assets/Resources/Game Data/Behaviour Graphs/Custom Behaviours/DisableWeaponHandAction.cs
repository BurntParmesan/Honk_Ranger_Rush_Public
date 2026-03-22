using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DisableWeaponHand", story: "Agent: [Agent] disable weapon hand: [weaponDefinition]", category: "Action", id: "2f544345a4eb605efbf651cf54c0e127")]
public partial class DisableWeaponHandAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<WeaponDefinition> weaponDefinition;

    protected override Status OnStart()
    {
        WeaponDefinition[] weaponDefList = Agent.Value.GetComponentsInChildren<WeaponDefinition>();
        if (weaponDefList.Length > 0)
        {
            foreach (var weapon in weaponDefList)
            {
                if (weaponDefinition == weapon)
                {
                    weapon.GameObject().transform.parent.gameObject.SetActive(false);
                    break;
                }
            }
        }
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

