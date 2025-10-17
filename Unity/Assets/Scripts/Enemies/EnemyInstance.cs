using ItemInterfaces;
using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

// File created: 17/09/2025:
// Author: Thomas Rozon
// This script holds information about the enemy it is attached to
//
// Ver 0.01: 17/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 06/10/2025: Thomas Rozon
// + Added aggression meter
//
// Ver 0.03: 09/10/2025: Thomas Rozon
// + Added home location and modified health variables
//
// Ver 0.04: 11/10/2025: Félix Turgeon
// + Updated Damage function to use new DamageData struct
//
// Ver 0.05: 14/10/2025: Michael Vogl
// + Added support for expanded IHealth implementation, with damageData attack management
//
// Ver 0.06: 14/10/2025: Thomas Rozon
// + Added list of Inventory Slots to add weapons to
//
// Ver 0.07: 17/10/2025: Samuel Hogan
// + Added activeAttacks null check to UpdateDamage
public class EnemyInstance : MonoBehaviour, IHealth
{
    private static int enemyMaxHealth = 100;
    private int enemyHealth = enemyMaxHealth;
    private int aggresionMeter;
    public int AggresionMeter { get { return aggresionMeter; } set { aggresionMeter = value; } }
    private Vector3 homeLocation;
    public Vector3 HomeLocation { get { return homeLocation; } }

    public List<InventorySlot> InventorySlots;

    //IHealth Variables
    List<DamageData> activeAttacks;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        homeLocation = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        this.UpdateDamage();
    }

    //Damage the enemy by the set amount, clamped between 0 and Max Health
    public void Damage(DamageData data)
    {
        enemyHealth = Mathf.Clamp(enemyHealth - data.damagePerHit, 0, enemyMaxHealth);
    }

    //Heal the enemy by the set amount, clamped between 0 and Max Health
    public void Heal(int amount)
    {
        enemyHealth = Mathf.Clamp(enemyHealth + amount, 0, enemyMaxHealth);
    }

    //Directly set the enemy's health, clamped between 0 and 10Max Health
    public void SetHealth(int amount)
    {
        enemyHealth = Mathf.Clamp(amount, 0, enemyHealth);
    }

    //Get the enemy's health
    public int GetHealth()
    {
        return enemyHealth;
    }

    //Update all active attacks, dealing damage if their interval has passed, and removing them if their duration has passed
    public void UpdateDamage()
    {
        if (activeAttacks == null)
        {
            return;
        }
        else
        {
            if (activeAttacks.Count == 0)
                return;

            foreach (DamageData attack in activeAttacks)
            {
                if (attack.AttackIntervalTick())
                {
                    this.Damage(attack);
                }

                if (attack.AttackDurationTick())
                {
                    activeAttacks.Remove(attack);
                }
            }
        }
    }

    //Add a new attack to the list of active attacks if it is not already present
    public void ReceiveAttack(DamageData newAttack)
    {
        if (!activeAttacks.Contains(newAttack))
        {
            activeAttacks.Add(newAttack);
        }
    }
}
