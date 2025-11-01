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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = new WeaponInstance(weaponDef);
        instance.SetOwner(this.gameObject);
        damageData = new DamageData(instance);
    }

    // Update is called once per frame
    void Update()
    {
        hurtTimer -= Time.deltaTime;
        if (hurtTimer <= 0.0f)
        {
            hurtTimer = 20000.0f;
            Debug.Log("Damaged lmao");
            //GameManager.Instance.GetPlayer.honkEntity.ReceiveAttack(damageData.CreateCopy());
            GameManager.Instance.GetPlayer.honkEntity.Die();
        }
    }
}
