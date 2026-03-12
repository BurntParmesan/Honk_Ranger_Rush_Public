using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RallyCall", story: "Calls [Reinforcement]", category: "Action/Combat", id: "4a769ca6ce35e4ae29fb6409252d4962")]
public partial class RallyCallAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<EnemyDefinition> Reinforcement;

    protected override Status OnStart()
    {
        EnemyManager.Instance.SpawnEnemy(Reinforcement.Value, Self.Value.transform.position);

        return Status.Success;
    }

}

