using PrimordialInterfaces;
using ItemsGeneric;
using UnityEngine;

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

    EWeaponState state;
    bool attackTriggered = false;

    // Weapon definition parameters
    [SerializeField]
    public WeaponDefinition weaponDefinition { get { return base.myDefinition as WeaponDefinition; } }
    DamageData damageData;

    RangedProjectile projectile;

    //Owner
    public HonkInstance weaponHolder;

    //Timing Data
    float chargeTimeLength;
    float chargeTimer;
    float switchTimer;
    float attackTimer;

    public DamageData DamageData { get { return damageData; } }

    //Constructor
    public WeaponInstance(ItemDefinition itemDefinition, WeaponDefinition weaponDefinition) : base(itemDefinition)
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

        base.itemType = ItemsGeneric.EItemType.Weapon;
    }

    override public void UpdateItem()
    {
        Debug.Log("Update");
        if (state == EWeaponState.Resting)
        {
            //TODO: need to have event that player can call to set attacktrigger to true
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
        if(newState == EWeaponState.Charging)
        {
            Debug.Log("Setstate Charging");
            attackTriggered = false;
            chargeTimer = 0;
            //TODO: charging animation
        }
        else if (newState == EWeaponState.Attacking)
        {
            Debug.Log("Setstate Attacking");
            attackTimer = 0;
            //TODO: trigger attack animation
        }
        else if (newState == EWeaponState.Resting)
        {
            Debug.Log("Setstate Resting");
            //TODO: disable attack anim
        }
        else if (newState == EWeaponState.Switching)
        {
            Debug.Log("Setstate Switching");
            switchTimer = 0;
        }
        state = newState;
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
    }

    //Function for jab melee
    public void OnJab(HonkInstance weaponHolder)
    {
        if (isAttackDone()) { return; }

        Vector3 holderForward = weaponHolder.honkObject.transform.forward;
        Vector3 holderPosition = weaponHolder.honkObject.transform.position;

        holderForward.y = 0;
        RaycastHit hitInfo = new RaycastHit(); //stores raycast info
        Debug.DrawLine(holderPosition, holderPosition + holderForward, Color.red);
        if (Physics.Raycast(holderPosition, holderForward, out hitInfo, weaponDefinition.rangeLength))
        {
            GameObject hitObject = hitInfo.collider.gameObject;
            IHealth targetHealth;
            if (hitObject.TryGetComponent<IHealth>(out targetHealth))
            {
                targetHealth.ReceiveAttack(damageData.CreateCopy()); // add any player damage buffs here!
                Debug.Log("Enemy Hit");
            }
        }
        else
        {
            Debug.Log("No Enemy in Range");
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
}