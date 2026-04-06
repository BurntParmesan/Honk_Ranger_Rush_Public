using AudioEnums;
using ItemsGeneric;
using Newtonsoft.Json;
using NUnit.Framework;
using PrimordialInterfaces;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

// File Created: 22/09/2025
// Author: Aimee Shields
// Basic weapon class that can be initialized as any number of weapon types.
//
// Ver. 0.01: 22/09/2025: Aimee Shields
// +Weapon initializes itself using provided information from the weapon definition
// +Properties are accessible by the player for combat use
//
// Ver. 0.02: 06/10/2025: Aimee Shields
// +Added framework functionality for ranged weapon types//
//
// Ver. 0.03: 11/10/2025: Felix Turgeon
// +Updated to use new DamageData Struct
// -Commented out original weapon properties, as they're all in DamageData. Though I want to discuss this with the group before fully deleting[System.Serializable]
//
// Ver. 0.04: 17/10/2025: Aimee Shields
// +Added attack timer to execute attack for appropriate duration.
// 
// Ver. 0.04: 17/10/2025: Michael Vogl
// +Initialize base.itemType in the Init() function
// +WeaponDefinition now returns base.myDefinition cast to a WeaponDefinition so that there is no redundant scriptableobject
// +Init() now calls base.Init() as well
// +Removed unused includes
//
// Ver 0.05: 21/10/2025: Felix Turgeon
// +changed Use() to take a gameobject instead of an object
//
// Ver. 0.06: 22/10/2025: Michael Vogl
// +Added ItemsGeneric namespace
// +Migrated E_WeaponRangeType to SharedMisc.cs
// +Changed E_WeaponRangeType to EWeaponType
// +Added call to SetState to actually change the state
// +Changed E_WeaponState to EWeaponState
//
// Ver. 0.07: 23/10/2025: Michael Vogl
// +Wrote imlpementation of damage animation
//
// Ver. 0.08: 27/10/2025: Michael Vogl
// +Fixed constructor of WeaponInstance to match initialization of other derived instance classes
// +Removed attack animation attack call
//
// Ver. 0.09: 30/10/25: Aimee Shields
// +Attack trigger now creates temporary collider at the beginning of the attack
// +New collider is defined by the given range of the weapon
// +Swing weapons produce a wider collider horizontally, jab weapons get more distance forwards
//
// Ver. 0.10: 01/11/25: Thomas Rozon
// + Wrote an if statement for when the target is not null in use method and added the logic
//
// Ver. 0.11: 02/11/25: Thomas Rozon
// + Checks if the weapon holder is an enemy. Then only damages the player
// + Added null check for honkEntity when changing animation
//
// Ver. 0.12: 06/11/25: Michael Vogl
// + Removed the function to set the weapon origin/holder and migrated it to EquipItem
// + Removed argument to set weaponOrigin in OnJab, OnSwing and OnAllTheThings becuase we already had a local reference to it
//
// Ver 0.0.13: 06/11/2025: Felix Turgeon
// +Added ApplyDifficultyModifiers function to apply difficulty settings to weapon
//
// Ver 0.0.14: 08/11/2025: Felix Turgeon
// +removed ApplyDifficultyModifiers function
//
// Ver. 0.15: 10/11/25: Thomas Rozon
// + Added Debugging cube and commented out the target stuff
//
// Ver. 0.16: 23/11/2025: Samuel Hogan
// + added GetState function
//
// Ver. 0.17: 24/11/25: Michael Vogl
// + Trimmed unused variables according to the weapons and DamageData refactor
//
// Ver. 0.18: 26/11/25: Michael Vogl
// + Simplified weapon hit branching by removing redundant if statements
// + Radically optimized hit branching
// + Depricated UseAttack()
// + Rewrote state machine
// + Added cooling state
// - Replaced redundant public damageData and DamageData with Damage Data { get; set; }
// + Moved EWeaponState definition out of WeaponInstance
// + Weapon will now panic and refuse to work without a holder
//
// Ver. 0.19: 27/11/25: Thomas Rozon
// + Added check for if the weapon is on cooldown
//
// Ver  0.20: 29/11/2025: Felix Turgeon
// +Minor changes to merge into dev
//
// Ver  0.21: 29/01/2026: Filipe Botelho
// + Added override of animator and play weapon animation based on the state of the weapon
//
// Ver. 0.22: 03/02/2026: Filipe Botelho
// + added itemRarity to Data()
//
// Ver. 0.23: 02/09/2026: Michael Vogl
// - Implemented WeaponDefinition level overrides in Update and Init
//
// Ver. 0.24: 02/20/2026: Michael Vogl
// - Removed extraneous includes
// + Added public getter for the UsesWeaponOverrides boolean
//
// Ver  0.23: 08/02/2026: Filipe Botelho
// +Added a check in OnDirectAttack for objects with a IHealth interface
//
// Ver  0.24: 04/03/2026: Felix Turgeon
// +added aoe attack function
//
// Ver. 0.25: 09/03/2026: Felix Turgeon
// + added support for proper aoe Attacks
//
// Ver. 0.1.1: 27/02/2026: Samuel Hogan
// + Added AdjustParametersByRarity function which increases the damage, knockback, and stagger and decreases the cooldown based on rarity
//      + Common:   1x
//      + Uncommon: 1.2x
//      + Rare:     1.5x
//      + Epic:     2x
//      + Legendary:3x
// + Added RandomizeStats function which will increase or decrease damage, knockback, stagger, and cooldown randomly based on value passed in
//
// Ver. 0.1.2: 09/03/2026: Samuel Hogan
// - Removed cooldown decrease for the time being as it is currently non functional
//
// Ver. 0.1.3: 09/03/2026: Samuel Hogan
// + Changed OnDirectAttack() function's for each loop when checking attack hits to use "continue;" instead of "break;"
//
// Ver. 0.1.4: 10/03/2026: Samuel Hogan
// + Added call to display visual effect of hitbox in OnDirectAttack()
//
// Ver. 0.1.5: 21/03/2026: Felix Turgeon
// + Added some checks to skip cooldown phases if cooldown is set to zero as a temp workaround for enemy related bugs
//
// Ver. 0.1.6: 29/03/2026: Thomas Rozon
// + Added firingAngleOffest to OnFireProjectile
//
// Ver. 0.1.7: 30/03/2026: Thomas Rozon
// + Fixed how the firingAngleOffset works
// + Added a call to the animator in DontUseThis
//
// Ver. 0.1.8: 02/04/2026: Filipe Botelho
// + added a check for enemyobject in charging to ignore holdfire, used for raccoon gun
//
// Ver. 0.1.9: 03/04/2026: Felix Turgeon
// + Added swing effects to weapons
//
// Ver. 0.1.10: 06/04/2026: Samuel Hogan
// + RegenerateDamageData function now calls AdjustParametersByRarity

