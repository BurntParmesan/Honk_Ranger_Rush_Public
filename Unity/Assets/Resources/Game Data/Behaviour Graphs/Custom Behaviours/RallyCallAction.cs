// File created: 11/03/2026:
// Author: Thomas Rozon
// Action to call goose drones
//
// Ver 0.01: 11/03/2026: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 13/03/2026: Thomas Rozon
// + Added NumDrones
//
// Ver 0.03: 30/03/2026: Thomas Rozon
// + Made the drones spawn symmetrically

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RallyCall", story: "Calls Drones", category: "Action/Combat", id: "4a769ca6ce35e4ae29fb6409252d4962")]
public partial class RallyCallAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<EnemyDefinition> Reinforcement;
    [SerializeReference] public BlackboardVariable<int> NumDrones;
    [SerializeReference] public BlackboardVariable<float> Cooldown;

    protected override Status OnStart()
    {
        float offset = 360 / NumDrones.Value;
        float rand = UnityEngine.Random.Range(0, offset);

        for (int i = 0; i < NumDrones.Value; i++)
        {
            int foo =0;
            if (Target == null)
                foo++;

            float additiveOffset = offset * i + rand;

            Vector3 spawnLocation = Target.Value.transform.position;
            
            Vector3 direction = new Vector3(Mathf.Sin(additiveOffset * Mathf.Deg2Rad), 0, Mathf.Cos(additiveOffset * Mathf.Deg2Rad));

            spawnLocation += direction * 10.0f;
            spawnLocation.y = spawnLocation.y + 1.5f;

            EnemyObject drone = EnemyManager.Instance.SpawnEnemy(Reinforcement.Value, spawnLocation).GetComponent<EnemyObject>();
            drone.transform.LookAt(Target.Value.transform.position);
            drone.GetComponent<GooseDrone>().target = Target.Value.transform.position;
        }

        Cooldown.Value = 2.0f;

        return Status.Success;
    }
}

