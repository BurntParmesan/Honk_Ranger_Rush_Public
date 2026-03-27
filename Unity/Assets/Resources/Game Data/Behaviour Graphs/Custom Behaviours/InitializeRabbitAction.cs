using InstanceTools;
using PrimordialInterfaces;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
// File Created: 15/03/2026
// Author: Samuel Hogan
// Initializes self, rabbit specific
//
// Ver. 0.1.2: 18/03/2026: Samuel Hogan
// + Added more values to be initialized
//
// Ver. 0.1.3: 20/03/2026: Samuel Hogan
// + Angle off player now properly uses Radians, degrees are used in menu for ease of visualization
//
// Ver. 0.1.4: 23/03/2026: Samuel Hogan
// + Added hands to the list of items that are initialized
// + Added error log message in case variables aren't set
//
// Ver. 0.1.5: 25/03/2026: Samuel Hogan
// + Added randomized offset for rabbits to surround player
//
// Ver. 0.1.6: 26/03/2026: Samuel Hogan
// + Added NavAgent and EnemyObj to values being initialized.
//
// Ver. 0.1.7: 27/03/2026: Samuel Hogan
// + Added MeleeAttackDefinition and MeleeAttackRange to values that are initialized.
//
// Ver. 0.1.8: 27/03/2026: Samuel Hogan
// + Added option to set angle between each rabbit in place of the total angle between all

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
    [SerializeReference] public BlackboardVariable<List<GameObject>> Hands;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavAgent;
    [SerializeReference] public BlackboardVariable<EnemyObject> EnemyObj;
    [SerializeReference] public BlackboardVariable<WeaponDefinition> MeleeAttackDefinition;
    [SerializeReference] public BlackboardVariable<float> MeleeAttackRange;
    [SerializeReference] public BlackboardVariable<bool> DoAngleBetweenRabbits;
    [SerializeReference] public BlackboardVariable<float> AngleBetweenRabbitsDEG;

    protected override Status OnStart()
    {
        if (    isInit                  != null
            &&  rabbitGroup             != null
            &&  RabbitGroupState        != null
            &&  AngleOffPlayer          != null
            &&  PositionOffPlayerIndex  != null
            &&  ClockwisePerimeter      != null
            &&  TotalPerimeterAngle     != null
            &&  PositionOffPlayer       != null
            &&  PerimeterRadius         != null
            &&  Hands                   != null
            &&  NavAgent                != null
            &&  EnemyObj                != null
            &&  MeleeAttackDefinition   != null
            &&  MeleeAttackRange        != null
            &&  DoAngleBetweenRabbits   != null
            &&  AngleBetweenRabbitsDEG  != null)
        {
            RabbitGroup group = Self.Value.gameObject.GetComponent<GroupBehaviour>().homeGroup;

            if(group != null )
            {
                rabbitGroup.Value = group;

                RabbitGroupState.Value = ERabbitGroupState.Waiting;

                ClockwisePerimeter.Value = group.clockwisePerimeter;

                isInit.Value = true;

                NavAgent.Value = Self.Value.GetComponent<NavMeshAgent>();

                EnemyObj.Value = Self.Value.GetComponent<EnemyObject>();

                MeleeAttackRange.Value = MeleeAttackDefinition.Value.weaponRange.z;

                if (Self.Value.GetComponent<GroupBehaviour>() != null )
                {
                    PositionOffPlayerIndex.Value = Self.Value.GetComponent<GroupBehaviour>().myIndex;

                    // determine perimeter location based off index and number of total rabbits

                    float angleStep = 0;
                    if(group.rabbits.Count != 1)
                    {
                        if(DoAngleBetweenRabbits.Value == false)
                        {
                            angleStep = TotalPerimeterAngle.Value / (group.rabbits.Count - 1);
                        }
                        else
                        {
                            angleStep = AngleBetweenRabbitsDEG.Value;
                        }
                    }

                    float AngleOffPlayerDEG = angleStep * PositionOffPlayerIndex.Value + group.baseOffsetAngleDEG;

                    if(AngleOffPlayerDEG > 360)
                    {
                        AngleOffPlayer.Value -= 360;
                    }

                    if(ClockwisePerimeter.Value)
                    {
                        AngleOffPlayer.Value *= -1;
                    }

                    AngleOffPlayer.Value = AngleOffPlayerDEG * Mathf.Deg2Rad;

                    PositionOffPlayer.Value = new Vector3(MathF.Sin(AngleOffPlayer.Value) * PerimeterRadius.Value, 0, MathF.Cos(AngleOffPlayer.Value) * PerimeterRadius.Value);


                    EnemyObject self = Self.Value.GetComponent<EnemyObject>();

                    for (int i = 0; i < Hands.Value.Count; i++)
                    {
                        for (int j = 0; j < self.honkEntity.myDefinition.attacks.Count; j++)
                        {
                            Hand hand = Hands.Value[i].GetComponent<Hand>();
                            hand.honkEntity = self.honkEntity;
                            if (hand.attack == self.honkEntity.myDefinition.attacks[j])
                            {
                                self.honkEntity.inventory.Contents[i].StoreItem(SharedTools.CreateWeaponInstance(hand.attack));
                                self.honkEntity.inventory.Contents[i].EquipItem(hand, true);
                                (self.honkEntity.inventory.Contents[i].StoredItem() as WeaponInstance).myHand = hand;
                                (self.honkEntity.inventory.Contents[i].StoredItem() as WeaponInstance).DamageData.attackOrigin = (self.honkEntity.inventory.Contents[0].StoredItem() as WeaponInstance);
                            }
                        }
                    }
                    return Status.Success;
                }
            }
        }
        Debug.LogError("Missing valeus in behaviour graph (InitializeRabbitAction.cs)");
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

