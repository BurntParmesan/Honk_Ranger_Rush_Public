using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.PlayerSettings;
using Action = Unity.Behavior.Action;
// File Created: 26/01/16
// Author: Filipe Botelho
// Spawn Level Exit Billboard at Home Location
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BossDefeatedtAction", story: "When a Boss Gets Defeated", category: "Action/Combat", id: "35ae17f6b9e2dcd2662af58d47ad747b")]
public partial class BossDefeatedtAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> Home;

    [SerializeReference] public BlackboardVariable<GameObject> ExitBillboard;
    protected override Status OnStart()
    {

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //room exit
        Vector3 pos = new Vector3(Home.Value.x, Home.Value.y, Home.Value.z);
        SpawnExitLevel spawnExit = new SpawnExitLevel();
        spawnExit.ExitBillboard = ExitBillboard;
        spawnExit.SpawnExit(pos);
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
public class SpawnExitLevel : MonoBehaviour
{
    public GameObject ExitBillboard { get; set; }
    public void SpawnExit(Vector3 pos)
    {
        Instantiate(ExitBillboard, pos, Quaternion.AngleAxis(0, Vector3.up));
    }
}

