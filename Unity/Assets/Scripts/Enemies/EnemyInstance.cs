using UnityEngine;
using ItemInterfaces;
using JetBrains.Annotations;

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
public class EnemyInstance : MonoBehaviour, IHealth
{
    private static int enemyMaxHealth = 100;
    private int enemyHealth = enemyMaxHealth;    
    private int aggresionMeter;
    public int AggresionMeter { get { return aggresionMeter; } set { aggresionMeter = value; } }
    private Vector3 homeLocation;
    public Vector3 HomeLocation { get { return homeLocation; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        homeLocation = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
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
}
