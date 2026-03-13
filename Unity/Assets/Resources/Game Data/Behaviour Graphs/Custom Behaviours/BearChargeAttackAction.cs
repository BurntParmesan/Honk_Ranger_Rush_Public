// File created: 04/03/2026:
// Author: Felix Turgeon
// Launches the enemy in the direction of the player, attacking if it gets close
//
// Ver. 0.01: 09/03/2026: Felix Turgeon
// + added cooldown property
//
// Ver. 0.02: 13/03/2026: Felix Turgeon
// + added max distance
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using System.Linq;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BearChargeAttack", story: "charges at the player, stunning them", category: "Action/Combat", id: "c9067446e3e53b5c2da1e80c6fd03bfd")]
public partial class BearChargeAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    [SerializeReference] public BlackboardVariable<float> Cooldown;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> Duration;
    [SerializeReference] public BlackboardVariable<float> ChargeStopMinDist;
    [SerializeReference] public BlackboardVariable<float> ChargeStopMaxDist;
    [SerializeReference] public BlackboardVariable<bool> ChargeActive;
    [SerializeReference] public BlackboardVariable<WeaponDefinition> ChargeAttackDef;
    NavMeshAgent navAgent;
    float countdown;
    Vector3 direction;
    Vector3 point;
    protected override Status OnStart()
    {
        if (Agent.Value == null || Player.Value == null) return Status.Failure;
        ChargeActive.Value = true;
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
        if(navAgent == null) return Status.Failure;
        countdown = Duration.Value;
        direction = Player.Value.gameObject.transform.position - Agent.Value.gameObject.transform.position;
        point = Player.Value.gameObject.transform.position;
        direction.Normalize();
        direction *= Speed.Value *3;


        navAgent.destination = Agent.Value.gameObject.transform.position + direction;
        Agent.Value.GetComponent<NavMeshAgent>().speed = Speed.Value* 10.0f;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(Agent.Value == null || Player.Value == null) return Status.Failure;
        countdown -= Time.deltaTime;
        if(countdown<= 0.0f)
        {
            Agent.Value.GetComponent<NavMeshAgent>().speed = 0;

            return Status.Success;
        }

        if(Vector3.Distance(Agent.Value.gameObject.transform.position,Player.Value.gameObject.transform.position) <= ChargeStopMinDist)
        {
            //close enough to player
            Debug.Log("Enemy was " + Vector3.Distance(Agent.Value.gameObject.transform.position, Player.Value.gameObject.transform.position) + " away from player when it stopped");
            Agent.Value.GetComponent<NavMeshAgent>().speed = 0;
            navAgent.destination = Agent.Value.gameObject.transform.position;
            Inventory enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
            var attack = enemyAttacks.Contents.Where(x=> x.StoredItem().Definition == ChargeAttackDef).FirstOrDefault();
            Debug.Log(attack);
            attack.StoredItem().Use();
            Cooldown.Value = (attack.StoredItem().myDefinition as WeaponDefinition).weaponCooldownTime;
            return Status.Success;
        }else if((countdown / Duration) >0.5f && Vector3.Distance(Agent.Value.gameObject.transform.position, Player.Value.gameObject.transform.position) >= ChargeStopMaxDist)
        {
            //too far from player
            Debug.Log("Enemy was " + Vector3.Distance(Agent.Value.gameObject.transform.position, Player.Value.gameObject.transform.position) + " away from player when it stopped");
            Agent.Value.GetComponent<NavMeshAgent>().speed = 0;
            navAgent.destination = Agent.Value.gameObject.transform.position;
            Inventory enemyAttacks = Agent.Value.GetComponent<EnemyObject>().honkEntity.inventory;
            var attack = enemyAttacks.Contents.Where(x => x.StoredItem().Definition == ChargeAttackDef).FirstOrDefault();
            Debug.Log(attack);
            attack.StoredItem().Use();
            Cooldown.Value = (attack.StoredItem().myDefinition as WeaponDefinition).weaponCooldownTime;
            return Status.Success;
        }

            Agent.Value.GetComponent<NavMeshAgent>().speed = Mathf.Lerp(Speed.Value * 10.0f, 0, countdown / Duration);
            Debug.DrawRay(point,direction, Color.green, 5.0f);
            Debug.DrawRay(navAgent.destination , Vector3.up, Color.red, 5.0f);

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

