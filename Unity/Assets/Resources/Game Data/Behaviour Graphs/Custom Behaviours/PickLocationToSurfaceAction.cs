using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PickLocationToSurface", story: "[Self] Pick [Location] from [List] and Resurface to Spit", category: "Action", id: "ad77d484d067ba092539fc3be1efd028")]
public partial class PickLocationToSurfaceAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> SpitPOS;
    [SerializeReference] public BlackboardVariable<List<Vector3>> LocationList;
    protected override Status OnStart()
    {
        //Self.Value.GetComponents<BehaviorGraphAgent>()[0].SetVariableValue("IsActivated", false);
        //Self.Value.GetComponents<BehaviorGraphAgent>()[0].SetVariableValue("State", EEnemyState.Inactive);
        //Self.Value.GetComponent<NavMeshAgent>().ResetPath();
        //Self.Value.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        SpitPOS.Value = LocationList.Value[UnityEngine.Random.Range(0, LocationList.Value.Count)];
        Self.Value.transform.position = SpitPOS.Value; //iceberg.GetComponent<HonkSplineAnim>().Container.transform.position;
        //Self.Value.transform.LookAt(new Vector3(0, 0, 0));
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

