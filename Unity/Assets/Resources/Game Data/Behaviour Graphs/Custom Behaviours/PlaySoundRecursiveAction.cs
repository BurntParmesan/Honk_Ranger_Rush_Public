using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using AudioEnums;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlaySoundRecursive", story: "Plays sound effect recursively", category: "Action", id: "6eaef85f2efba18838c837489edb0032")]
public partial class PlaySoundRecursiveAction : Action
{
    [SerializeReference] public BlackboardVariable<EAudioEntity> Entity;
    [SerializeReference] public BlackboardVariable<EAudioAction> Action;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> detectFootstepBiome;
    [SerializeReference] public BlackboardVariable<float> interval;

    /* Plays the sound
     * -Using detectFootstepBiome will force a footstep sound matched to the biome
     */
    protected override Status OnStart()
    {
        AudioLookupData audioData;

        if (detectFootstepBiome)
        {
            audioData = AudioManager.AudioInstance.GetStepSoundPerBiome(EAudioEntity.Bear);
        }
        else
        {
            audioData = new AudioLookupData(Entity.Value, Action.Value);
        }

        AudioManager.AudioInstance.PlaySoundEffectRecursive(audioData, interval);
        return Status.Success;
    }
}

