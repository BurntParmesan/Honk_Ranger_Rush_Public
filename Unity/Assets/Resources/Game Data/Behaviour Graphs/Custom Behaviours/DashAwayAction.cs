// File created: 18/03/2026:
// Author: Thomas Rozon
// enemy dashes away from player
//
// Ver 0.01: 18/03/2026: Thomas Rozon
// + Creation of script

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DashAway", story: "[Self] dashes away from [player]", category: "Action/Combat", id: "dee8a38d6bd3b9af87774787d36a1d5b")]
public partial class DashAwayAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    Vector3 destination;
    NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        navAgent = Self.Value.GetComponent<NavMeshAgent>();
        Vector3 direction = Self.Value.transform.position - Player.Value.transform.position;

        NavMeshHit hit;
        navAgent.FindClosestEdge(out hit);
        float distanceFromEdge = Vector3.Distance(hit.position, Self.Value.transform.position);

        float strength = 3 - distanceFromEdge;
        strength = Mathf.Clamp(strength, 0.0f, 3.0f);

        Vector3 navNormal = hit.normal * strength;

        destination = Vector3.Normalize(direction);
        destination += navNormal;
        destination = Self.Value.transform.position + destination;

        direction =  Self.Value.transform.position - destination;
        direction.Normalize();
        destination = Self.Value.transform.position + direction;
        destination.y = Self.Value.transform.position.y;

        //Audio
        AudioManager.AudioInstance.PlaySoundEffect(new AudioEnums.AudioLookupData(AudioEnums.EAudioEntity.Player, AudioEnums.EAudioAction.Dash));

        Self.Value.GetComponent<Rigidbody>().AddExplosionForce(50000.0f, destination, 3.0f);

        return Status.Success;
    }
}

