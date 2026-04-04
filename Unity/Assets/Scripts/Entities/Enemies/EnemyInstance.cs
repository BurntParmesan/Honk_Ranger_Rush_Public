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

// Ver 0.0.5: 27/01/2026: Michael Vogl
// +Did some troubleshooting with hit effects to prevent "HitEffect was null!"

// Ver 0.0.6: 01/31/2026: Felix Turgeon
// +Updated constructor to set default stats and owner in entity stats

// Ver 0.0.7: 01/31/2026: Felix Turgeon
// +Updated constructor to set default stats and owner in entity stats

// Ver 0.0.8: 02/02/2026: Thomas Rozon
// + Added Die method

// Ver 0.0.9: 02/05/2026: Filipe Botelho
// +added LevelUp()


// Ver 1.0.0: 06/02/2026: Patrick McLaren
// - Removed check for SpawnDamageNumbers for different y offsets based on enemy type

// Ver 1.0.1: 09/02/2025: Aimee Shields
// + Added call to taskList in Die function

// Ver. 1.0.2: 20/02/2025: Thomas Rozon
// + Added check to prevent enemies from hitting themself.
//
// Ver. 1.0.3: 22/02/2025: Felix Turgeon
// +Updated enemy killed event signature
//
// Ver 1.0.4: 02/03/2026: Thomas Rozon
// + Removed redundant check for EnemyMeshRenderer


// Ver 1.0.4: 13/03/2026: Thomas Rozon
// + Added null check for BehaviourGraphAgent
//
// Ver 1.0.5: 23/03/2026: Felix Turgeon
// - Moved death event to custom behavior graph action

// Ver  1.0.6: 03/04/2026: Felix Turgeon
// +Added hit effect support
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;
using StatList;
using UnityEngine.Events;
using UnityEditor;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Behavior;
using AudioEnums;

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

    //Override to play effect on hit
    public override void ReceiveAttack(DamageData newAttack)
    {
        if (newAttack.attackOrigin.honkObject == this.honkObject)
            return;

        BehaviorGraphAgent bg = honkObject.GetComponentInChildren<BehaviorGraphAgent>();
        if (bg != null)
        {
            bg.SetVariableValue("IsActivated", true);
        }

        base.ReceiveAttack(newAttack);

        //Audio Call
        if (myDefinition.myAudioEntity != EAudioEntity.None)
        {
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(myDefinition.myAudioEntity, EAudioAction.Damage));
        }


        // spawn in the damage numbers
        float damage = (float)newAttack.attackOrigin.weaponHolder.entityStats.attackDamage / (float)honkObject.honkEntity.entityStats.defence;
        if (honkObject.honkEntity.entityStats.lastHitWasCrit)
        {
            damage *= 3;
        }
        damage *= newAttack.attackDamage;
        honkObject.SpawnDamageNumbers((int)damage, honkObject.honkEntity.entityStats.lastHitWasCrit);
        //if (hitEffect != null)
        //{

        //    if (myDefinition.entityName.Contains("Bear"))
        //    {
        //        //The bear particle effect needs to be scaled a bit higher
        //        hitEffect.SetFloat("BearScale", 0.4f);
        //        hitEffect.SetFloat("BearHeight", 1.0f);
        //    }

        //    if (GetHealth() > 0)
        //    {
        //        hitEffect.SendEvent("OnPlay");
        //    }
        //}
        if (hitEffectPrefab != null)
        {
                Collider c = honkObject.gameObject.GetComponent<Collider>();
                Vector3 attackOriginPos = newAttack.attackOrigin.myHand.gameObject.transform.position;
                Vector3 EffectPos = c.ClosestPoint(attackOriginPos);
                GameObject.Instantiate(hitEffectPrefab, EffectPos, Quaternion.identity);

        }
        honkObject.TriggerRedOutline();
    }

    public override void Die()
    {
        base.Die();
        if (honkObject)
        {
            if (myDefinition.myAudioEntity != EAudioEntity.None)
            {
                AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(myDefinition.myAudioEntity, EAudioAction.Death));
            }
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
    public override void LevelUp(int amount = 1)
    {
        base.LevelUp(amount);
        
        for (int i=0;i<amount ;i++)
        {
            entityStats.experiencePoints *= 2; //increase the amount of XP the enemy gives
        }
    }
}
