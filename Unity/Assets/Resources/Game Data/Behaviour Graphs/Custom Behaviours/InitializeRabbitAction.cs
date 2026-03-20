using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEditor.ShaderGraph.Internal;
// File Created: 15/03/2026
// Author: Samuel Hogan
// Initializes self, rabbit specific
//
// 18/03/2026
// HOGANADDAHEADERCOMMENT
// 20/03/2026
// HOGANADDAHEADERCOMMENT

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "InitializeRabbit", story: "Initializes the [Self] Rabbit.", category: "Action", id: "c242df7a5618a84774b731f39935e7b5")]
public partial class InitializeRabbitAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> isInit;
    [SerializeReference] public BlackboardVariable<RabbitGroup> rabbitGroup;
    [SerializeReference] public BlackboardVariable<ERabbitGroupState> RabbitGroupState;
    [SerializeReference] public BlackboardVariable<float> AngleOffPlayer;
    [SerializeReference] public BlackboardVariable<int> PositionOffPlayerIndex;
    [SerializeReference] public BlackboardVariable<bool> ClockwisePerimeter;
    [SerializeReference] public BlackboardVariable<float> TotalPerimeterAngle;
    [SerializeReference] public BlackboardVariable<Vector3> PositionOffPlayer;
    [SerializeReference] public BlackboardVariable<float> PerimeterRadius;

    protected override Status OnStart()
    {
        if (    isInit                  != null
            &&  rabbitGroup             != null
            &&  RabbitGroupState        != null
            &&  PositionOffPlayerIndex  != null
            &&  ClockwisePerimeter      != null
            &&  TotalPerimeterAngle     != null
            &&  PositionOffPlayer       != null
            &&  PerimeterRadius         != null)
        {
            RabbitGroup group = Self.Value.gameObject.GetComponent<GroupBehaviour>().homeGroup;

            if(group != null )
            {
                rabbitGroup.Value = group;

                RabbitGroupState.Value = ERabbitGroupState.Waiting;

                ClockwisePerimeter.Value = group.clockwisePerimeter;

                isInit.Value = true;

                if(Self.Value.GetComponent<GroupBehaviour>() != null )
                {
                    PositionOffPlayerIndex.Value = Self.Value.GetComponent<GroupBehaviour>().myIndex;

                    // determine perimeter location based off index and number of total rabbits

                    float angleStep = TotalPerimeterAngle.Value / (group.rabbits.Count - 1);

                    AngleOffPlayer.Value = angleStep * PositionOffPlayerIndex.Value;

                    if(ClockwisePerimeter.Value)
                    {
                        AngleOffPlayer.Value *= -1;
                    }

                    float angleOffPlayerRAD = AngleOffPlayer.Value * Mathf.Deg2Rad;

                    PositionOffPlayer.Value = new Vector3(MathF.Sin(AngleOffPlayer.Value) * PerimeterRadius.Value, 0, MathF.Cos(AngleOffPlayer.Value) * PerimeterRadius.Value);

                    return Status.Success;
                }
            }
        }
        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

