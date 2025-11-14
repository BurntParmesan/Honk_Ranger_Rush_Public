using ItemsGeneric;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static WeaponInstance;
using System;

// File created: 11/10/2025:
// Author: F�lix Turgeon
// Holds information about the damage being inflicted to an entity

// Ver 0.0.2: 14/10/2025: Michael Vogl
// +Added attackIntervalTimer to track time between hits
// +Added AttackIntervalTick() to tick the timer

// Ver 0.0.3: 17/10/2025: Aimee Shields
// +Fixed merge errors and removed references to attack cooldown
// +Removed references to weapon state- if it's sending this,
// the state will always be 'attacking'

// Ver. 0.0.4 14/11/2025: Michael Vogl
// +Cleaned up code for code review

public struct DamageData
{
    public System.Guid attackID;
    public int damagePerHit;
    //The delay between attack hits
    public float attackIntervalLength;  

    //The total amount of time this attack is alive
    public float attackDuration;

    //Attack parameters
    public float knockBack;
    public EWeaponRangeType rangeType;
    public string weaponName;
    public bool canParry;
    public bool canBlock;
    public bool interuptsAnimations;

    //Runtime variables
    private float attackIntervalTimer;
    private float attackDurationTimer;
    public List<DebuffData> debuffData;
    public WeaponInstance attackOrigin;

    public DamageData(WeaponInstance origin)
    {
        attackID                    = Guid.NewGuid();
        damagePerHit                = origin.weaponDefinition.damagePerHit;
        attackIntervalLength        = origin.weaponDefinition.attackIntervalLength;
        attackDuration              = origin.weaponDefinition.attackDuration;            
        knockBack                   = origin.weaponDefinition.knockBack;
        rangeType                   = (EWeaponRangeType)origin.weaponDefinition.weaponRangeType;
        weaponName                  = origin.weaponDefinition.name;
        canParry                    = origin.weaponDefinition.canParry;
        canBlock                    = origin.weaponDefinition.canBlock;
        interuptsAnimations         = origin.weaponDefinition.interuptsAnimations;
        debuffData                  = new List<DebuffData>();
        attackOrigin                = origin;
        attackIntervalTimer         = attackIntervalLength;
        attackDurationTimer         = attackDuration;
    }

    //copies data from another DamageData into this one
    DamageData(DamageData original)
    {
        attackID                    = Guid.NewGuid();
        damagePerHit                = original.damagePerHit;
        attackIntervalLength        = original.attackIntervalLength;
        attackDuration              = original.attackDuration;
        knockBack                   = original.knockBack;
        rangeType                   = original.rangeType;
        weaponName                  = original.weaponName;
        canParry                    = original.canParry;
        canBlock                    = original.canBlock;
        interuptsAnimations         = original.interuptsAnimations;
        debuffData                  = original.debuffData;
        attackOrigin                = original.attackOrigin;
        attackIntervalTimer         = original.attackIntervalLength;
        attackDurationTimer         = original.attackDuration;
    }

    //returns a new DamageData struct, with the same data but a new attackID
    public DamageData CreateCopy()
    {
        return new DamageData(this);
    }

    //Function to tick the attack interval timer
    public bool AttackIntervalTick()
    {
        attackIntervalTimer -= Time.deltaTime;
        if (attackIntervalTimer <= 0)
        {
            attackIntervalTimer = attackIntervalLength;
            return true;
        }
        else
        {
            return false;
        }
    }

    //Function to tick the attack duration timer
    public bool AttackDurationTick()
    {
        attackDurationTimer -= Time.deltaTime;
        if (attackDurationTimer <= 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

public struct DebuffData
{
    public EDbuffType type;
    public float duration;
    public float interval;
    public float intensity;
}

//to be expanded as debuffs are implemented
public enum EDbuffType
{
    Undefined = 0
}
