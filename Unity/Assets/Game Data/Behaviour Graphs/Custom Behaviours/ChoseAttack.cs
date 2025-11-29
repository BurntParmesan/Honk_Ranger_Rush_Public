// File created: 10/10/2025:
// Author: Thomas Rozon
// This script chooses an attack for a basic enemy based on custom logic.
//
// Ver 0.01: 10/10/2025: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 27/11/2025: Michael Vogl
// + Rebirth of script
// + Hijacked this script and turned it into the attack node due to values not being passed to UseAttackAction

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChoseAttack", story: "Decides which attack to use", category: "Action/Combat", id: "17dcaa40dc7439a9d33e4cf54057e8a3")]
public partial class ChoseAttack : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<int> AttackIndex;
    //[SerializeReference] public BlackboardVariable<GameObject> SelectedAttack;

    //[SerializeReference] public BlackboardVariable<WeaponObject> SelectedAttack;
    //[SerializeReference] public BlackboardVariable<EBaseEnemyAttacks> Attacks;

    private Inventory enemyAttacks;
    protected override Status OnStart()
    {
        enemyAttacks = Self.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {        
        //EBaseEnemyAttacks attack = EBaseEnemyAttacks.Invalid;

        if (enemyAttacks != null)
        {
            int temp = UnityEngine.Random.Range(0, enemyAttacks.InventorySize);

            //switch (temp)
            //{
            //    case 0:
            //        {
            //            attack = EBaseEnemyAttacks.Attack1;
                        
            //            break;
            //        }
            //    case 1:
            //        {
            //            attack = EBaseEnemyAttacks.Attack2;
            //            break;
            //        }
            //    case 2:
            //        {
            //            attack = EBaseEnemyAttacks.Special;
            //            break;
            //        }
            //    default:
            //        {
            //            attack = EBaseEnemyAttacks.Invalid;
            //            break;
            //        }
            //}

            //WeaponInstance selectedWeapon = (WeaponInstance)enemyAttacks.Contents[temp].StoredItem();
            //selectedWeapon.Use();

            //THOMAS: I don't know what Attack does or how SelectedAttack gets passed to UseAttackAction
            //SelectedAttack.Value = enemyAttacks.Contents[temp].StoredItem().honkObject.gameObject;
            AttackIndex.Value = temp;
            //SelectedAttack.Value.GetComponentInChildren<WeaponObject>().honkEntity.UseWeapon(new Vector3(1.0f, 1.0f, 1.0f));
        }
        
        //Attacks.Value = attack;

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

