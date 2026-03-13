using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RallyCall", story: "Calls [Reinforcement]", category: "Action/Combat", id: "4a769ca6ce35e4ae29fb6409252d4962")]
public partial class RallyCallAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<EnemyDefinition> Reinforcement;

    protected override Status OnStart()
    {
        //Vector3 spawnLocation = Target.Value.transform.position;
        //float rand = UnityEngine.Random.Range(-314, 314) / 100.0f;
        //Vector3 direction = new Vector3(Mathf.Sin(rand), 0, Mathf.Cos(rand));        

        //spawnLocation += direction * 10.0f;
        //spawnLocation.y = spawnLocation.y + 3.0f;

        //EnemyObject bingus = EnemyManager.Instance.SpawnEnemy(Reinforcement.Value, spawnLocation).GetComponent<EnemyObject>();
        //bingus.transform.LookAt(Target.Value.transform.position);
        //bingus.GetComponent<GooseDrone>().target = Target.Value.transform.position;

        for (int i = 0; i < 3; i++)
        {
            Vector3 spawnLocation = Target.Value.transform.position;
            float rand = UnityEngine.Random.Range(-314, 314) / 100.0f;
            Vector3 direction = new Vector3(Mathf.Sin(rand), 0, Mathf.Cos(rand));

            spawnLocation += direction * 10.0f;
            spawnLocation.y = spawnLocation.y + 1.5f;

            EnemyObject bingus = EnemyManager.Instance.SpawnEnemy(Reinforcement.Value, spawnLocation).GetComponent<EnemyObject>();
            bingus.transform.LookAt(Target.Value.transform.position);
            bingus.GetComponent<GooseDrone>().target = Target.Value.transform.position;
        }

        return Status.Success;
    }
}

