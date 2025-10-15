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
public class WeaponBase : ItemInstance
{
    // Range Type, can add more if needed
    public enum E_WeaponRangeType
    { 
        unknown = 0,
        CloseRangeMelee = 1, // ie. brass knuckles, knives. direct hits. high risk high reward
        ConeAOEMelee = 2, // hatchets, swords, street signs. knockback and range is nice but not as powerful
        RangedProjectiles = 3, //guns, bows, rocks. ejecting anything from your inventory temporarily gives it this property.
    }

    public enum E_WeaponState
    { 
        unknown = 0,
        Attacking = 1,
        Resting = 2,    // Equipped but not attacking   
        Unequipped = 3  
    }

    // Weapon definition parameters
    [SerializeField]
    public WeaponDefinition weaponDefinition;
    //private int damagePerHit;
    //private float attackIntervalSpeed; //the number of seconds between discrete attacks
    //private float attackDurationSpeed; //the amount of time it takes to perform one attack
    //private float knockBack;           //knockback weapon force- less for close range, more for aoe
    //private E_WeaponRangeType rangeType;
    //private E_WeaponState state;
    //private string weaponName;

    DamageData damageData;
    // If ranged:
	// enum for ammuntiontype model- scriptableobject for mesh?
    RangedProjectile projectile;
    GameObject ammoPrefab;

    //Owner
    GameObject weaponHolder;
    // Getters
    //public int DamagePerHit { get { return damagePerHit; }  }
    //public float AttackIntervalSpeed { get { return attackIntervalSpeed; } }
    //public float AttackDurationSpeed { get { return attackDurationSpeed; } }
    //public float KnockBack { get { return knockBack; } }
    //public E_WeaponRangeType RangeType { get { return rangeType; } }
    //public E_WeaponState State { get { return state; } }
    //public string WeaponName { get { return weaponName; } }

    public DamageData DamageData { get { return damageData; } }


    //Constructor
    public WeaponBase(ItemDefinition itemDefinition, WeaponDefinition weaponDefinition) : base(itemDefinition)
    {
        Init(weaponDefinition);
    }

    public void Init(WeaponDefinition definition)
    {
        weaponDefinition = definition;
        //damagePerHit = weaponDefinition.damagePerHit;
        //attackIntervalSpeed = weaponDefinition.attackIntervalSpeed;
        //attackDurationSpeed = weaponDefinition.attackDurationSpeed;
        //knockBack = weaponDefinition.knockBack;
        //rangeType = (E_WeaponRangeType)weaponDefinition.weaponRangeType;
        //weaponName = weaponDefinition.weaponName;

        damageData = new DamageData(this);
        ammoPrefab = weaponDefinition.ammoPrefab;
    }

    public void OnFire(GameObject weaponHolder)
    {
        if (rangeType == E_WeaponRangeType.RangedProjectiles)
        {
            //RangedProjectile firedProjectile = new RangedProjectile(weaponHolder.transform.forward, attackDurationSpeed, damagePerHit);
            GameObject firedProjectile = GameObject.Instantiate(ammoPrefab, weaponHolder.transform.position, weaponHolder.transform.rotation);
            firedProjectile.GetComponent<RangedProjectile>().Init(weaponHolder.transform.forward, attackDurationSpeed, damagePerHit);
            
        }
    }

}
