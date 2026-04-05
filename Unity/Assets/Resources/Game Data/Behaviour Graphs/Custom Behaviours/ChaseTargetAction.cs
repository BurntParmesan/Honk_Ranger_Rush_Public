using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Experimental.AI;
using UnityEngine.AI;
using Unity.AI.Navigation;
using AudioEnums;

// File created: 25/09/2025:
// Author: Thomas Rozon
// This script handles the execution of the ChaseTarget action.
// The agent will chase the target following a path given by a
// NavMeshAgent.
//
// Ver 0.01: 25/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 02/10/2025: Thomas Rozon
// + Modified script to stop chasing target once it leaves the
//   chasing range
//
// Ver 0.03: 06/10/2025: Thomas Rozon
// + Checks is player is null before
//
// Ver 0.04: 14/10/2025: Thomas Rozon
// + No longer sets isStopped to false in OnStart. This is now
//   done in a different action
//
// Ver 0.05: 24/03/2026: Felix Turgeon
// + Removed some  calls to get component to improve performance

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase Target", story: "[Agent] chases [Target]", category: "Action/Navigation", id: "b3b851a6d94f1928269fa342a0caa313")]
public partial class ChaseTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<EAudioEntity> audioEntity;


    protected override Status OnStart()
    {
        NavAgent.Value.speed = speed;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(Target.Value == null)
        {
            NavAgent.Value.isStopped = true;
            return Status.Failure;
        }

        NavAgent.Value.destination = Target.Value.transform.position;

        //Audio
        //if (audioEntity != null)
        //{
        //    AudioLookupData audioData = AudioManager.AudioInstance.GetStepSoundPerBiome(audioEntity);
        //    AudioManager.AudioInstance.PlaySoundEffectRecursive(audioData, 0.4f);
        //}
        AudioManager.AudioInstance.PlayEntityFootstep(Agent, audioEntity, 0.4f);

        return Status.Success;
    }
}

