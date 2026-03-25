using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Disapear", story: "Enemy Disapears", category: "Action/GameObject", id: "49a8427906b8a3974cdf54745da1e7fb")]
public partial class DisapearAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (EnemyObj.Value.cleansedVariant.transform.localScale.x > 0)
        {
            Vector3 scale = EnemyObj.Value.cleansedVariant.transform.localScale;
            scale -= new Vector3(Time.deltaTime, Time.deltaTime, Time.deltaTime);

            if (scale.x < EnemyObj.Value.cleansedVariant.transform.localScale.x)
            {
                EnemyObj.Value.cleansedVariant.transform.localScale = scale;
            }
            else
            {
                EnemyObj.Value.cleansedVariant.transform.localScale = Vector3.zero;                
            }

            return Status.Running;
        }

        return Status.Success;
    }
}

