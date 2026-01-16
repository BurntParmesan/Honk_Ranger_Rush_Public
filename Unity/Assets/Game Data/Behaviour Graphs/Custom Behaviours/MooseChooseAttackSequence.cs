using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MooseChooseAttack", story: "Chooses the Mooses next Attack", category: "Action/Combat", id: "4c471ada69c9784f7399311c725ed565")]
public partial class MooseChooseAttackSequence : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> Index;

    private Inventory enemyAttacks;
    protected override Status OnStart()
    {
        enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (enemyAttacks != null)
        {
            int temp = UnityEngine.Random.Range(0, enemyAttacks.InventorySize);

            Index.Value = temp;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

