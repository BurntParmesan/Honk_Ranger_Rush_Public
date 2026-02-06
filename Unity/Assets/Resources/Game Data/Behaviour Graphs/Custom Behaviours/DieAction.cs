using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Die", story: "I died", category: "Action", id: "4db3b02d9d5851a0686b7dfbf0183009")]
public partial class DieAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> self;

    protected override Status OnStart()
    {
        self.Value.gameObject.GetComponent<EnemyObject>().honkEntity.Die();
        return Status.Running;
    }
}

