using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;
// File created: 13/03/2026
// Author: Samuel Hogan
// Processes any and all reports that the rabbits within RabbitGroup have made.
//
//
// 17/03/2026
// HOGANADDAHEADERCOMMENT


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ProcessRabbitReports", story: "Processes all [Reports] from rabbits in [rabbitGroup] .", category: "Action/Combat", id: "f7923118ba168cb6102f4dedcf2e7683")]
public partial class ProcessRabbitReportsAction : Action
{
    [SerializeReference] public BlackboardVariable<List<Vector2Int>> Reports;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;
    [SerializeReference] public BlackboardVariable<bool> AwaitingReport;
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;

    protected override Status OnStart()
    {
        if(     Reports     != null
            &&  RabbitGroup != null)
        {


            // x-value = reporting rabbit index
            // Report types (y-value):
            //(no)//  0 = this rabbit got defeated
            //  1 = this rabbit has executed an attack
            //  2 = this rabbit has returned to the perimeter
            //(no)//  3 = this rabbit has spotted the player


            if (RabbitGroup.Value.Reports.Count > 0)
            {
                // process reports
                for (int i = 0; i < RabbitGroup.Value.Reports.Count; i++)
                //int i = 0;
                {
                    switch (RabbitGroup.Value.Reports[i].y)
                    {
                        case 0: // rabbit was defeated
                            {
                                if (RabbitGroup.Value.Reports[i].x == ActiveRabbitIndex)
                                {
                                    // active rabbit was defeated
                                    ActiveRabbitIndex.Value -= 1;
                                    // if < 0, set to 0
                                }

                                //RabbitGroup.Value.RemoveEnemyFromList(RabbitGroup.Value.Reports[i].x);

                                //if (i < RabbitGroup.Value.Reports.Count - 1) // is not the last report in the list
                                //{
                                //    for (int j = i; j < RabbitGroup.Value.Reports.Count; j++) // decrement each rabbit that arrives after
                                //    {
                                //        RabbitGroup.Value.Reports[j] = new Vector2Int(RabbitGroup.Value.Reports[j].x, RabbitGroup.Value.Reports[j].y - 1);
                                //    }
                                //}

                                break;
                            }
                        case 1: // rabbit has executed an attack
                            {
                                break;
                            }
                        case 2: // rabbit has returned to the perimeter
                            {
                                AwaitingReport.Value = true;
                                break;
                            }
                            //case 3: // rabbit has spotted the player
                            //    {
                            //        break;
                            //    }
                    }
                }

                RabbitGroup.Value.Reports.Clear();
            }

            return Status.Success;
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

