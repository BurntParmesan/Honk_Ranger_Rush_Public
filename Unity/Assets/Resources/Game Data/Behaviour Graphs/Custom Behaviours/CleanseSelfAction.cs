// File created: 05/11/2025:
// Author: Thomas Rozon
// This script will swap which mesh is active to appear as cleansed 
//
// Ver 0.01: 05/11/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 21/03/2026: Felix Turgeon
// + Updated to include all renderers on the model when hiding original creature
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.VFX;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CleanseSelf", story: "Cleanses [Self]", category: "Action/Combat", id: "67f03fc81b77bf4a90070879963054bd")]
public partial class CleanseSelfAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> CleanseSelf;
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        EnemyObject self = Self.Value.GetComponent<EnemyObject>();

        if (self.cleansedVariant)
        {
            if (self.TryGetComponent<VisualEffect>(out VisualEffect visualEffect))
            {
                if (visualEffect.visualEffectAsset.name.Contains("VFX_CreatureCleansing"))
                {
                    foreach(var renderer in self.GetComponentsInChildren<Renderer>())
                    {
                        renderer.enabled = false;
                    }
                    if(CleanseSelf!=null)
                        CleanseSelf.Value = self.cleansedVariant;
                    self.cleansedVariant.GetComponentInChildren<SkinnedMeshRenderer>().enabled = true;
                    visualEffect.SendEvent("OnStart");
                    self.GetComponent<BoxCollider>().enabled = false;
                    self.GetComponent<Rigidbody>().isKinematic = true;
                    self.GetComponentInChildren<EnemyBroadcaster>().enabled = false;
                    return Status.Success;
                }
            }
        }

        return Status.Running;
    }
}

