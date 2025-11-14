using UnityEngine;
// File Created: 06/10/2025
// Author: Felix Turgeon
// A script that hurts the player every 3 seconds

public class PlayerDamager : MonoBehaviour
{
    float hurtTimer = 2.0f;
    DamageData damageData;
    public WeaponDefinition weaponDef;
    WeaponInstance instance; 

    void Start()
    {
        instance = new WeaponInstance(weaponDef);
        instance.SetOwner(this.gameObject);
        damageData = new DamageData(instance);
    }

    void Update()
    {
        hurtTimer -= Time.deltaTime;
        if (hurtTimer <= 0.0f)
        {
            hurtTimer = 20000.0f;
            GameManager.Instance.GetPlayer.honkEntity.Die();
        }
    }
}
