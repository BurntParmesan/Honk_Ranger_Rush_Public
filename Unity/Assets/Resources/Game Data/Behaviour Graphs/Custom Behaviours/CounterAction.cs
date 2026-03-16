using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Counter", story: "increment or decrement [bool] [Count]", category: "Action/Blackboard", id: "b94448653a65de68f43079025842c608")]
public partial class CounterAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> Bool;
    [SerializeReference] public BlackboardVariable<int> Count;

    protected override Status OnStart()
    {
        Count.Value = Bool.Value ? Count.Value + 1 : Count.Value - 1;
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

