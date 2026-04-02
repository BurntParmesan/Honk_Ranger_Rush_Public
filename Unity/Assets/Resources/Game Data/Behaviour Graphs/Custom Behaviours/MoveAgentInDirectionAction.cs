using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using AudioEnums;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveAgentInDirection", story: "Move Agent: [Agent] in Direction: [Direction]", category: "Action/Transform", id: "a8f82282affa4427bc914ed357e6d32b")]
public partial class MoveAgentInDirectionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Direction;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> Duration;
    [SerializeReference] public BlackboardVariable<EAudioEntity> audioEntity;
    Vector3 movementAmount = new Vector3();
    float time=0f;
    Rigidbody rigidbody;
    protected override Status OnStart()
    {
        if (Agent.Value.TryGetComponent<Rigidbody>(out rigidbody))
        {
            rigidbody.isKinematic = true;
        }
        time = Duration.Value;
        movementAmount = Direction.Value * Speed * Time.deltaTime;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        time -= Time.deltaTime;
        if(rigidbody!=null)
            rigidbody.MovePosition(rigidbody.position + movementAmount);

        //Audio
        //if (audioEntity != null)
        //{
        //    AudioLookupData audioData = AudioManager.AudioInstance.GetStepSoundPerBiome(audioEntity);
        //    AudioManager.AudioInstance.PlaySoundEffectRecursive(audioData, 0.5f);
        //}
        AudioManager.AudioInstance.PlayEntityFootstep(Agent, audioEntity, 0.3f);

        if (time <= 0f)
        {
            if (Agent.Value.TryGetComponent<Rigidbody>(out rigidbody))
            {
                rigidbody.isKinematic = false;
            }
            return Status.Success;
        }
        else
            return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