//An enum to track the state of the weapon
public enum EWeaponState
{
    Unknown,
    Resting,
    Charging,
    Attacking,
    Cooling,
    Switching
}
public struct SWeaponConfiguration
{
    public EWeaponType weaponType;
    public Vector3 weaponRange;
    public float weaponEquipTime;
    public float weaponCooldownTime;

    public float attackChargeTime;
    public SWeaponConfiguration(WeaponDefinition weaponDefinition)
    {
        weaponType = weaponDefinition.weaponType;
        weaponRange = weaponDefinition.weaponRange;
        weaponEquipTime = weaponDefinition.weaponEquipTime;
        weaponCooldownTime = weaponDefinition.weaponCooldownTime;

        attackChargeTime = weaponDefinition.attackChargeTime;
    }
}
//public struct SMeleeWeaponConfiguration
//{

//}
//public struct SRangedWeaponConfiguration
//{

//}
[JsonConverter(typeof(ItemInstanceJsonConverter))]
public class WeaponInstance : ItemInstance
{
    //////////////////////////////////////////////////////////
    ///                     Variables                      ///
    //////////////////////////////////////////////////////////
    //Owner
    public HonkInstance? weaponHolder = null;
    private bool usesWeaponDefinitionOverrides = false;
    public bool UsesWeaponDefinitionOverrides { get { return usesWeaponDefinitionOverrides; } }

