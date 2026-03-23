using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
// File Created: 26/01/16
// Author: Filipe Botelho
// Enable Exit level obj by Tag
//
// Ver 0.2: 06/02/2026: Felix Turgeon
// + Removed usings for build
//
// Ver 0.3: 11/03/2026: Felix Turgeon
// + added check to ensure billboard exists before modifying it
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BossDefeatedtAction", story: "Enable Exit Level Obj", category: "Action/Combat", id: "35ae17f6b9e2dcd2662af58d47ad747b")]
public partial class BossDefeatedtAction : Action
{
    protected override Status OnStart()
    {

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //room exit

        if (true)
        {
            var ResultScreen = GameObject.FindFirstObjectByType<ResultScreenUIController>();
            ResultScreen?.ShowDeathScreen(true);
            GameManager.Instance.StartDeathEffect();
            ProgressionManager.Instance.ResetProgression();
            return Status.Success;
        }

        GameObject exitBillboard = GameObject.FindGameObjectWithTag("ExitLevelObj");
        if (exitBillboard != null)
        {
            for (int i = 0; i < exitBillboard.transform.childCount; i++)
            {
                exitBillboard.transform.GetChild(i).gameObject.SetActive(true);
            }
            exitBillboard.GetComponent<BoxCollider>().enabled = true;
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

