using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Experimental.AI;
using UnityEngine.AI;
using Unity.AI.Navigation;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase Target", story: "[Agent] chases [Target]", category: "Action/Navigation", id: "b3b851a6d94f1928269fa342a0caa313")]
public partial class ChaseTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    //private NavMeshWorld navMesh;
    private NavMeshAgent navAgent;

    protected override Status OnStart()
    {
        navAgent = Agent.Value.GetComponent<NavMeshAgent>();
        navAgent.destination = Target.Value.transform.position;
        //Vector3 pos = Agent.Value.transform.position;
        //bool bingus = navAgent.Warp(new Vector3(pos.x, 0, pos.z));
        //Debug.Log(bingus);
        //navAgent.baseOffset = Agent.Value.GetComponent<BoxCollider>().size.z;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        NavMeshSurface surface = navAgent.GetComponent<NavMeshSurface>();
        if (surface == null)
        {
            Debug.Log("Surface not found");
            return Status.Running;
        }

        surface.tag = Agent.Value.tag;

        if(!navAgent.isOnNavMesh)
        {
            Vector3 pos = Agent.Value.transform.position;
            bool bingus = navAgent.Warp(new Vector3(pos.x, pos.y + 1, pos.z));
            Debug.Log("Agent not on surface");
        }

        navAgent.destination = Target.Value.transform.position;

        if (navAgent.remainingDistance ==0)
        {
            navAgent.isStopped = true;
            return Status.Success;
        }

        else
        {
            return Status.Running;
        }
    }

    protected override void OnEnd()
    {
    }
}

