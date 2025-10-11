using System.Collections.Generic;
using UnityEditor;
using static WeaponBase;

// File created: 11/10/2025:
// Author: Félix Turgeon
// Holds information about the damage being inflicted to an entity
public struct DamageData
{
    public GUID attackID;
    public int damagePerHit;
    public float attackIntervalSpeed;
    public float attackDurationSpeed;
    public float knockBack;
    public E_WeaponRangeType rangeType;
    public E_WeaponState state;
    public string weaponName;
    public bool canParry;
    public bool canBlock;
    public bool interuptsAnimations;
    public List<DebuffData> debuffData;
    public WeaponBase attackOrigin;

    public DamageData(WeaponBase origin)
    {
        attackID = GUID.Generate();
        damagePerHit = origin.weaponDefinition.damagePerHit;
        attackIntervalSpeed = origin.weaponDefinition.attackIntervalSpeed;
        attackDurationSpeed = origin.weaponDefinition.attackDurationSpeed;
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
    }

    //returns a new DamageData struct, with the same data but a new attackID
    public DamageData CreateCopy()
    {
        return new DamageData(this);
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
