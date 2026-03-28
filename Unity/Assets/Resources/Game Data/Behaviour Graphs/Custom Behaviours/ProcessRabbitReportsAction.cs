using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;
using GroupTools;
// File created: 13/03/2026
// Author: Samuel Hogan
// Processes any and all reports that the rabbits within RabbitGroup have made.
//
// Ver. 0.1.2: 17/03/2026: Samuel Hogan
// + Issue fixes
//
// Ver. 0.1.3: 18/03/2026: Samuel Hogan
// + Further fixes


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ProcessRabbitReports", story: "Processes all [Reports] from rabbits in [rabbitGroup] .", category: "Action/Combat", id: "f7923118ba168cb6102f4dedcf2e7683")]
public partial class ProcessRabbitReportsAction : Action
{
    [SerializeReference] public BlackboardVariable<List<Vector2Int>> Reports;
    [SerializeReference] public BlackboardVariable<RabbitGroup> RabbitGroup;
    [SerializeReference] public BlackboardVariable<bool> AwaitingReport;
    [SerializeReference] public BlackboardVariable<int> ActiveRabbitIndex;
    [SerializeReference] public BlackboardVariable<int> TotalRabbitCount;
    [SerializeReference] public BlackboardVariable<int> InitialRabbitCount;
    [SerializeReference] public BlackboardVariable<List<bool>> RabbitsActive;

    protected override Status OnStart()
    {
        if (Reports                 != null
            && RabbitGroup          != null
            && AwaitingReport       != null
            && ActiveRabbitIndex    != null
            && InitialRabbitCount   != null
            && TotalRabbitCount     != null
            && RabbitsActive        != null)
        {
            // Report types (x-value):
            //(no)//  0 = this rabbit got defeated
            //  1 = this rabbit has executed an attack
            //  2 = this rabbit has returned to the perimeter
            //(no)//  3 = this rabbit has spotted the player
            // y-value = reporting rabbit index


            if (RabbitGroup.Value.Reports.Count > 0)
            {
                // process reports
                for (int i = 0; i < RabbitGroup.Value.Reports.Count; i++)
                //int i = 0;
                {
                    switch (RabbitGroup.Value.Reports[i].reportCode)
                    {
                        case EReportToGroupType.wasDefeated: // rabbit was defeated
                            {
                                //RabbitGroup.Value.RemoveEnemyFromList(RabbitGroup.Value.Reports[i].reporterIndex);

                                RabbitsActive.Value[RabbitGroup.Value.Reports[i].reporterIndex] = false;

                                TotalRabbitCount.Value -= 1;
                                if (RabbitGroup.Value.Reports[i].reporterIndex == ActiveRabbitIndex.Value - 1
                                    || (RabbitGroup.Value.Reports[i].reporterIndex == InitialRabbitCount.Value && ActiveRabbitIndex.Value == 0))
                                {
                                    // active rabbit was defeated
                                    //ActiveRabbitIndex.Value -= 1;

                                    // just set the next one to attack directly?

                                    ActiveRabbitIndex.Value += 1;

                                    if (ActiveRabbitIndex.Value >= InitialRabbitCount.Value)
                                    {
                                        ActiveRabbitIndex.Value -= RabbitGroup.Value.rabbits.Count;
                                    }

                                    AwaitingReport.Value = false;
                                    // if < 0, set to 0
                                }

                                //RabbitGroup.Value.RemoveEnemyFromList(RabbitGroup.Value.Reports[i].x);

                                //if (RabbitGroup.Value.Reports[i].reporterIndex != TotalRabbitCount.Value + 1)
                                //{
                                //    for(int j = RabbitGroup.Value.Reports[i].reporterIndex; j < TotalRabbitCount.Value; j++)
                                //    {
                                        
                                //    }
                                //}

                                //if (i < RabbitGroup.Value.Reports.Count - 1) // is not the last report in the list
                                //{
                                //    for (int j = i; j < RabbitGroup.Value.Reports.Count; j++) // decrement each rabbit that arrives after
                                //    {
                                //        if (RabbitGroup.Value.Reports[i].reporterIndex <= RabbitGroup.Value.Reports[j].reporterIndex) // if the reporter of deafeat was earlier than any other report's reporter,
                                //                                                                                                      // that reporter needs to be adjuster
                                //        {
                                //            RabbitGroup.Value.Reports[j] = new SReportToGroup(RabbitGroup.Value.Reports[j].reportCode, RabbitGroup.Value.Reports[j].reporterIndex - 1);
                                //        }
                                //    }
                                //}

                                break;
                            }
                        case EReportToGroupType.executedAnAttack: // rabbit has executed an attack
                            {
                                AwaitingReport.Value = false;

                                //ActiveRabbitIndex.Value += 1;

                                //if (ActiveRabbitIndex.Value >= RabbitGroup.Value.rabbits.Count)
                                //{
                                //    ActiveRabbitIndex.Value -= RabbitGroup.Value.rabbits.Count;
                                //}
                                break;
                            }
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

