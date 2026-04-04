using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using InstanceTools;
using System.Collections.Generic;
// File created: 05/10/2025
// Author: Thomas Rozon
// This script will initialize the player.
//
// Ver 0.01: 027/11/2025: Felix Turgeon
// + added ShouldAutoAttack and ShouldAutoAim properties
//
// Ver 0.02: 29/11/2025: Felix Turgeon
// + Moved accessibility settings to game settings
//
// Ver. 0.1.2: 30/03/2026: Samuel Hogan
// + Now initizalizes autoAimIsOn in playerObject
//

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitPlayer", story: "Initializes [Self]", category: "Action", id: "eb0e597cf6fc3dd2430c7c064f6b5d87")]
public partial class InitPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> ShouldAutoAttack;
    [SerializeReference] public BlackboardVariable<bool> ShouldAutoAim;

    protected override Status OnStart()
    {
        PlayerObject self = Self.Value.GetComponent<PlayerObject>();
        ShouldAutoAttack.Value = (bool)GameManager.Instance.gameSettings.AutoAttack;
        ShouldAutoAim.Value = (bool) GameManager.Instance.gameSettings.AutoAim;
        self.autoAimIsOn = ShouldAutoAim.Value;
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

