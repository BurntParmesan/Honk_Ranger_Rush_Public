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

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self.Value.GetComponent<EnemyObject>().cleansedVariant.transform.localScale.x > 0)
        {
            Vector3 scale = Self.Value.GetComponent<EnemyObject>().cleansedVariant.transform.localScale;
            scale -= new Vector3(Time.deltaTime, Time.deltaTime, Time.deltaTime);

            if (scale.x < Self.Value.GetComponent<EnemyObject>().cleansedVariant.transform.localScale.x)
            {

                Self.Value.GetComponent<EnemyObject>().cleansedVariant.transform.localScale = scale;
            }
            else
            {
                Self.Value.GetComponent<EnemyObject>().cleansedVariant.transform.localScale = Vector3.zero;
                
            }

            return Status.Running;
        }

        return Status.Success;
    }
}

