// File Created: 26/01/2025
// Author: Thomas Rozon
// Is the link between the different components of the enemy
//
// Ver. 0.01: 26/01/2025: Thomas Rozon
// + Activates the enemy when a player enters the collider.
//
// Ver. 0.02: 02/02/2026: Thomas Rozon
// + Changed OnTriggerStay to OnTriggerEnter for performance reasons
//
// Ver. 0.03: 02/03/2026: Thomas Rozon
// + Swapped GetComponent to GetComponentInChildren when getting EnemyBroadcaster
//
// Ver. 0.04: 26/02/2026: Felix Turgeon
// + Added function to aggro the enemy
//
// Ver. 0.05: 21/03/2026: Felix Turgeon
// + Added check to not set speed
using System.Security.Principal;
using Unity.AppUI.UI;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBroadcaster : MonoBehaviour
{
    float timer = 0.0f;

    protected void Update()
    {
        timer -= Time.deltaTime;
        if(timer < 0)
        {
            ResetCollider();
            timer = 5.0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        HonkObject? hitEntity = null;

       if (other.gameObject.TryGetComponent<HonkObject>(out hitEntity))
        {
            if (hitEntity as PlayerObject || other.CompareTag("Player"))
            {
                Debug.Log("enemy is activated");
                gameObject.GetComponentInParent<BehaviorGraphAgent>().SetVariableValue("IsActivated", true);
                ActivateNearby();
            }
        }
    }

    private void ActivateNearby()
    {
        RaycastHit[] hitInfos = Physics.SphereCastAll(transform.position, GetComponent<SphereCollider>().radius, Vector3.up, 60);

        foreach (RaycastHit hitInfo in hitInfos)
        {
            if (hitInfo.collider.CompareTag("Enemy"))
            {
                if (hitInfo.collider.gameObject.GetComponent<EnemyObject>())
                {
                    hitInfo.collider.gameObject.GetComponentInChildren<EnemyBroadcaster>().CheckCollision();
                }
            }
        }
    }

    private void ResetCollider()
    {
        GetComponent<SphereCollider>().enabled = false;
        GetComponent<SphereCollider>().enabled = true;
    }

    public void CheckCollision()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, GetComponent<SphereCollider>().radius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Player"))
            {
                gameObject.GetComponentInParent<BehaviorGraphAgent>().SetVariableValue("IsActivated", true);
            }
        }
    }

    public void UpdateGraphs(float speed, bool isAggroed)
    {
        BehaviorGraphAgent[] Graphs = GetComponentsInParent<BehaviorGraphAgent>();

        foreach (BehaviorGraphAgent graph in Graphs)
        {
            graph.SetVariableValue("IsAggroed", isAggroed);

            if (graph.GetVariable<bool>("IgnoreSpeed", out BlackboardVariable<bool> ignored))
            {
                if (ignored) continue;
            }
            graph.SetVariableValue("Speed", speed);
        }
    }
    public void MakeAngry()
    {
        gameObject.GetComponentInParent<BehaviorGraphAgent>().SetVariableValue("IsActivated", true);

        BehaviorGraphAgent[] Graphs = GetComponentsInParent<BehaviorGraphAgent>();

        foreach (BehaviorGraphAgent graph in Graphs)
        {
            graph.SetVariableValue("IsAggroed", true);
            graph.SetVariableValue("IsActivated", true);
            graph.SetVariableValue("State", EEnemyState.Active);
            graph.SetVariableValue("InEliteNode", true);
        }
        CheckCollision();
        ActivateNearby();
    }
}