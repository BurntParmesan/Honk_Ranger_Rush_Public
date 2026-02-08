using UnityEngine;
// File Created: 25/12/04
// Author: Filipe Botelho
// trigger for when boss enters the center area 
public class IcebergCoreTrigger : MonoBehaviour
{
    public bool triggerBossEnterTrigger { get; set; }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            triggerBossEnterTrigger = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            triggerBossEnterTrigger = false;
        }
    }
}
