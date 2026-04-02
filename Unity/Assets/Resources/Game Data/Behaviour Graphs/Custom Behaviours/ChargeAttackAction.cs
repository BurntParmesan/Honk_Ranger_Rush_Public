// File created: 04/03/2026:
// Author: Felix Turgeon
// Launches the enemy in the direction of the player, attacking if it gets close
//
// Ver. 0.01: 09/03/2026: Felix Turgeon
// + added cooldown property
//
// Ver. 0.02: 13/03/2026: Felix Turgeon
// + added max distance
//
// Ver. 0.03: 18/03/2026: Felix Turgeon
// + Reworked and simplified to fix bugs with moose and bear
//
// Ver. 0.04: 21/03/2026: Felix Turgeon
// + Added speed scaling
//
// Ver 0.05: 23/03/2026: Felix Turgeon
// + Added check to see if objects still exist during execution
//
// Ver 0.06: 24/03/2026: Felix Turgeon
// + Removed some  calls to get component to improve performance
using System;
using System.Drawing;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.Image;
using Action = Unity.Behavior.Action;
using AudioEnums;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChargeAttack", story: "[Self] charges at [Player]", category: "Action/Combat", id: "3ecd761e8045c08b043c8742b29496b8")]
public partial class ChargeAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> BuildUpTime;
    [SerializeReference] public BlackboardVariable<float> MaxChargeDistance;
    [SerializeReference] public BlackboardVariable<float> MaxDuration;
    [SerializeReference] public BlackboardVariable<float> StoppingDist;
    [SerializeReference] public BlackboardVariable<EAudioEntity> audioEntity;

    float timer;
    float maxDistance;
    bool buildUpComplete;
    Collider agentCollider;
    Collider targetCollider;
    float StartSpeed = 0.0f;
    protected override Status OnStart()
    {
        if (Player.Value == null || Self.Value == null) return Status.Failure;

        agentCollider = Self.Value.GetComponentInChildren<BoxCollider>();
        targetCollider = Player.Value.GetComponentInChildren<BoxCollider>();
        //should be facing player when this starts
        Vector3 direction = Player.Value.gameObject.transform.position - Self.Value.gameObject.transform.position;
        direction.Normalize();
        //check to ensure path is clear,
        RaycastHit hit;
        maxDistance = MaxChargeDistance.Value;
        if (Physics.Raycast(Self.Value.gameObject.transform.position, direction, out hit, MaxChargeDistance.Value, LayerMask.GetMask("Obstruct")))
        {
            maxDistance = hit.distance - agentCollider.bounds.size.magnitude;
        }
        NavAgent.Value.enabled = true;
        NavAgent.Value.destination = Self.Value.gameObject.transform.position + (direction * maxDistance);
        StartSpeed = Speed / 2.0f;
        NavAgent.Value.speed = 0.0f;
        NavAgent.Value.acceleration = NavAgent.Value.acceleration * 3.0f;
        timer = BuildUpTime.Value;
        buildUpComplete = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(Player.Value == null || Self.Value == null) return Status.Failure;
        //pre charge buildup
        if (!buildUpComplete)
        {
            if ((timer -= Time.deltaTime) > 0.0f)
            {
                NavAgent.Value.speed = 0.0f;
                return Status.Running;
            }
            else
            {
                timer = MaxDuration;
                buildUpComplete = true;
            }
        }
        else
        {
            if ((timer -= Time.deltaTime) > 0.0f)
            {
                NavAgent.Value.speed = UnityEngine.Mathf.Lerp(Speed, StartSpeed, timer / MaxDuration);

                Vector3 agentPositionCorrected;
                Vector3 targetPositionCorrected;

                agentPositionCorrected = agentCollider.ClosestPoint(Player.Value.transform.position);
                targetPositionCorrected = targetCollider.ClosestPoint(Self.Value.transform.position);

                float distance = Vector3.Distance(agentPositionCorrected, NavAgent.Value.destination);
                float distanceToTarget = Vector3.Distance(agentPositionCorrected, targetPositionCorrected);
                if (distance <= StoppingDist || distanceToTarget <= StoppingDist)
                {
                    NavAgent.Value.destination = Self.Value.gameObject.transform.position;
                    NavAgent.Value.speed = 0.0f;
                    NavAgent.Value.acceleration = NavAgent.Value.acceleration / 3.0f;
                    return Status.Success;
                }
            }
            else
            {
                NavAgent.Value.destination = Self.Value.gameObject.transform.position;
                NavAgent.Value.speed = 0.0f;
                NavAgent.Value.acceleration = NavAgent.Value.acceleration / 3.0f;

                return Status.Success;

            }
        }

        //Audio
        //if (audioEntity != null)
        //{
        //    AudioLookupData audioData = AudioManager.AudioInstance.GetStepSoundPerBiome(audioEntity);
        //    AudioManager.AudioInstance.PlaySoundEffectRecursive(audioData, 0.3f);
        //}

        AudioManager.AudioInstance.PlayEntityFootstep(Self, audioEntity, 0.3f);
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

