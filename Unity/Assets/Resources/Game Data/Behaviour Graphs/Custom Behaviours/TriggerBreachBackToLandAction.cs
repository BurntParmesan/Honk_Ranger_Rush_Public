using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "TriggerBreachBackToLand", story: "[Self] Trigger Breach Back To Land", category: "Action/Animation", id: "2facbf9c69f1d32da57f09c9142581cb")]
public partial class TriggerBreachBackToLandAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    GameObject iceberg;
    protected override Status OnStart()
    {
        iceberg = Self.Value.transform.parent.gameObject;
        if (iceberg != null)
        {
            iceberg.GetComponent<IcebergHandler>().TriggerBreachBackToLand();
        }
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

