using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static WeaponInstance;

// File created: 11/10/2025:
// Author: Félix Turgeon
// Holds information about the damage being inflicted to an entity

// Ver 0.0.2: 14/10/2025: Michael Vogl
// +Added attackIntervalTimer to track time between hits
// +Added AttackIntervalTick() to tick the timer

// Ver 0.0.3: 17/10/2025: Aimee Shields
// +Fixed duration and cooldown names for clarity
public struct DamageData
{
    public GUID attackID;
    public int damagePerHit;
    public float attackIntervalSpeed;
    private float attackIntervalTimer;
    public float attackDurationSpeed;
    private float attackDurationTimer;
    public float knockBack;
    public E_WeaponRangeType rangeType;
    public E_WeaponState state;
    public string weaponName;
    public bool canParry;
    public bool canBlock;
    public bool interuptsAnimations;
    public List<DebuffData> debuffData;
    public WeaponInstance attackOrigin;

    public DamageData(WeaponInstance origin)
    {
        attackID = GUID.Generate();
        damagePerHit = origin.weaponDefinition.damagePerHit;
        attackIntervalSpeed = origin.weaponDefinition.cooldown;
        attackDurationSpeed = origin.weaponDefinition.duration;
        knockBack = origin.weaponDefinition.knockBack;
        rangeType = (E_WeaponRangeType)origin.weaponDefinition.weaponRangeType;
        //state? why do we need the state again? Keeping it in for now, since it's part of the doc, but it'll need to be populated once all the combat stuff is moved over to the weapon class
        state = E_WeaponState.unknown;
        weaponName = origin.weaponDefinition.weaponName;
        canParry = origin.weaponDefinition.canParry;
        canBlock = origin.weaponDefinition.canBlock;
        interuptsAnimations = origin.weaponDefinition.interuptsAnimations;
        debuffData = new List<DebuffData>();
        attackOrigin = origin;
        attackIntervalTimer = attackIntervalSpeed;
        attackDurationTimer = attackDurationSpeed;
    }

    //copies data from another DamageData into this one
    DamageData(DamageData original)
    {
        attackID = GUID.Generate();
        damagePerHit = original.damagePerHit;
        attackIntervalSpeed = original.attackIntervalSpeed;
        attackDurationSpeed = original.attackDurationSpeed;
        knockBack = original.knockBack;
        rangeType = original.rangeType;
        state = original.state;
        weaponName = original.weaponName;
        canParry = original.canParry;
        canBlock = original.canBlock;
        interuptsAnimations = original.interuptsAnimations;
        debuffData = original.debuffData;
        attackOrigin = original.attackOrigin;
        attackIntervalTimer = original.attackIntervalSpeed;
        attackDurationTimer = original.attackDurationSpeed;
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
            attackIntervalTimer = attackIntervalSpeed;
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
