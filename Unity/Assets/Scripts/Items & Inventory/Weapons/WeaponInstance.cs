using UnityEngine;


// File Created: 22/09/2025
// Author: Aimee Shields
// Basic weapon class that can be initialized as any number of weapon types.
//
// Ver. 0.01: 22/09/2025: Aimee Shields
// +Weapon initializes itself using provided information from the weapon definition
// +Properties are accessible by the player for combat use

// Ver. 0.02: 06/10/2025: Aimee Shields
// +Added framework functionality for ranged weapon types//

// Ver. 0.03: 11/10/2025: Felix Turgeon
// +Updated to use new DamageData Struct
// -Commented out original weapon properties, as they're all in DamageData. Though I want to discuss this with the group before fully deleting[System.Serializable]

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
        Unequipped = 4  
    }

    E_WeaponState state;
    bool attackTriggered = false;

    // Weapon definition parameters
    [SerializeField]
    public WeaponDefinition weaponDefinition;
    DamageData damageData;

    RangedProjectile projectile;
    GameObject ammoPrefab;

    //Owner
    GameObject weaponHolder;

    //Timing Data


    public DamageData DamageData { get { return damageData; } }

    //Constructor
    public WeaponInstance(ItemDefinition itemDefinition, WeaponDefinition weaponDefinition) : base(itemDefinition)
    {
        Init(weaponDefinition);
    }

    public void Init(WeaponDefinition definition)
    {
        weaponDefinition = definition;
        damageData = new DamageData(this);
        ammoPrefab = weaponDefinition.ammoPrefab;
    }

    public void Update()
    {
        if (state == E_WeaponState.Resting)
        {
            //TODO: need to have event that player can call to set attacktrigger to true

            if (attackTriggered) 
            {
                attackTriggered = false;
                state = E_WeaponState.Charging;
            }

        }
        else if (state == E_WeaponState.Charging)
        {
            //TODO: ADD VARS FOR CHARGED WEAPONS HERE
            state = E_WeaponState.Attacking;
        }
        else if (state == E_WeaponState.Attacking)
        {
            if (DamageData.rangeType == E_WeaponRangeType.Jab)
            {
                OnJab();
            }
            else if (DamageData.rangeType == E_WeaponRangeType.Swing)
            {
                OnSwing();
            }
            else if (DamageData.rangeType == E_WeaponRangeType.Ranged)
            {
                OnFire(weaponHolder);
            }
        }
        else if (state == E_WeaponState.Unequipped)
        {
            // Do Nothing
        }
    }





    //Function for swing melee
    public void OnSwing()
    {

    }

    //Function for jab melee
    public void OnJab()
    {

    }

    public void OnFire(GameObject weaponHolder)
    {
        if (DamageData.rangeType == E_WeaponRangeType.Ranged)
        {
            //RangedProjectile firedProjectile = new RangedProjectile(weaponHolder.transform.forward, attackDurationSpeed, damagePerHit);
            GameObject firedProjectile = GameObject.Instantiate(ammoPrefab, weaponHolder.transform.position, weaponHolder.transform.rotation);
            firedProjectile.GetComponent<RangedProjectile>().Init(weaponHolder.transform.forward, DamageData.attackDurationSpeed, DamageData.damagePerHit);
            
        }
    }

}
