// File Created: 22/10/2025
// Author: Michael Vogl
// This script stores all runtime information about the enemy

// Ver 0.0.1: 21/10/2025: Michael Vogl
// +Base implementation after refactor

// Ver 0.0.2: 22/10/2025: Michael Vogl
// +Removed Init()
// +Refactored EnemyInstance to mirror other HonkInstance child classes with proper overrides 
// +Inventory is now populated based on how many attacks are in the enemy's definition

// Ver 0.0.3: 06/11/2025: Felix Turgeon
// +Added ApplyDifficultyModifiers function to apply difficulty settings to enemy

// Ver 0.0.4: 08/11/2025: Felix Turgeon
// +Expanded ApplyDifficultyModifiers

// Ver 0.0.5: 18/11/2025: Patrick McLaren
// + Added health bar functionality

// Ver 0.0.6: 20/11/2025: Patrick McLaren
// + Moved healthbar code to be above the return statement to prevent desyncs

// Ver 0.0.7: 24/11/2025: Patrick McLaren
// + Instead of doing the healthbar logic here, the logic has been moved to EnemyHealthbar.cs

// Ver 0.0.8: 27/11/2025: Patrick McLaren
// + Fixed bug where the health bar would suddenly appear and disappear when the enemy is hit in its cleansed state.

// Ver 0.0.9: 01/31/2026: Felix Turgeon
// +Updated constructor to set default stats and owner in entity stats

// Ver 0.0.10: 02/02/2026: Thomas Rozon
// + Added Die method

using System.Collections;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;

public class EnemyInstance : HonkInstance
{
    private bool hasSetHealthBar = false;

    ///                 Base Class Overrides            ///
    //Automatically cast myDefinition as an EnemyDefinition
    public new EnemyDefinition myDefinition
    {
        get => (EnemyDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

    //Automatically cast honkObject as an EnemyObject
    public new EnemyObject honkObject
    {
        get => (EnemyObject)base.honkObject;
        set => base.honkObject = value;
    }

    //Override constructor
    public EnemyInstance(EnemyDefinition newDefinition) : base(newDefinition)
    {
        entityStats = new StatList.EntityStats(newDefinition.defaultStats);
        entityStats.Owner = this;
        InitInventory();
        ApplyDifficultyModifiers();
    }

    //Initialize the inventory
    public override void InitInventory()
    {
        //Initialize the inventory based on how many attacks we have
        base.inventory = new Inventory(myDefinition.attacks.Count);
    }
    //Play effect on hit
    public override void ReceiveAttack(DamageData newAttack)
    {
        base.ReceiveAttack(newAttack);
        SetHealthBar();

        // spawn in the damage numbers
        float damage = (float)newAttack.attackOrigin.weaponHolder.entityStats.attackDamage/(float)honkObject.honkEntity.entityStats.defence;
        if (honkObject.honkEntity.entityStats.lastHitWasCrit)
        {
            damage *= 3;
        }
        damage *= newAttack.attackDamage;
        if (myDefinition.entityName.Contains("Moose") || myDefinition.entityName.Contains("Walrus"))
        {
            honkObject.ReceiveDamage((int)damage, 3.0f);
        }
        else
        {
            honkObject.ReceiveDamage((int)damage);
        }

        // spawn in the hit particles
        if (hitEffect == null)
        {
            Debug.Log("Enemy hit Effect was null");
            return;
        }

        if (myDefinition.entityName.Contains("Bear"))
        {
            //The bear particle effect needs to be scaled a bit higher
            hitEffect.SetFloat("BearScale", 0.4f);
            hitEffect.SetFloat("BearHeight", 1.0f);
        }

        if (GetHealth() > 0)
        {
            hitEffect.SendEvent("OnPlay");
        }
    }
    
    public void SetHealthBar()
    {
        EnemyHealthbar healthBar = honkObject.healthBarComponent;
        if (healthBar && !hasSetHealthBar)
        {
            healthBar.SetEntityStats(entityStats);
            healthBar.SetHealthBarVisible(true);
            hasSetHealthBar = true;
        }
    }

    public override void Die()
    {
        base.Die();

        if (honkObject)
        {
            GameObject.Destroy(honkObject.gameObject);
        }
    }
    

    ///                 Additional Enemy Data           ///
    public Vector3 HomeLocation         { get; set; }
    public int AggressionMeter          { get; set; }
    public float AggressionMeterIncreaseRate      { get; set; }
    public float AggressionMeterDecreaseRate      { get; set; }
    private void ApplyDifficultyModifiers()
    {
        entityStats.healthMax = (int)(((float)entityStats.healthMax) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "HealthMax"));
        entityStats.health = entityStats.healthMax;
        entityStats.attackDamage = (int)(((float)entityStats.attackDamage) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "AttackDamage"));
        entityStats.attackExtraDamage = (int)(((float)entityStats.attackExtraDamage) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "AttackExtraDamage"));
        entityStats.attackSpeed = (int)(((float)entityStats.attackSpeed) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "AttackSpeed"));
        entityStats.attackCriticalHitChance = (int)(((float)entityStats.attackCriticalHitChance) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "AttackCriticalHitChance"));
        entityStats.defence = (int)(((float)entityStats.defence) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "Defence"));
        entityStats.healthRegenRate = (int)(((float)entityStats.healthRegenRate) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "HealthRegenRate"));
        entityStats.staminaMax = (int)(((float)entityStats.staminaMax) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "StaminaMax"));
        entityStats.staminaRegenRate = (int)(((float)entityStats.staminaRegenRate) * GameManager.Instance.DifficultyManager.GetValue<float>("EnemyEntityStatSettings", "StaminaRegenRate"));
        AggressionMeterIncreaseRate =  (float)GameManager.Instance.DifficultyManager.GetValue<float>("CombatDifficultySettings", "EnemyAggressionIncreaseRate");
        AggressionMeterDecreaseRate=  (float)GameManager.Instance.DifficultyManager.GetValue<float>("CombatDifficultySettings", "EnemyAggressionDecreaseRate");
    }
}
