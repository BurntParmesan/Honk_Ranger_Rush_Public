using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "TriggerVictoryScreen", story: "Triggers the victory screen", category: "Action", id: "1fa17fa06b9c0a1b988df1f2778e7e78")]
public partial class TriggerVictoryScreenAction : Action
{

    protected override Status OnStart()
    {
        var ResultScreen = GameObject.FindFirstObjectByType<ResultScreenUIController>();
        ResultScreen?.ShowDeathScreen(true);
        GameManager.Instance.PauseGame();
        return Status.Success;
    }
}

