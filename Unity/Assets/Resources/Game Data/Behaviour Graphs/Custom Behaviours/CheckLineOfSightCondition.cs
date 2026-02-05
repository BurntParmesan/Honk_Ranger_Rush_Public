using System;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckLineOfSight", story: "[Agent] can see the [Player]", category: "Conditions", id: "d84a751dc23176a7aa7df72d901257d1")]
public partial class CheckLineOfSightCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    public override bool IsTrue()
    {
        Vector3 playerPosition = Player.Value.gameObject.GetComponent<Renderer>().bounds.center;
        Vector3 agentPosition = Agent.Value.gameObject.GetComponent<Renderer>().bounds.center;
        RaycastHit[] hitInfos = Physics.RaycastAll(agentPosition, (playerPosition - agentPosition).normalized, Vector3.Distance(playerPosition, agentPosition));

        bool sightIsClear = true;

        Debug.DrawRay(agentPosition, (playerPosition - agentPosition).normalized * Vector3.Distance(playerPosition, agentPosition), Color.yellow, 0.5f);

        foreach (RaycastHit hitInfo in hitInfos)
        {
            if (!hitInfo.collider.CompareTag("Player") && !hitInfo.collider.CompareTag("Weapon") && !hitInfo.collider.CompareTag("Enemy"))
            {
                sightIsClear = false;
            }
        }

        return sightIsClear;
    }
}
