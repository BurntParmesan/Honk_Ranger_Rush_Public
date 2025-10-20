using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

// File created: 09/10/2025:
// Author: Thomas Rozon
// This script updates the blackboardwith the values stored in the enemyInstance
//
// Ver 0.01: 09/10/2025: Thomas Rozon
// + Creation and implementation of script


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateEnemy", story: "Updates [Agent]", category: "Action", id: "156179d590ca62bb799db7890938b520")]
public partial class UpdateEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> AggressionMeter;
    [SerializeReference] public BlackboardVariable<int> Health;
    [SerializeReference] public BlackboardVariable<Vector3> HomeLocation;

    protected override Status OnStart()
    {
        AggressionMeter.Value = Agent.Value.GetComponent<EnemyInstance>().AggressionMeter;
        Health.Value = Agent.Value.GetComponent<EnemyInstance>().GetHealth();
        HomeLocation.Value = Agent.Value.GetComponent<EnemyInstance>().HomeLocation;

        return Status.Success;
    }
}

