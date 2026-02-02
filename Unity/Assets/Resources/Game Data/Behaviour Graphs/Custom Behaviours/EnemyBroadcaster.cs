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

    //private void OnTriggerStay(Collider other)
    //{
    //    HonkObject? hitEntity = null;

    //    if (other.gameObject.TryGetComponent<HonkObject>(out hitEntity))
    //    {
    //        if (hitEntity as PlayerObject || other.CompareTag("Player"))
    //        {
    //            gameObject.GetComponentInParent<BehaviorGraphAgent>().SetVariableValue("IsActivated", true);
    //        }
    //    }
    //}
}
