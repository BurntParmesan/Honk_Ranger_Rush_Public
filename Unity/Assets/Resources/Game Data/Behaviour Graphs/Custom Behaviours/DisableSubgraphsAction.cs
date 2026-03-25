using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Disable Subgraphs", story: "Disables all subgraphs", category: "Action", id: "e387838b787c78f8040a4bf9450eeb09")]
public partial class DisableSubgraphsAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {

        BehaviorGraphAgent[] Graphs = GameObject.GetComponents<BehaviorGraphAgent>();

        foreach (BehaviorGraphAgent graph in Graphs)
        {
            //not sure how else to do this sorry
            if (graph.Graph.name.StartsWith("SG_"))
            {
                graph.enabled = false;
            }
        }
        return Status.Success;
    }
}

