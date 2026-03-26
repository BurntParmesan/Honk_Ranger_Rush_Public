using System;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;
//
// Ver 0.1: 06/02/2026: Felix Turgeon
// + Removed usings for build
//
// Ver 0.2: 02/03/2026: Thomas Rozon
// + Changed Renderer to SkinnedMeshRenderer
//
// Ver. 0.1.2: 15/03/2026: Samuel Hogan
// + Added check for if Agent has a SkinnedMeshRenderer so meshless enemies (rabbit group) can "see" the player

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckLineOfSight", story: "[Agent] can see the [Player]", category: "Conditions", id: "d84a751dc23176a7aa7df72d901257d1")]
public partial class CheckLineOfSightCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    public override bool IsTrue()
    {
        Vector3 playerPosition = Player.Value.gameObject.GetComponentInChildren<Renderer>().bounds.center;
        Vector3 agentPosition;
        SkinnedMeshRenderer skinnedMeshRenderer = Agent.Value.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
        if(skinnedMeshRenderer)
        {
            agentPosition = skinnedMeshRenderer.bounds.center;
        }
        else
        {
            agentPosition = Agent.Value.transform.position;
            agentPosition.y += 0.5f;
        }
        RaycastHit[] hitInfos = Physics.RaycastAll(agentPosition, (playerPosition - agentPosition).normalized, Vector3.Distance(playerPosition, agentPosition));

        bool sightIsClear = true;

        Debug.DrawRay(agentPosition, (playerPosition - agentPosition).normalized * Vector3.Distance(playerPosition, agentPosition), Color.yellow, 0.5f);

        foreach (RaycastHit hitInfo in hitInfos)
        {

            if (
                !hitInfo.collider.CompareTag("Player") 
                && !hitInfo.collider.CompareTag("Weapon") 
                    && !hitInfo.collider.CompareTag("Enemy") 
                        && !hitInfo.collider.isTrigger
)
                        {
                            sightIsClear = false;
                        }

        }

        return sightIsClear;
    }
}
