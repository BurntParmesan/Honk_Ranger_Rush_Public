// File created: 04/03/2026:
// Author: Felix Turgeon
// strafes around the player between two specified distances
//
// Ver 0.01: 24/03/2026: Felix Turgeon
// + Removed some  calls to get component to improve performance
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
using Action = Unity.Behavior.Action;
using AudioEnums;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StrafeAroundPlayer", story: "Strafes around the [player] between [MinDistance] and [MaxDistance] away", category: "Action", id: "0e160a9194f281f1509fe58e4646e045")]
public partial class StrafeAroundPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> MinDistance;
    [SerializeReference] public BlackboardVariable<float> MaxDistance;
    [SerializeReference] public BlackboardVariable<float> StoppingDist;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> MinStepAngle;
    [SerializeReference] public BlackboardVariable<float> MaxStepAngle;
    [SerializeReference] public BlackboardVariable<float> MaxDuration;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;
    [SerializeReference] public BlackboardVariable<EAudioEntity> audioEntity;

    Collider agentCollider;
    float timer;
    protected override Status OnStart()
    {
        if (NavAgent.Value == null) return Status.Failure;

        agentCollider = Agent.Value.GetComponentInChildren<BoxCollider>();
        float selectedDist = UnityEngine.Random.Range(MinDistance, MaxDistance + 1);
        var direction = 1;
        if (UnityEngine.Random.Range(-1, 2) > 0)
        {
            direction = -1;
        }
        else
        {
            direction = 1;
        }

        if (NavAgent.Value.isActiveAndEnabled && NavAgent.Value.isOnNavMesh)
        {
            Vector3 point = Player.Value.gameObject.transform.position;
            //get vector between player and enemy
            Vector3 directiion = Agent.Value.gameObject.transform.position - point;
            directiion.Normalize();
            directiion *= selectedDist;
            float selectedAngle = UnityEngine.Random.Range(MinStepAngle, MaxStepAngle);
            Quaternion quat = Quaternion.AngleAxis(selectedAngle * direction, Vector3.up);
            directiion = quat * directiion;
            var targetPos = point + directiion;
            var dirBetweenMeAndTargetPos = Agent.Value.gameObject.transform.position - targetPos;
            RaycastHit hit;
            if (Physics.Raycast(Agent.Value.gameObject.transform.position, dirBetweenMeAndTargetPos, out hit, MaxDistance.Value, LayerMask.GetMask("Obstruct")))
            {
                //actualDist = hit.distance - agentCollider.bounds.size.magnitude;
                targetPos = hit.point;
            }
            NavAgent.Value.enabled = true;
            NavAgent.Value.destination = targetPos;
            Agent.Value.GetComponent<NavMeshAgent>().speed = Speed.Value / 2.0f;

        }
        timer = MaxDuration;
        return Status.Running;

    }

    protected override Status OnUpdate()
    {
        if((timer -= Time.deltaTime) <= 0.0f){
            NavAgent.Value.destination = Agent.Value.gameObject.transform.position;
            NavAgent.Value.speed = 0.0f;
            return Status.Success;
        }

        //looking at the player while we strafe
        Vector3 pos = Player.Value.transform.position;
        var targetPos = new Vector3(pos.x, 0, pos.z);
        Agent.Value.transform.LookAt(targetPos);

        Agent.Value.transform.eulerAngles = new Vector3(0, Agent.Value.transform.eulerAngles.y, 0);

        Vector3 agentPositionCorrected;

        agentPositionCorrected = agentCollider.ClosestPoint(Player.Value.transform.position);

        float distance = Vector3.Distance(agentPositionCorrected, NavAgent.Value.destination);
        if (distance <= StoppingDist)
        {
            NavAgent.Value.destination = Agent.Value.gameObject.transform.position;
            NavAgent.Value.speed = 0.0f;
            return Status.Success;
        }

        //Audio
        //if (audioEntity != null)
        //{
        //    AudioLookupData audioData = AudioManager.AudioInstance.GetStepSoundPerBiome(audioEntity);
        //    AudioManager.AudioInstance.PlaySoundEffectRecursive(audioData, 0.7f);
        //}
        AudioManager.AudioInstance.PlayEntityFootstep(Agent, audioEntity, 0.7f);

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

