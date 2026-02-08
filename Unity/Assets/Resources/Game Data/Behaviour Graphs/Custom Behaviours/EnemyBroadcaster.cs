// File Created: 26/01/2025
// Author: Thomas Rozon
// Is the link between the different components of the enemy
//
// Ver. 0.01: 26/01/2025: Thomas Rozon
// + Activates the enemy when a player enters the collider.
//
// Ver. 0.02: 02/02/2026: Thomas Rozon
// + Changed OnTriggerStay to OnTriggerEnter for performance reasons

using System.Security.Principal;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBroadcaster : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        HonkObject? hitEntity = null;

        if (other.gameObject.TryGetComponent<HonkObject>(out hitEntity))
        {
            if (hitEntity as PlayerObject || other.CompareTag("Player"))
            {
                gameObject.GetComponentInParent<BehaviorGraphAgent>().SetVariableValue("IsActivated", true);
            }
        }
    }

    public void UpdateGraphs(float speed, bool isAggroed)
    {
        BehaviorGraphAgent[] Graphs = GetComponents<BehaviorGraphAgent>();

        foreach (BehaviorGraphAgent graph in Graphs)
        {
            graph.SetVariableValue("Speed", speed);
            graph.SetVariableValue("IsAggroed", isAggroed);
        }
    }
}