using AudioEnums;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlaySound", story: "Plays a sound effect", category: "Action", id: "31839f3c5af055d9c80faeecd27aee73")]
public partial class PlaySoundAction : Action
{
    [SerializeReference] public BlackboardVariable<EAudioEntity> Entity;
    [SerializeReference] public BlackboardVariable<EAudioAction> Action;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        //Self.Value.GetComponent<HonkObject>().honkEntity.myDefinition.entityName;

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(Entity.Value, Action.Value));

        return Status.Success;
    }
}

