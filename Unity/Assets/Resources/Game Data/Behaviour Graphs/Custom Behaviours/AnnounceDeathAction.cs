using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AnnounceDeath", story: "Tell the world I died", category: "Action", id: "3fb8db23480a35a6c3bed0a871b5957d")]
public partial class AnnounceDeathAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        if (Self.Value.TryGetComponent<EnemyObject>(out EnemyObject eo))
        {
            GameManager gameManager = GameObject.FindFirstObjectByType<GameManager>();
            gameManager.HonkEventManager.enemyKilledEvent.Invoke(HonkEventType.EnemyEvent, eo.honkEntity.myDefinition.entityName, eo.honkEntity, eo.honkEntity);
        }
        return Status.Success;
    }

}

