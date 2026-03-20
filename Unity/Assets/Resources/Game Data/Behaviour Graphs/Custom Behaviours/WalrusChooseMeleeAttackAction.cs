using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WalrusChooseMeleeAttack", story: "[Self] Choose [TargetIsInfront] which melee attack [index]", category: "Action/Combat", id: "aa3f76e1454b2ca5ba97675e00c71acb")]
public partial class WalrusChooseMeleeAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> TargetIsInfront;
    [SerializeReference] public BlackboardVariable<int> Index;
    protected override Status OnStart()
    {
        Index.Value = TargetIsInfront ? 0 : 1;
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

