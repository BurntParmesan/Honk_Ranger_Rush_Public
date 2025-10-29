using ItemsGeneric;
using PrimordialInterfaces;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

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
// +Changed E_WeaponRangeType to EWeaponRangeType
// +Added call to SetState to actually change the state
// +Changed E_WeaponState to EWeaponState
//
// Ver. 0.07: 23/10/2025: Michael Vogl
// +Wrote imlpementation of damage animation
//
// Ver. 0.08: 27/10/2025: Michael Vogl
// +Fixed constructor of WeaponInstance to match initialization of other derived instance classes
// +Removed attack animation attack call
public class WeaponInstance : ItemInstance
{
    public new WeaponDefinition myDefinition
    {
        get => (WeaponDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

    public enum EWeaponState
    {
        unknown = 0,
        Charging = 1,
        Attacking = 2,
        Resting = 3,    // Equipped but not attacking   
        Switching = 4
    }

    public override ItemInstance Data()
    {
        return new WeaponInstance(this.myDefinition as WeaponDefinition)
        {
            myDefinition = this.myDefinition,
            itemDurability = this.itemDurability,
            itemType = (EItemType)this.itemType,
            state = this.state,
            damageData = this.damageData,
            currentAttackData = this.currentAttackData,
            projectile = this.projectile,
            weaponHolder = this.weaponHolder,
            chargeTimeLength = this.chargeTimeLength,
            chargeTimer = this.chargeTimer,
            switchTimer = this.switchTimer,
            attackTimer = this.attackTimer,
            startTransform = this.startTransform,
            endTransform = this.endTransform,
            jabAnimationCurve = this.jabAnimationCurve,
            animationAttack = this.animationAttack,
            animationIdle = this.animationIdle
            //Owner = this.Owner
        };
    }

    EWeaponState state;
    bool attackTriggered = false;

    // Weapon definition parameters
    [SerializeField]
    public WeaponDefinition weaponDefinition { get { return base.myDefinition as WeaponDefinition; } }
    DamageData damageData;
    DamageData currentAttackData;

    RangedProjectile projectile;

    //Owner
    public HonkInstance weaponHolder;

    //Timing Data
    float chargeTimeLength;
    float chargeTimer;
    float switchTimer;
    float attackTimer;

    public DamageData DamageData { get { return damageData; } }

    //Movement data for animating the weapon forward
    Transform startTransform;
    Transform endTransform;
    AnimationCurve jabAnimationCurve;
    public AnimationClip animationAttack;
    public AnimationClip animationIdle;

    //TEST BOOL
    bool alreadyExists = false;

    public void RunWhenNewObject()
    {
        if (alreadyExists)
        {
            Debug.Log("I'm an existing interface!");
        }
        else
        {
            Debug.Log("I'm a new interface!");
            alreadyExists = true;
        }
    }

    //Constructor
    public WeaponInstance(WeaponDefinition itemDefinition) : base(itemDefinition)
    {
        Init(weaponDefinition);
    }

    public void Init(WeaponDefinition definition)
    {
        base.Init(definition);

        damageData = new DamageData(this);
        switchTimer = 0;
        chargeTimer = 0;
        state = EWeaponState.Resting;

        jabAnimationCurve = AnimationCurve.EaseInOut(0, 0, myDefinition.duration, 0);
        jabAnimationCurve.AddKey(myDefinition.duration / 2, myDefinition.rangeLength);

        base.itemType = ItemsGeneric.EItemType.Weapon;

        RunWhenNewObject();
        //animationAttack.SetCurve("AxeWeapon", typeof(Transform), "Position.x", jabAnimationCurve);
    }

    override public void UpdateItem()
    {
        //Debug.Log("Update");
        if (state == EWeaponState.Resting)
        {
            //Debug.Log("Rest");
            if (attackTriggered)
            {
                SetState(EWeaponState.Charging);
            }
        }
        else if (state == EWeaponState.Charging)
        {
            //Skip straight to attack for noncharging weapons
            if (chargeTimeLength == 0)
            {
                SetState(EWeaponState.Attacking);
            }

            chargeTimer += Time.deltaTime;
            if (chargeTimer >= chargeTimeLength)
            {
                chargeTimer = 0;
                SetState(EWeaponState.Attacking);
            }
        }
        else if (state == EWeaponState.Attacking)
        {
            if (DamageData.rangeType == EWeaponRangeType.Jab)
            {
                OnJab(weaponHolder);
            }
            else if (DamageData.rangeType == EWeaponRangeType.Swing)
            {
                OnSwing(weaponHolder);
            }
            else if (DamageData.rangeType == EWeaponRangeType.Ranged)
            {
                OnFire(weaponHolder);
            }

            
        }
        else if (state == EWeaponState.Switching)
        {
            switchTimer += Time.deltaTime;
            if (switchTimer >= weaponDefinition.switchingDelay)
            {
                SetState(EWeaponState.Attacking);
            }
        }
    }


    // Put anything that needs to proc ONCE when the state changes here
    public void SetState(EWeaponState newState)
    {
        if (state != newState)
        {
            state = newState;
        }
        else
        {
            return;
        }


        if (newState == EWeaponState.Charging)
        {
            Debug.Log("Setstate Charging");
            attackTriggered = false;
            chargeTimer = 0;
            //TODO: charging animation
            honkObject.myAnimator.SetBool("Charging", true);

        }
        else if (newState == EWeaponState.Attacking)
        {
            Debug.Log("Setstate Attacking");
            currentAttackData = damageData.CreateCopy();
            if (honkObject)
            {
                //deciding where the attack needs to end up before it starts
                Vector3 aimVector = weaponHolder.honkObject.transform.forward;

                if (myDefinition.weaponRangeType == EWeaponRangeType.Swing)
                {
                    // start 30deg rotated left, end 30deg rotated right
                    startTransform = honkObject.transform;
                    endTransform = startTransform;
                    startTransform.RotateAround(weaponHolder.honkObject.transform.position, Vector3.up, 30);
                    endTransform.RotateAround(weaponHolder.honkObject.transform.position, Vector3.up, -30);
                    //end transform 
                }
                else if (myDefinition.weaponRangeType == EWeaponRangeType.Jab)
                {
                    startTransform = honkObject.transform;
                    endTransform = startTransform;
                    endTransform.position += aimVector * myDefinition.rangeLength;
                }
            }

            attackTimer = 0;
            //TODO: trigger attack animation
            honkObject.myAnimator.SetBool("Charging", false);
            honkObject.myAnimator.SetTrigger("Attacking");
        }
        else if (newState == EWeaponState.Resting)
        {
            Debug.Log("Setstate Resting");
            //TODO: disable attack anim
            //TODO: Reset position to
        }
        else if (newState == EWeaponState.Switching)
        {
            Debug.Log("Setstate Switching");
            switchTimer = 0;
            honkObject.myAnimator.SetTrigger("switching");
        }
        //state = newState;
    }

    public override void Use(GameObject target = null)
    {
        Debug.Log("Use()");
        attackTriggered = true;
    }

    public void AssignWeaponHolder(HonkInstance honkInstance)
    {
        weaponHolder = honkInstance;
    }

    //Function for swing melee
    public void OnSwing(HonkInstance weaponHolder)
    {
        if (isAttackDone()) { return; }
        //lerp position and rotation around holder position
        //start in front of player rotated ~30deg left, swing to 30deg right over
        //course of attack.
        /*Quaternion currentRotation = honkObject.transform.rotation;
        currentRotation = Quaternion.Lerp(startTransform.rotation, endTransform.rotation, Time.deltaTime/myDefinition.duration);
        honkObject.transform.rotation = currentRotation;

        Vector3 currentPosition = honkObject.transform.position;
        currentPosition = Vector3.Lerp(startTransform.position, endTransform.position, Time.deltaTime/myDefinition.duration);
        honkObject.transform.position = currentPosition;*/
    }

    //Function for jab melee
    public void OnJab(HonkInstance weaponHolder)
    {
        if (isAttackDone()) { return; }

        // Collider based attack implementation
        // collider itself takes care of damage w onhit, this just 
        // moves the weapon forward.

        if (honkObject)
        {
            Vector3 weaponPosition = honkObject.transform.position;
            //Quaternion weaponRotation = honkObject.transform.rotation;
            Vector3 aimVector = weaponHolder.honkObject.transform.forward;

            jabAnimationCurve.Evaluate(attackTimer);
            
            // If in first half of attack, move forward
            if (attackTimer < (myDefinition.duration * 0.5))
            {
                weaponPosition = Vector3.Lerp(startTransform.position, endTransform.position, Time.deltaTime / ( myDefinition.duration * 0.5f ));
                honkObject.transform.position = weaponPosition;
            }
            else
            {
                weaponPosition = Vector3.Lerp(startTransform.position, endTransform.position, Time.deltaTime / (myDefinition.duration * 0.5f));
                honkObject.transform.position = weaponPosition;
            }
        }
    }

    public void OnFire(HonkInstance weaponHolder)
    {
        if (isAttackDone()) { return; }

        if (DamageData.rangeType == EWeaponRangeType.Ranged)
        {
            Vector3 holderForward = weaponHolder.honkObject.transform.forward;
            Vector3 holderPosition = weaponHolder.honkObject.transform.position;
            //RangedProjectile firedProjectile = new RangedProjectile(weaponHolder.transform.forward, attackDuration, damagePerHit);
            GameObject firedProjectile = GameObject.Instantiate(weaponDefinition.ammoPrefab, holderPosition, weaponHolder.honkObject.transform.rotation);
            firedProjectile.GetComponent<RangedProjectile>().Init(this);
        }
    }

    public bool isAttackDone()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= weaponDefinition.duration)
        {
            SetState(EWeaponState.Resting);
            attackTimer = 0;    
            return true;
        }
        else
        {
            return false;
        }
    }

    public void OnHitTarget(HonkEntity hitTarget)
    {
        if (state == EWeaponState.Attacking)
        {
            hitTarget.ReceiveAttack(currentAttackData);
        }
    }
}