using System.Security.Principal;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBroadcaster : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        HonkObject? hitEntity = null;

        if (collision.gameObject.TryGetComponent<HonkObject>(out hitEntity))
        {
            if (hitEntity as PlayerObject || collision.collider.CompareTag("Player"))
            {
                gameObject.GetComponentInParent<BehaviorGraphAgent>().enabled = true;
            }
        }
    }
}
