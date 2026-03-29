using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
//
// Ver. 0.1.2: 03/17/2026: Samuel Hogan
// + Added check for in case a RabbitGroup calls this action

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Die", story: "I died", category: "Action", id: "4db3b02d9d5851a0686b7dfbf0183009")]
public partial class DieAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> self;

    protected override Status OnStart()
    {
        HonkEntity selfHE = self.Value.gameObject.GetComponent<EnemyObject>().honkEntity;
        if(selfHE != null)
        {
            self.Value.gameObject.GetComponent<EnemyObject>().honkEntity.Die();
        }
        else
        {
            RabbitGroup rabbitGroup = self.Value.gameObject.GetComponent<RabbitGroup>();
            if(rabbitGroup)
            {
                //rabbitGroup.honkEntity.Die();
                GameObject.Destroy(self.Value.gameObject);
            }
        }
        return Status.Success;
    }
}