    ///                 Variables - Animation           ///
    private const int UPPER_BODY_LAYER = 0;
    private const int LOWER_BODY_LAYER = 1;

    //Timing Data
    float chargeTimer;
    float equipTimer;
    float attackTimer;
    float cooldownTimer;

    EWeaponState weaponState;
    public EWeaponState WeaponState() { return weaponState; }
    GameObject weaponTarget;

    public Hand myHand = null;

    public DamageData DamageData;

    public Vector3? AoeWorldPosition;

    public WeaponDefinition myWeaponDefinition;

    //public SWeaponConfiguration myWeaponConfiguration;
    public float coolDownTime;

    bool isInitialized = false;

    //////////////////////////////////////////////////////////
    ///             Constructors & Overrides               ///
    //////////////////////////////////////////////////////////

    public new WeaponDefinition myDefinition
    {
        get => (WeaponDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }


    public WeaponInstance(WeaponDefinition weaponDefinition) : base(weaponDefinition)
    {
        Init(weaponDefinition);
    }

    /* Function to regenerate damageData */
    public void RegenerateDamageData()
    {
        DamageData = new DamageData(this);

        // adjust the weapon's stats based on rarity
        AdjustParametersByRarity();
    }

    /* Initialize the weapon using the provided definition
    * -Call base class constructors/inits
    * -Create damage data
    * -Set runtime state machine variables to their default values  */
    public void Init(WeaponDefinition weaponDefinition)
    {
        base.Init(weaponDefinition);

        myWeaponDefinition = weaponDefinition;

        //if (myWeaponConfiguration.Equals(default(SWeaponConfiguration)))
        //{
        //    myWeaponConfiguration = new SWeaponConfiguration(weaponDefinition);
        //}

        weaponState = EWeaponState.Resting;

        equipTimer = 0;
        chargeTimer = 0;
        cooldownTimer = 0;
        attackTimer = 0;

        usesWeaponDefinitionOverrides = weaponDefinition.OverrideWeaponBehavior();
    }

    /* Advance the state machine
     * -If there is no weaponHolder, panic and refuse to do anything
     * -Check to see if there are weapon definition overrides and execute tehm
     * -Update timers
     * -Advance states when appropriate                                 */
    override public void UpdateItem()
    {
        if (isDropped)
            return;

        if (weaponHolder == null)
        {
            weaponState = EWeaponState.Unknown;
            Debug.LogAssertion("WeaponHolder is null!");
            return;
        }

        myDefinition.weaponChargeAmount = Mathf.Clamp(myDefinition.weaponChargeAmount, 0f,100f);

        if (usesWeaponDefinitionOverrides)
        {
            myDefinition.OverrideUpdate(honkObject);
        }

        if(honkObject != null)
        {
            if (weaponHolder.honkObject.GetCurrentAnimation(0) == EAnimation.Attacking)
            {
                if (myDefinition.entityName == "Hockey Stick" || myDefinition.entityName == "Lacrosse Stick")
                {

                    (honkObject as WeaponObject).RotateTowardsOffhand(GameManager.Instance.GetPlayer.playerOffhand.transform);

                }
                else if (myDefinition.entityName == "Grabby Hand")
                {
                    (honkObject as WeaponObject).RotateForwards(GameManager.Instance.GetPlayer.transform);
                }
            }
            else
            {
                if (myDefinition.entityName == "Hockey Stick" 
                    || myDefinition.entityName == "Lacrosse Stick"
                    || myDefinition.entityName == "Grabby Hand")
                {
                    (honkObject as WeaponObject).ResetRotation();   
                }
            }

            /// zero-charge or attack time fix
            
            if (weaponHolder.honkObject.TryGetComponent<Animator>(out Animator myAnimator) && 
                weaponHolder.honkObject.GetCurrentAnimation(0) == EAnimation.Charging &&
                !usesWeaponDefinitionOverrides)
            {
                if (myAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.9f)
                {
                    weaponHolder.honkObject.Play(EAnimation.Attacking, UPPER_BODY_LAYER, true, true, 0.0f, 1, 0.5f);
                    weaponHolder.honkObject.Play(EAnimation.Attacking, LOWER_BODY_LAYER, true, true, 0.0f, 1, 0.5f);
                }
            }
        }



        switch (weaponState)
        {
            //Switching State - The weapon is being equipped/unequipped
            case EWeaponState.Switching:
                if (equipTimer >= myDefinition.weaponEquipTime) // TODO: use instance definition
                    SetState(EWeaponState.Resting);

                equipTimer += Time.deltaTime;

                break;

            //Resting State - The Weapon is idle
            case EWeaponState.Resting:
                break;

            //Charging State - The Weapon is preparing to attack
            case EWeaponState.Charging:

                if (usesWeaponDefinitionOverrides && !weaponHolder.honkObject.TryGetComponent<EnemyObject>(out EnemyObject enemyObject))
                {
                    if (PlayerObject.playerObjectInstance.HoldingFire)
                    {
                        ///
                    }
                    else if (PlayerObject.playerObjectInstance.HoldFireReleased)
                    {
                        SetState(EWeaponState.Attacking);
                        break;
                    }
                }
                else if (chargeTimer >= myDefinition.attackChargeTime) // TODO: use instance definition
                    SetState(EWeaponState.Attacking);

                chargeTimer += Time.deltaTime;

                break;

            case EWeaponState.Attacking:
                if (weaponHolder.honkObject.GetCurrentAnimation(0) != EAnimation.Attacking)
                {
                    
                }
                if (attackTimer >= DamageData.attackDuration)
                {   

                    if (myDefinition.weaponCooldownTime <= 0.0f)
                    {
                        SetState(EWeaponState.Resting);
                    }
                    else
                    {
                        SetState(EWeaponState.Cooling);
                    }
                }
                attackTimer += Time.deltaTime;
                break;

            case EWeaponState.Cooling:
                if (cooldownTimer >= myDefinition.weaponCooldownTime) // TODO: use instance definition
                    SetState(EWeaponState.Resting);

            
                cooldownTimer += Time.deltaTime;
                break;

            case EWeaponState.Unknown:
                break;
        }
    }


    /* Override to get a copy of this Instance's data */
    public override ItemInstance Data()
    {
        int bp = 1;
        return new WeaponInstance(this.myDefinition as WeaponDefinition)
        {
            myDefinition = this.myDefinition,
            itemDurability = this.itemDurability,
            itemType = (EItemType)this.itemType,
            itemRarity = this.itemRarity,
            weaponState = this.weaponState,
            DamageData = this.DamageData,
            weaponHolder = this.weaponHolder,
            chargeTimer = this.chargeTimer,
            equipTimer = this.equipTimer,
            attackTimer = this.attackTimer,
        };
    }

    /* Sets the state of the weapon
     * -Make sure that we're not setting to the same state
     * -Execute code which needs to proc once upon state change
     * -Reset all timers
     * -Skip charge and cooldown timers when appropriate        */
    void SetState(EWeaponState newState)
    {
        if (isDropped)
            return;

        if (weaponHolder == null)
        {
            Debug.LogError("SetState used while weaponHolder is null");
            return;
        }

        if (weaponState == newState)
            return;

        //Override animator with weapon animator
        weaponHolder.honkObject.OverrideAnimatorController(myDefinition.AnimatorOverride);
        //play animation based on current state
       
        switch (newState)
        {
            case EWeaponState.Switching:
                break;

            case EWeaponState.Resting:
                //(honkObject as WeaponObject).StopWeaponEffect(myDefinition.weaponType);
                break;

            case EWeaponState.Charging:
                if (usesWeaponDefinitionOverrides)
                {
                    weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), newState)), UPPER_BODY_LAYER, true, true, 0.0f, 1, 10.0f);
                    weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), newState)), LOWER_BODY_LAYER, true, false, 0.0f, 1, 0.5f);
                }
                else
                {
                    weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), newState)), UPPER_BODY_LAYER, true, true, 0.0f, 1, 0.5f);
                    weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), newState)), LOWER_BODY_LAYER, true, false, 0.0f, 1, 0.5f);
                }


                break;
            case EWeaponState.Attacking:
                if (usesWeaponDefinitionOverrides)
                {
                    weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), newState)), UPPER_BODY_LAYER, true, true,0.2f,1,1);//TODO this is hadcoded to lock for 1 sec, find better way in the future
                }
                else
                {
                    weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), newState)), UPPER_BODY_LAYER, true, false,0.2f,1,2);//TODO this is hadcoded to lock for 1 sec, find better way in the future
                }
                //weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), newState)), LOWER_BODY_LAYER);

                (honkObject as WeaponObject).PlayWeaponEffect(myDefinition.weaponType, myDefinition.attackDuration);
                myHand?.PlayWeaponEffect(myDefinition.weaponType, myDefinition.attackDuration);
                switch (myDefinition.weaponType) // TODO: use instance definition
                {

                    case EWeaponType.Jab:
                    case EWeaponType.Swing:
                        OnDirectAttack();
                        break;
                    case EWeaponType.Ranged:
                        OnFireProjectile();
                        break;
                        case EWeaponType.AOE:
                        OnAOEAttack();
                        break;
                    case EWeaponType.Unknown:
                    default:
                        break;
                }

                break;

            case EWeaponState.Cooling:

                break;
        }

        weaponState = newState;

        equipTimer = 0;
        chargeTimer = 0;
        cooldownTimer = 0;
        attackTimer = 0;
    }

    private void OnAOEAttack()
    {
        //spawn a sphere collider at this location and set things up to hurt 
        //ideally the collider stays alive for the attack duration
        Collider[] hitObject = null;
        Vector3 attackPoint;
        if (AoeWorldPosition != null)
        {
            attackPoint = AoeWorldPosition.Value;
            AoeWorldPosition = null;
        }
        else
        if (!myHand)
        {
            attackPoint = weaponHolder.honkObject.transform.position;
        }
        else
        {
            attackPoint = myHand.transform.position +
               (myHand.transform.forward * myDefinition.weaponRange.z * 0.5f);
        }

        if(honkObject is WeaponObject wO)
        {
            wO.TriggerAoeAttack(attackPoint);
        }
        else
        {
            Debug.LogWarning("AOE ATTACK ATTEMPTED, BUT NO WEAPON OBJECT FOUND");
        }

        //hitObject = Physics.OverlapSphere(attackPoint, myDefinition.AOERadius);
        //if (hitObject == null) return;

        //foreach (Collider hit in hitObject)
        //{
        //    if (hit.gameObject == weaponHolder.honkObject.gameObject)
        //        continue;

        //    //preventing enemies from damaging each other
        //    if (hit.gameObject.GetComponent<HonkObject>() is EnemyObject && weaponHolder.honkObject is EnemyObject) continue;

        //    if (hit.gameObject.TryGetComponent<HonkObject>(out HonkObject honkObject))
        //    {
        //        honkObject.honkEntity.ReceiveAttack(DamageData);
        //    }
        //    else if (hit.gameObject.TryGetComponent<IHealth>(out IHealth damageObject))
        //    {
        //        damageObject.ReceiveAttack(DamageData);
        //    }
        //}
    }

    /* Attempt to use the weapon
     * -Make sure that we're not setting the state to charging while already attacking  */
    public override void Use(GameObject target = null)
    {
        if (isDropped)
            return;

        if (weaponHolder == null)
        {
            Debug.LogError("WeaponInstance used when weaponHolder is null");
            return;
        }

        if (weaponState == EWeaponState.Attacking)
            return;
        else if (weaponState == EWeaponState.Cooling)
            return;

        weaponTarget = target;
        SetState(EWeaponState.Charging);
    }

    /* Attacks directly using a swing or jab 
     * -We need to decide if we're going to keep swing and jab, or just make it all a direct attack
     *     -For all practical intents and purposes, they are the same attack
     *     -Attack area is now set by a Vector3 and not the halfExtents since those would change during animations
     *     -AIMEE: We could sort the list of hitObjects by X position relative to the player (left to right),
     *             then go through them in that order with a delay if we want to stagger attacks according to 
     *             animated weapon position.                                                                        */
    public bool OnDirectAttack(bool useOverideBypass = false, bool defaultSound = true)
    {
        if (!useOverideBypass && myDefinition.OverrideWeaponBehavior())
        {
            myDefinition.Fire(honkObject, myDefinition, this);
            return false;
        }

        Collider[] hitObject = null;
        bool hasHit = false;



        Vector3 attackPoint;
        //Calculate the origin of the attack hitbox

        if (myDefinition.IgnoreHandPosition)
        {
            attackPoint = weaponHolder.honkObject.transform.position + weaponHolder.honkObject.transform.forward;
        }
        else if (!myHand)
        {
            attackPoint = weaponHolder.honkObject.transform.position +
                (weaponHolder.honkObject.transform.forward * myDefinition.weaponRange.z * 0.5f);
        }
        else
        {
            attackPoint = myHand.transform.position +
                (myHand.transform.forward * myDefinition.weaponRange.z * 0.5f);
        }

        attackPoint.y = weaponHolder.honkObject.transform.position.y;


        //Check for the attack
        hitObject = Physics.OverlapBox(attackPoint, myDefinition.weaponRange / 2, weaponHolder.honkObject.transform.rotation);

        //Draw debug if needed
        if ((DamageData.attackOrigin.honkObject as WeaponObject).gizmosEnabled)
        {
            DrawAttackDebug(attackPoint, myDefinition.weaponRange, hitObject);
            (DamageData.attackOrigin.honkObject as WeaponObject).DebugAttackHitbox(myDefinition.weaponRange, attackPoint, weaponHolder.honkObject.transform.rotation);
        }

        HitboxEffectController hitboxEffect = weaponHolder.honkObject.gameObject.GetComponent<HitboxEffectController>();

        if(hitboxEffect != null)
        {
            hitboxEffect.TriggerEffect(myDefinition.attackDuration, myDefinition.weaponRange, attackPoint);
        }

        if (hitObject == null)
            return false;

        bool didHit = false;

        //Calculate damage
        DamageData calculatedDamageData = DamageData;
        if (myDefinition.OverrideWeaponBehavior())
        {
            calculatedDamageData += myDefinition.damageDataModifiers;
        }

        //Returns all colliders in range, we filter for hit entities and send damage data
        foreach (Collider hit in hitObject)
        {
            if (hit.gameObject == weaponHolder.honkObject.gameObject)
                continue;

            if (hit.gameObject.GetComponent<RabbitGroup>() != null)
                continue;

            //preventing enemies from damaging each other
            if (hit.gameObject.GetComponent<HonkObject>() is EnemyObject && weaponHolder.honkObject is EnemyObject)
            {
                continue;
            }

            else
            {
                if (DamageData.attackOrigin.weaponHolder == null) { Debug.LogError("null"); }

                if (hit.gameObject.TryGetComponent<HonkObject>(out HonkObject honkObject))
                {
                    honkObject.honkEntity.ReceiveAttack(calculatedDamageData);
                    didHit = true;
                }
                else if (hit.gameObject.TryGetComponent<IHealth>(out IHealth damageObject))
                {
                    damageObject.ReceiveAttack(DamageData);
                    didHit = true;
                }

                if (defaultSound)
                {
                    AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(myDefinition.audioEntity, myDefinition.audioAction));
                }

                hasHit = true;
            }
        }

        if (!hasHit && defaultSound)
        {
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Miss));
        }

        return didHit;
    }

    public EWeaponState GetState()
    {
        return weaponState;
    }

    public void DontUseThis(float firingAngleOffset = 0)
    {
        OnFireProjectile(firingAngleOffset);

        weaponHolder.honkObject.OverrideAnimatorController(myDefinition.AnimatorOverride);
        weaponHolder.honkObject.Play(EAnimation.Attacking, UPPER_BODY_LAYER, true, true, 0.2f, 1, 1);        
    }
    
    /* Instantiates a projectile
     * -Get the forward vector of the weapon holder
     * -Get the position of the weapon holder           */
    void OnFireProjectile(float firingAngleOffset = 0)
    {
        if (myDefinition.OverrideWeaponBehavior())
        {
            myDefinition.Fire(honkObject, myDefinition, this);
        }
        else
        {
            RangedProjectile firedProjectile = GameObject.Instantiate(
                myDefinition.projectilePrefab,
                (honkObject as WeaponObject).firePosition.position,
                (honkObject as WeaponObject).firePosition.rotation
            ).GetComponent<RangedProjectile>();

            Vector3 projectileDirection = honkObject.transform.forward;
            float angle = Mathf.Atan2(projectileDirection.x, projectileDirection.z) + firingAngleOffset * Mathf.Deg2Rad;
            Vector3 velocity = new Vector3(Mathf.Sin(angle), myDefinition.projectileFiringAngle, Mathf.Cos(angle));

            firedProjectile.Init(this, velocity * myDefinition.projectileSpeed);

            if (myDefinition.projectileFireParticle)
                GameObject.Instantiate(myDefinition.projectileFireParticle, (honkObject as WeaponObject).firePosition.position, (honkObject as WeaponObject).firePosition.rotation);
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(myDefinition.audioEntity, myDefinition.audioAction));
        }
    }

    /* Drop this item into the world */
    override public ItemObject Spawn(bool dropped = true)
    {
        WeaponObject newWeaponObject = GameObject.Instantiate(myDefinition.prefab).GetComponent<WeaponObject>();

        if (dropped)
            this.RegenerateDamageData();

        newWeaponObject.Init(this);

        newWeaponObject.honkEntity = this;
        this.honkObject = newWeaponObject;
        honkObject = newWeaponObject;

        this.DamageData.attackOrigin = newWeaponObject.honkEntity;

        return newWeaponObject as ItemObject;
    }

    /* Utility function to draw the debug bounds of the attack */
    void DrawAttackDebug(Vector3 attackPoint, Vector3 halfExtents, Collider[] hitObject)
    {
        //Debug Lines- forward range
        Vector3 leftSide = attackPoint - (weaponHolder.honkObject.transform.forward * myDefinition.weaponRange.x * 0.5f);
        Vector3 rightSide = attackPoint + (weaponHolder.honkObject.transform.forward * myDefinition.weaponRange.x * 0.5f);
        Debug.DrawLine(leftSide, rightSide, Color.red, 5.0f);

        //Debug Lines- sideways range
        leftSide = attackPoint - (weaponHolder.honkObject.transform.right * halfExtents.x);
        rightSide = attackPoint + (weaponHolder.honkObject.transform.right * halfExtents.x);
        Debug.DrawLine(leftSide, rightSide, Color.blue, 5.0f);

        if (weaponTarget)
        {
            Vector3 attackDirection = weaponTarget.transform.position - attackPoint;
            attackDirection.Normalize();
            Vector3 attackEndPoint = attackDirection * myDefinition.weaponRange.z;
            attackEndPoint += attackPoint;
            halfExtents.y = attackEndPoint.magnitude * 0.5f;

            hitObject = Physics.OverlapBox(attackPoint, halfExtents, weaponHolder.honkObject.transform.rotation);
            //Debug.DrawLine(attackPoint, attackEndPoint, Color.white, 15.0f);

            if ((DamageData.attackOrigin.honkObject as WeaponObject).gizmosEnabled)
            {
                (DamageData.attackOrigin.honkObject as WeaponObject).DebugAttackHitbox(halfExtents, attackPoint, weaponHolder.honkObject.transform.rotation);
            }
        }

        //else
        {
            hitObject = Physics.OverlapBox(attackPoint, halfExtents, weaponHolder.honkObject.transform.rotation);
            //Debug.DrawLine(attackPoint, halfExtents);

            if ((DamageData.attackOrigin.honkObject as WeaponObject).gizmosEnabled)
            {
                (DamageData.attackOrigin.honkObject as WeaponObject).DebugAttackHitbox(halfExtents, attackPoint, weaponHolder.honkObject.transform.rotation);
            }
        }
    }

    public void AdjustParametersByRarity()
    {
        float modifier = 1.0f;

        switch (this.Data().itemRarity)
        {
            case EItemRarity.None:
            case EItemRarity.Common:
                {
                    break;
                }
            case EItemRarity.Uncommon:
                {
                    modifier = 1.2f;
                    break;
                }
            case EItemRarity.Rare:
                {
                    modifier = 1.5f;
                    break;
                }
            case EItemRarity.Epic:
                {
                    modifier = 2.0f;
                    break;
                }
            case EItemRarity.Legendary:
                {
                    modifier = 3.0f;
                    break;
                }
        }

        DamageData.attackDamage =       (int)(DamageData.attackDamage * modifier);
        DamageData.attackKnockback =    (int)(DamageData.attackKnockback * modifier);
        DamageData.attackStagger =      (int)(DamageData.attackStagger * modifier);

        //myWeaponConfiguration.weaponCooldownTime = myDefinition.weaponCooldownTime * (1.0f / (modifier * modifier * modifier * modifier * 10));
        //int rounded = (int)(myWeaponConfiguration.weaponCooldownTime * 100);
        //myDefinition.weaponCooldownTime = rounded;

        return;
    }

    public static DamageData StaticAdjustParametersByRarity(EItemRarity rarity, DamageData dd)
    {
        float modifier = 1.0f;

        switch (rarity)
        {
            case EItemRarity.None:
            case EItemRarity.Common:
                {
                    break;
                }
            case EItemRarity.Uncommon:
                {
                    modifier = 1.2f;
                    break;
                }
            case EItemRarity.Rare:
                {
                    modifier = 1.5f;
                    break;
                }
            case EItemRarity.Epic:
                {
                    modifier = 2.0f;
                    break;
                }
            case EItemRarity.Legendary:
                {
                    modifier = 3.0f;
                    break;
                }
        }

        dd.attackDamage = (int)(dd.attackDamage * modifier);
        dd.attackKnockback = (int)(dd.attackKnockback * modifier);
        dd.attackStagger = (int)(dd.attackStagger * modifier);

        //myWeaponConfiguration.weaponCooldownTime = myDefinition.weaponCooldownTime * (1.0f / (modifier * modifier * modifier * modifier * 10));
        //int rounded = (int)(myWeaponConfiguration.weaponCooldownTime * 100);
        //myDefinition.weaponCooldownTime = rounded;

        return dd;
    }


    public void RandomizeStats(float variancePercent)
    {

        DamageData.attackDamage =       (int)(DamageData.attackDamage       * (1 + UnityEngine.Random.Range(-variancePercent, variancePercent)));
        DamageData.attackKnockback =    (int)(DamageData.attackKnockback    * (1 + UnityEngine.Random.Range(-variancePercent, variancePercent)));
        DamageData.attackStagger =      (int)(DamageData.attackStagger      * (1 + UnityEngine.Random.Range(-variancePercent, variancePercent)));

        //myWeaponConfiguration.weaponCooldownTime = myDefinition.weaponCooldownTime * (1.0f / (1 + UnityEngine.Random.Range(-variancePercent, variancePercent)));
        //int rounded = (int)(myWeaponConfiguration.weaponCooldownTime * 100);
        //myDefinition.weaponCooldownTime = rounded;

        return;
    }
}