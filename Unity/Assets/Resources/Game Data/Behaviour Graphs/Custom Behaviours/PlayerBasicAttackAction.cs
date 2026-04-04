using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;
using Action = Unity.Behavior.Action;
// File created: 05/10/2026
// Author: Samuel Hogan / Thomas Rozon
// This script calls the player to use their attack
//
// Ver 0.1: 29/11/2025: Felix Turgeon
// + Replaced calls to nonexistent playerInstanceProperties
//
// Ver. 0.1.2: 30/03/2026: Samuel Hogan
// + Added safety checks
// + Gets player to face the position of the target when using attack.
//
// Ver. 0.1.3: 02/04/2026: Samuel Hogan
// + Attacks correctly if there is no target in case auto aim is off and auto attack is on

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayerBasicAttack", story: "[Self] will use their primary weapon.", category: "Action", id: "7c4ea9cbff27dba13dcf1b721d623716")]
public partial class PlayerBasicAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        if(     Self    != null
            &&  Target  != null)
        {
            if(Target.Value == null)
            {
                Self.Value.GetComponent<PlayerObject>().OnSlotA(new InputAction.CallbackContext(), true);
            }
            else
            {
                Self.Value.GetComponent<PlayerObject>().OnSlotA(new InputAction.CallbackContext(), true, Target.Value.transform.position - Self.Value.transform.position);
            }
            return Status.Success;
        }
        return Status.Failure;
    }
}

