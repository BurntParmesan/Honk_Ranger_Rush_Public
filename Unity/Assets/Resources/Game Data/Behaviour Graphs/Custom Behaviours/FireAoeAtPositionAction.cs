// File created: 09/03/2026:
// Author: Felix Turgeon
// Handles firing an AOE attack
//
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

    protected override Status OnStart()
    {
        var enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        var attack = enemyAttacks.Contents.Where(x => x.StoredItem().Definition == Attack).FirstOrDefault();
        if (attack == null) return Status.Failure;
        if(attack.StoredItem() is WeaponInstance wI)
        {
            wI.AoeWorldPosition = Position.Value;
            if (wI.myDefinition.AOEPresentationPrefab)
            {
                var presData = GameObject.Instantiate(wI.myDefinition.AOEPresentationPrefab);
                presData.GetComponent<AOEPresentationController>().SetEffect(wI.myDefinition, Position.Value);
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

