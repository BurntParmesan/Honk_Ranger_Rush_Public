using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BasicChoseAttack", story: "Decides which attack to use", category: "Action/Combat", id: "17dcaa40dc7439a9d33e4cf54057e8a3")]
public partial class ChoseAttackSequence : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<EBaseEnemyAttacks> Attacks;

    private Inventory enemyAttacks;
    protected override Status OnStart()
    {
        enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {        
        EBaseEnemyAttacks attack = EBaseEnemyAttacks.Invalid;

        if (enemyAttacks != null)
        {
            int temp = UnityEngine.Random.Range(0, enemyAttacks.InventorySize);

            switch (temp)
            {
                case 0:
                    {
                        attack = EBaseEnemyAttacks.Attack1;
                        break;
                    }
                case 1:
                    {
                        attack = EBaseEnemyAttacks.Attack2;
                        break;
                    }
                case 2:
                    {
                        attack = EBaseEnemyAttacks.Special;
                        break;
                    }
                default:
                    {
                        attack = EBaseEnemyAttacks.Invalid;
                        break;
                    }
            }            
        }
        
        Attacks.Value = attack;

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

