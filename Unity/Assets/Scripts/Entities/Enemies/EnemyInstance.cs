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
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.Events;

public class EnemyInstance : HonkInstance
{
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
        entityStats = new StatList.EntityStats();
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
            hitEffect.SendEvent("OnPlay");
    }

    //// Death Event 
    //UnityEvent deathEvent;
    //public void InitEvents()
    //{
    //    if (deathEvent == null)
    //    {
    //        deathEvent = new UnityEvent();
    //    }
    //    deathEvent.AddListener(Die);
    //}
    public override void Die()
    {
        GameManager gameManager = GameObject.FindFirstObjectByType<GameManager>();
        PlayerInstance playerInstance = gameManager.PlayerInstance;
        playerInstance.taskList.OnEnemyKilled(this);
        base.Die();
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
