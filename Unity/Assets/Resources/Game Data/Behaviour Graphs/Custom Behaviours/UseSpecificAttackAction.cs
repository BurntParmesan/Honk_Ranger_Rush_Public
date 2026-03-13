// File created: 04/03/2026:
// Author: Felix Turgeon
// Uses a specific attack if the enemy has the hand for it

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Linq;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UseSpecificAttack", story: "Attacks with: [attack]", category: "Action", id: "283743b6a8e481ddd43ff8d97a3a7cbe")]
public partial class UseSpecificAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<WeaponDefinition> Attack;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> Cooldown;

    Inventory enemyAttacks;

    protected override Status OnStart()
    {
        enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        var attack = enemyAttacks.Contents.Where(x=> x.StoredItem().Definition == Attack).FirstOrDefault();
        if(attack == null) return Status.Failure;
        attack.StoredItem().Use();
        Cooldown.Value = (attack.StoredItem().myDefinition as WeaponDefinition).weaponCooldownTime;
        return Status.Success;
    }
}

