using AudioEnums;
using ItemsGeneric;
using Newtonsoft.Json;
using UnityEngine;

// File Created: 22/09/2025
// Author: Aimee Shields
// Weapon definition settings that instatiate the weapon base
// into any type of weapon required.
//
//
// Ver. 0.01: 22/09/2025: Aimee Shields
// 
// Ver. 0.02: 11/10/2025: Felix Turgeon
// +Added properties for parry, block, and if it interrupts animations
//
// Ver. 0.03: 17/10/2025: Aimee Shields
// +Fixed xooldown and duration names for clarity
// +Added property for weapon range length
//
// Ver. 0.04: 22/10/2025: Michael Vogl
// +Changed weaponRangeType to the enum EWeaponType
// +Removed WeaponName and replaced all references to it with WeaponDefinition.name, as it already inherits that property
// +Unified menuName with other scriptable objects
//
// Ver. 0.05: 01/11/2025: Filipe Botelho
// +added Vector3 equipedPosition,equipedRotation and equipedScale to attach the weapon to the player @see InventorySlot.EquipItem(GameManager)
//
// Ver. 0.06: 24/11/2025: Michael Vogl
// +Refactored, rewrote and removed variable names as a part of the combat redux
// +Documented variable functions
//
// Ver. 0.07: 26/11/2025: Michael Vogl
// +Converted weaponRange to a Vector3
// +Added projectileSpeed
// +Added inspector headers to make configuration more clear
//
// Ver. 0.08: 27/11/2025: Michael Vogl
// +Added attack stamina cost
//
// Ver 0.09: 20/01/2026: Felix Turgeon
// +Made class serializable
//
// Ver 0.10: 21/01/2026: Felix Turgeon
// +Added JSON converter attribute
//
// Ver. 0.10: 01/26/2026: Michael Vogl
// +Added OverrideWeaponBehaviour()
// +Added virtual void Fire()
// +Rearranged editor configuration headers
// +Added projectileFiringRange
// +Changed firingAngle to projectileFiringAngle
//
// Ver. 0.11: 29/01/2026: Filipe Botelho
// +Added AnimatorOverrideController
//
// Ver 0.0.3: 02/09/2026: Michael Vogl
// + Added override init function
// + Added override update function
//
// Ver. 0.12: 04/03/2026: Felix Turgeon
// +Added setup for aoe attacks
//
// Ver. 0.13: 09/03/2026: Felix Turgeon
// +Expanded aoe attack settings
[System.Serializable]

[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Game Data/Item Definitions/Weapon")]
[JsonConverter(typeof(IdentifiableScriptableObjectJsonConverter))]

public class WeaponDefinition : ItemDefinition
{
    //Base class overrides
    public override EItemType itemType => EItemType.Weapon;

    [Header("Weapon Configuration")]
    public EWeaponType weaponType;                              //Defines the type of weapon (direct, swing, ranged)
    public Vector3 weaponRange;                                 //Scalar for the range of the weapon
    public float weaponEquipTime = 1.0f;                        //The amount of time it takes to switch to this weapon
    public float weaponCooldownTime = 0.5f;                     //The amount of time between attacks
    public float weaponChargeAmount = 0.0f;                     //The amount the weapon has been charged

    public Vector3 weaponEquippedPosition;                      //The offset position for when the weapon spawns
    public Vector3 weaponEquippedRotation;                      //The offset rotation for when the weapon spawns
    public Vector3 weaponEquippedScale;                         //The scale scalar for when the weapon spawns

    [Header("Attack Configuration (Melee Weapons)")]
    public int attackDamage = 5;                                //The amount of damage this weapon does per hit
    public float attackIntervalTime = 0.0f;                     //The amount of time between hits
    public float attackDuration = 0.0f;                         //The amount of time this attack stays alive
    public int attackKnockback = 1;                             //The amount of knockback this attack does on hit
    public float attackChargeTime = 0.0f;                       //The amount of time it takes for this attack to charge
    public int attackStaminaCost = 5;                           //The amount of stamina this attack costs to use

    [Header("Attack Configuration (Ranged Weapons)")]
    public GameObject? projectilePrefab;                        //Prefab used by this weapon if it's ranged
    public GameObject? projectileFireParticle;                  //Prefab instantiated at the firing point for particles
    public float projectileSpeed = 1.0f;                        //Speed of the weapon if it's ranged
    public float projectileFiringAngle;                         //Angle at which the projectile is fired, with 0� being the horizon
    public float projectileFiringRange;                         //Firing range for range projectiles

    
    [Header("Attack Configuration (AOE Weapons)")]
    public float AOETriggerInterval = 0.0f;                     //The amount of time between hits
    public float AOEDuration = 0.0f;                            //The amount of time this attack stays alive
    public float AOERadius = 1.0f;                              //The radius of the attack
    public float SizeChangePerSecond = 0.0f;                    //The direction in size the radius should grow in.
    public bool DestroyAfterSuccessfulHit = false;              //if the aoe should end upon a successful hit
    public AOEPresentationData AOEPresentationData;
    public GameObject? AOEPresentationPrefab;

    [Header("Attack Stagger Configuration")]
    public int attackStagger = 0;                               //The amount of stagger this attack does on hit
    public float attackStaggerDuration = 0;                     //The duration stagger lasts if triggered by this weapon
    [Header("Flags")]
    public bool canBeParried;                                   //Can this attack be parried?
    public bool canBeBlocked;                                   //Can this attack be blocked?
    public bool interuptsAnimations;                            //Does this attack interrupt animations?

    [Header("Weapon Sound Configuration")]
    public EAudioEntity audioEntity = EAudioEntity.Weapon;
    public EAudioAction audioAction = EAudioAction.None;    
    
    [Header("Misc Configuration")]
    public bool IgnoreHandPosition;

    //Runtime calculation
    public DamageData damageDataModifiers;
    public DamageData baseDamageData;
    
    //Returns false by default. If it returns true, the derivative Fire function will be used. 
    public virtual bool OverrideWeaponBehavior()
    {
        return false;
    }

    //If there is special sauce, this will be run when the weapon is created
    public virtual void OverrideInit(HonkObject honkObject = null)
    {
        return;
    }

    //If there is special sauce, this will be run every frame
    public virtual void OverrideUpdate(HonkObject honkObject = null)
    {
        return;
    }

    //Empty fire function to be used by derivative classes for overriding
    public virtual void Fire(HonkObject honkObject = null, WeaponDefinition myDefinition = null, WeaponInstance myWeaponInstance = null)
    {
        return;
    }
}