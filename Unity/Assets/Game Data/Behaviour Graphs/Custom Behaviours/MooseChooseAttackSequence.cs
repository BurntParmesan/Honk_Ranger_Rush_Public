using System;
using Unity.Behavior;
using UnityEngine;
using Composite = Unity.Behavior.Composite;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MooseChooseAttack", story: "Chooses the Mooses next Attack", category: "Flow", id: "4c471ada69c9784f7399311c725ed565")]
public partial class MooseChooseAttackSequence : Composite
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<EMooseAttacks> Attacks;

    private Inventory enemyAttacks;
    protected override Status OnStart()
    {
        enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        EMooseAttacks attack = EMooseAttacks.Invalid;

        if (enemyAttacks != null)
        {
            int temp = UnityEngine.Random.Range(0, enemyAttacks.InventorySize);

            switch (temp)
            {
                case 0:
                    {
                        attack = EMooseAttacks.Combo;
                        break;
                    }
                case 1:
                    {
                        attack = EMooseAttacks.Headbutt;
                        break;
                    }
                case 2:
                    {
                        attack = EMooseAttacks.Buck;
                        break;
                    }
                case 3:
                    {
                        attack = EMooseAttacks.Charge;
                        break;
                    }
                default:
                    {
                        attack = EMooseAttacks.Invalid;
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

