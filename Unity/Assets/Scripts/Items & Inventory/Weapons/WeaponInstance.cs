using ItemsGeneric;
using PrimordialInterfaces;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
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
// Ver. 0.13: 10/11/25: Thomas Rozon
// + Added Debugging cube and commented out the target stuff

public class WeaponInstance : ItemInstance
{
    public new WeaponDefinition myDefinition
    {
        get => (WeaponDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

    override public ItemObject Spawn()
    {
        WeaponObject newWeaponObject = GameObject.Instantiate(myDefinition.prefab).GetComponent<WeaponObject>();

        newWeaponObject.Init(this);

        newWeaponObject.honkEntity = this;
        this.honkObject = newWeaponObject;

        this.damageData.attackOrigin.honkObject = newWeaponObject;

        return newWeaponObject;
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
        };
    }

    EWeaponState state;
    bool attackTriggered = false;

    // Weapon definition parameters
    [SerializeField]
    public WeaponDefinition weaponDefinition { get { return base.myDefinition as WeaponDefinition; } }
    public DamageData damageData;

    RangedProjectile projectile;

    //Owner
    public HonkInstance weaponHolder;

    //Timing Data
    float chargeTimeLength;
    float chargeTimer;
    float switchTimer;
    float attackTimer;

    public DamageData DamageData { get { return damageData; } set { damageData = value; } }

    //Movement data for animating the weapon forward
    Transform startTransform;
    Transform endTransform;
    AnimationCurve jabAnimationCurve;
    public AnimationClip animationAttack;
    public AnimationClip animationIdle;

    //TEST BOOL
    bool alreadyExists = false;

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
                OnJab();
            }
            else if (DamageData.rangeType == EWeaponRangeType.Swing)
            {
                OnSwing();
            }
            else if (DamageData.rangeType == EWeaponRangeType.Ranged)
            {
                OnFire();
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
            //Debug.Log("Setstate Charging");
            attackTriggered = false;
            chargeTimer = 0;
            //TODO: charging animation
            honkObject.myAnimator.SetBool("Charging", true);

        }
        else if (newState == EWeaponState.Attacking)
        {
            //Debug.Log("Setstate Attacking");
            damageData.attackOrigin = this;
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
            if (honkObject)
            {
                honkObject.myAnimator.SetBool("Charging", false);
                honkObject.myAnimator.SetTrigger("Attacking");
            }
        }
        else if (newState == EWeaponState.Resting)
        {
            //Debug.Log("Setstate Resting");
            //TODO: disable attack anim
            //TODO: Reset position to
        }
        else if (newState == EWeaponState.Switching)
        {
            //Debug.Log("Setstate Switching");
            switchTimer = 0;
            honkObject.myAnimator.SetTrigger("switching");
        }
        //state = newState;
    }

    public void UseWeapon(Vector3 colliderSize)
    {
        Collider[] hitObject = null;

        //Center of attack checkbox
        Vector3 attackPoint = weaponHolder.honkObject.transform.position +
            (weaponHolder.honkObject.transform.forward * colliderSize.z * 0.5f);

        Vector3 halfExtents = colliderSize / 2;

        hitObject = Physics.OverlapBox(attackPoint, halfExtents, weaponHolder.honkObject.transform.rotation);

        if ((damageData.attackOrigin.honkObject as WeaponObject).gizmosEnabled)
        {
            (damageData.attackOrigin.honkObject as WeaponObject).DebugAttackHitbox(halfExtents, attackPoint, weaponHolder.honkObject.transform.rotation);
        }

        if (hitObject == null) { return; }

        HonkObject? validHit = null;

        //Returns all colliders in range, we filter for hit entities and send damage data
        foreach (Collider hit in hitObject)
        {
            if (hit.gameObject != weaponHolder.honkObject.gameObject)
            {
                if (hit.gameObject == this.honkObject)
                {
                    continue;
                }

                validHit = hit.gameObject.GetComponent<HonkObject>();

                if (validHit && weaponHolder.honkObject.honkEntity is EnemyInstance)
                {
                    if (validHit.honkEntity is PlayerInstance)
                    {
                        validHit.honkEntity.ReceiveAttack(damageData);
                    }
                }

                else if (validHit)
                {
                    validHit.honkEntity.ReceiveAttack(damageData);
                }
            }
        }
    }

    public override void Use(GameObject target = null)
    {
        //Debug.Log("Use()");
        attackTriggered = true;

        //Checks temporary collider space in the area of the attack if not ranged
        if (myDefinition.weaponRangeType != EWeaponRangeType.Ranged)
        {
            Collider[] hitObject = null;

            //Center of attack checkbox
            Vector3 attackPoint = weaponHolder.honkObject.transform.position +
                (weaponHolder.honkObject.transform.forward * weaponDefinition.rangeLength * 0.5f);

            Vector3 halfExtents = new Vector3(
                weaponHolder.honkObject.GetComponent<MeshRenderer>().bounds.extents.x * 0.5f,
                myDefinition.rangeLength * 0.5f,
                weaponHolder.honkObject.GetComponent<MeshRenderer>().bounds.extents.z * 0.5f);

            // hitbox is wider than it is long on swinging attacks
            if (myDefinition.weaponRangeType == EWeaponRangeType.Swing)
            {
                halfExtents.x = myDefinition.rangeLength;
            }

            //Debug Lines- forward range
            //Vector3 leftSide = attackPoint - (weaponHolder.honkObject.transform.forward * myDefinition.rangeLength * 0.5f);
            //Vector3 rightSide = attackPoint + (weaponHolder.honkObject.transform.forward * myDefinition.rangeLength * 0.5f);
            //Debug.DrawLine(leftSide, rightSide, Color.red, 5.0f);

            //Debug Lines- sideways range
            //leftSide = attackPoint - (weaponHolder.honkObject.transform.right * halfExtents.x);
            //rightSide = attackPoint + (weaponHolder.honkObject.transform.right * halfExtents.x);
            //Debug.DrawLine(leftSide, rightSide, Color.blue, 5.0f);

            //if (target)
            //{
            //    Vector3 attackDirection = target.transform.position - attackPoint;
            //    attackDirection.Normalize();
            //    Vector3 attackEndPoint = attackDirection * weaponDefinition.rangeLength;
            //    attackEndPoint += attackPoint;
            //    halfExtents.y = attackEndPoint.magnitude * 0.5f;

            //    hitObject = Physics.OverlapBox(attackPoint, halfExtents, weaponHolder.honkObject.transform.rotation);
            //    //Debug.DrawLine(attackPoint, attackEndPoint, Color.white, 15.0f);

            //    if ((damageData.attackOrigin.honkObject as WeaponObject).gizmosEnabled)
            //    {
            //        (damageData.attackOrigin.honkObject as WeaponObject).DebugAttackHitbox(halfExtents, attackPoint, weaponHolder.honkObject.transform.rotation);
            //    }
            //}

            //else
            {
                hitObject = Physics.OverlapBox(attackPoint, halfExtents, weaponHolder.honkObject.transform.rotation);
                //Debug.DrawLine(attackPoint, halfExtents);

                if ((damageData.attackOrigin.honkObject as WeaponObject).gizmosEnabled)
                {
                    (damageData.attackOrigin.honkObject as WeaponObject).DebugAttackHitbox(halfExtents, attackPoint, weaponHolder.honkObject.transform.rotation);
                }
            }
            

            if (hitObject == null) { return; }

            HonkObject? validHit = null;

            //Returns all colliders in range, we filter for hit entities and send damage data
            foreach (Collider hit in hitObject)
            {
                if (hit.gameObject != weaponHolder.honkObject.gameObject)
                {
                    if(hit.gameObject == this.honkObject)
                    {
                        continue;
                    }

                    validHit = hit.gameObject.GetComponent<HonkObject>();

                    if(validHit && weaponHolder.honkObject.honkEntity is EnemyInstance)
                    {
                        if(validHit.honkEntity is PlayerInstance)
                        {
                            validHit.honkEntity.ReceiveAttack(damageData);
                        }
                    }
                    
                    else if (validHit)
                    {
                        validHit.honkEntity.ReceiveAttack(damageData);
                    }
                }
            }
        }
    }

    //Function for swing melee
    public void OnSwing()
    {
        if (isAttackDone()) { return; }
    }

    //Function for jab melee
    public void OnJab()
    {
        if (isAttackDone()) { return; }

        // Temporary animation for jab weapons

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

    public void OnFire()
    {
        if (isAttackDone()) { return; }
        //Create ranged projectile that inherits weapon's data
        if (DamageData.rangeType == EWeaponRangeType.Ranged)
        {
            Vector3 holderForward = weaponHolder.honkObject.transform.forward;
            Vector3 holderPosition = weaponHolder.honkObject.transform.position;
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

}