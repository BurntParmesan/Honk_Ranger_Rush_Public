using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;
using Action = Unity.Behavior.Action;
//No header!!
// Ver 0.1: 29/11/2025: Felix Turgeon
// + Replaced calls to nonexistent playerInstanceProperties
//

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayerBasicAttack", story: "[Self] will use their primary weapon.", category: "Action", id: "7c4ea9cbff27dba13dcf1b721d623716")]
public partial class PlayerBasicAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {

        Self.Value.GetComponent<PlayerObject>().OnSlotA(new InputAction.CallbackContext());

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

