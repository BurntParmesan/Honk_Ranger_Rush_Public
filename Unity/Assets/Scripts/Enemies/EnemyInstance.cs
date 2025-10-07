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

public class EnemyInstance : MonoBehaviour, IHealth
{
    private int enemyHealth;
    private int enemyMaxHealth;
    private int aggresionMeter;
    public int AggresionMeter { get { return aggresionMeter; } set { aggresionMeter = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Damage the enemy by the set amount, clamped between 0 and Max Health
    public void Damage(int amount)
    {
        enemyHealth = Mathf.Clamp(enemyHealth - amount, 0, enemyHealth);
    }

    //Heal the enemy by the set amount, clamped between 0 and Max Health
    public void Heal(int amount)
    {
        enemyHealth = Mathf.Clamp(enemyHealth + amount, 0, enemyHealth);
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
