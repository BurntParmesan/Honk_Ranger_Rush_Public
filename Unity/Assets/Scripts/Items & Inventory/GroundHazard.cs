using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Collider))]
public class GroundHazard : MonoBehaviour
{
    [SerializeField] bool EffectOnlyPlayer;
    //[SerializeField] int DamageAmount;
    //[SerializeField] int IncrementalDamageAmount;
    [SerializeField, Range(0, 100)] int SlowAmount;
    [SerializeField] int IncrementalSlowAmount;
    //[SerializeField] WeaponDefinition WeaponDefinition;

    Dictionary<HonkObject, int> originalSpeedList = new Dictionary<HonkObject, int>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (EffectOnlyPlayer && !other.CompareTag("Player"))
        {
            return;
        }
        
        if (other.gameObject.TryGetComponent<HonkObject>(out HonkObject honkObject))
        {
            if (originalSpeedList.ContainsKey(honkObject) == false)
            {
                originalSpeedList.Add(honkObject, honkObject.honkEntity.entityStats.movementSpeed);
            }

            honkObject.honkEntity.entityStats.movementSpeed = SlowAmount;

        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (EffectOnlyPlayer && !other.CompareTag("Player"))
        {
            return;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (EffectOnlyPlayer && !other.CompareTag("Player"))
        {
            return;
        }
        if (other.gameObject.TryGetComponent<HonkObject>(out HonkObject honkObject))
        {
             honkObject.honkEntity.entityStats.movementSpeed = originalSpeedList[honkObject];

        }
    }
   
}
