using StatList;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Collider))]
public class GroundHazard : MonoBehaviour
{
    [SerializeField] string hazardID;
    [SerializeField] bool EffectOnlyPlayer;
    //[SerializeField] int DamageAmount;
    //[SerializeField] int IncrementalDamageAmount;
    [SerializeField, Range(-100, 0)] int SlowAmount;
    [SerializeField] int IncrementalSlowAmount;
    //[SerializeField] WeaponDefinition WeaponDefinition;
   
    Dictionary<HonkObject, int> originalSpeedList = new Dictionary<HonkObject, int>();

    private void OnTriggerEnter(Collider other)
    {
        if (EffectOnlyPlayer && !other.CompareTag("Player"))
        {
            return;
        }
        
        if (other.gameObject.TryGetComponent<PlayerObject>(out PlayerObject honkObject))
        {
            StatBuffs statBuffs = new StatBuffs();
            statBuffs.buffList = new Dictionary<EStats, int>();
            statBuffs.buffList.Add(EStats.MovementSpeed, SlowAmount);
            honkObject.honkEntity.AddDebuff(hazardID, statBuffs, 1);
        }
    }
}
