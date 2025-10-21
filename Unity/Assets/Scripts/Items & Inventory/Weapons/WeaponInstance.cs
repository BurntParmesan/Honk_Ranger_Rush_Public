using PrimordialInterfaces;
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
public class WeaponInstance : ItemInstance
{
    // Range Type, can add more if needed
    public enum E_WeaponRangeType
    {
        unknown = 0,
        Jab = 1, // ie. brass knuckles, knives. direct hits. high risk high reward
        Swing = 2, // hatchets, swords, street signs. knockback and range is nice but not as powerful
        Ranged = 3, //guns, bows, rocks. ejecting anything from your inventory temporarily gives it this property.
    }

    public enum E_WeaponState
    {
        unknown = 0,
        Charging = 1,
        Attacking = 2,
        Resting = 3,    // Equipped but not attacking   
        Switching = 4
    }

    E_WeaponState state;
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
        state = E_WeaponState.Resting;

        base.itemType = ItemsGeneric.EItemType.Weapon;
    }

    override public void UpdateItem()
    {
        Debug.Log("Update");
        if (state == E_WeaponState.Resting)
        {
            //TODO: need to have event that player can call to set attacktrigger to true
            //Debug.Log("Rest");
            if (attackTriggered)
            {
                SetState(E_WeaponState.Charging);
            }

        }
        else if (state == E_WeaponState.Charging)
        {
            //Skip straight to attack for noncharging weapons
            if (chargeTimeLength == 0)
            {
                SetState(E_WeaponState.Attacking);
            }

            chargeTimer += Time.deltaTime;
            if (chargeTimer >= chargeTimeLength)
            {
                chargeTimer = 0;
                SetState(E_WeaponState.Attacking);
            }
        }
        else if (state == E_WeaponState.Attacking)
        {
            if (DamageData.rangeType == E_WeaponRangeType.Jab)
            {
                OnJab(weaponHolder);
            }
            else if (DamageData.rangeType == E_WeaponRangeType.Swing)
            {
                OnSwing(weaponHolder);
            }
            else if (DamageData.rangeType == E_WeaponRangeType.Ranged)
            {
                OnFire(weaponHolder);
            }
        }
        else if (state == E_WeaponState.Switching)
        {
            switchTimer += Time.deltaTime;
            if (switchTimer >= weaponDefinition.switchingDelay)
            {
                SetState(E_WeaponState.Attacking);
            }
        }
    }


    // Put anything that needs to proc ONCE when the state changes here
    public void SetState(E_WeaponState newState)
    {
        if (newState == E_WeaponState.Charging)
        {
            Debug.Log("Setstate Charging");
            attackTriggered = false;
            chargeTimer = 0;
            //TODO: charging animation
        }
        else if (newState == E_WeaponState.Attacking)
        {
            Debug.Log("Setstate Attacking");
            attackTimer = 0;
            //TODO: trigger attack animation
        }
        else if (newState == E_WeaponState.Resting)
        {
            Debug.Log("Setstate Resting");
            //TODO: disable attack anim
        }
        else if (newState == E_WeaponState.Switching)
        {
            Debug.Log("Setstate Switching");
            switchTimer = 0;
        }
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

        if (DamageData.rangeType == E_WeaponRangeType.Ranged)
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
            SetState(E_WeaponState.Resting);
            attackTimer = 0;
            return true;
        }
        else
        {
            return false;
        }
    }

}
