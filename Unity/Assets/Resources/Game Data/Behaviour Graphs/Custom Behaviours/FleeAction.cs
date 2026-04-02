using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using AudioEnums;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Flee", story: "Flees from [player]", category: "Action/Navigation", id: "48e18bbb3b9c7ae65768d0ee65539d84")]
public partial class FleeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;
    [SerializeReference] public BlackboardVariable<EAudioEntity> audioEntity;

    Vector3 destination;
    protected override Status OnStart()
    {
        RunAway();
        return Status.Success;
    }

    void RunAway()
    {
        if (NavAgent.Value.enabled == false)
        {
            NavAgent.Value.enabled = true;
        }

        if (NavAgent.Value.isOnNavMesh)
        {
            Vector3 direction = Self.Value.transform.position - Player.Value.transform.position;

            NavMeshHit hit;
            NavAgent.Value.FindClosestEdge(out hit);
            float distanceFromEdge = Vector3.Distance(hit.position, Self.Value.transform.position);

            float strength = 3 - distanceFromEdge;
            strength = Mathf.Clamp(strength, 0.0f, 3.0f);

            Vector3 navNormal = hit.normal * strength;

            destination = Vector3.Normalize(direction);
            destination += navNormal;
            destination = Self.Value.transform.position + destination * 2;

            NavAgent.Value.SetDestination(destination);

            //Audio
            //if (audioEntity != null)
            //{
            //    AudioLookupData audioData = AudioManager.AudioInstance.GetStepSoundPerBiome(audioEntity);
            //    AudioManager.AudioInstance.PlaySoundEffectRecursive(audioData, 0.3f);
            //}

            AudioManager.AudioInstance.PlayEntityFootstep(Self, audioEntity, 0.3f);
        }
    }
}

