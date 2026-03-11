// File created: 09/03/2026:
// Author: Felix Turgeon
// Handles firing an AOE attack
//
// Ver. 0.1: 10/03/2026: Felix Turgeon
// + updated to allow aoe to be parented to enemy hand object
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Linq;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FireAOEAtPosition", story: "Attacks with an [Attack] at [position]", category: "Action", id: "2549149e64d79f330f055f22e76f163a")]
public partial class FireAoeAtPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    [SerializeReference] public BlackboardVariable<WeaponDefinition> Attack;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<float> Cooldown;
    [SerializeReference] public BlackboardVariable<bool> FireAtHandPosition;

    protected override Status OnStart()
    {
        var enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        var attack = enemyAttacks.Contents.Where(x => x.StoredItem().Definition == Attack).FirstOrDefault();
        if (attack == null) return Status.Failure;
        GameObject parent = null;
        if (attack.StoredItem() is WeaponInstance wI)
        {
            if (FireAtHandPosition)
            {
                foreach(var hand in Agent.Value.GetComponentsInChildren<Hand>())
                {
                    if(hand.attack == wI.myDefinition)
                    {
                        parent = hand.gameObject;
                        wI.AoeWorldPosition = hand.gameObject.transform.position;

                        break;
                    }
                }
            }
            else
            {
                wI.AoeWorldPosition = Position.Value;
            }

            if (wI.myDefinition.AOEPresentationPrefab)
            {
                GameObject presData;
                if (FireAtHandPosition && parent != null)
                {
                    presData = GameObject.Instantiate(wI.myDefinition.AOEPresentationPrefab, parent.transform);
                }
                else
                {
                    presData = GameObject.Instantiate(wI.myDefinition.AOEPresentationPrefab);
                }
                presData.GetComponent<AOEPresentationController>().SetEffect(wI.myDefinition, wI.AoeWorldPosition.Value, FireAtHandPosition);
            }
        }
        attack.StoredItem().Use();
        Cooldown.Value = (attack.StoredItem().myDefinition as WeaponDefinition).weaponCooldownTime;

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

