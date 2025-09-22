using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;


// File Created: 22/09/2025
// Author: Aimee Shields
// Basic weapon class that can be initialized as any number of weapon types.
//
// Ver. 0.01: 22/09/2025: Aimee Shields
// 

[System.Serializable]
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
    private WeaponDefinition weaponDefinition;
    private float damagePerHit;
    private float attackIntervalSpeed; //the number of seconds between discrete attacks
    private float attackDurationSpeed; //the amount of time it takes to perform one attack
    private float knockBack;           //knockback weapon force- less for close range, more for aoe
    private E_WeaponRangeType rangeType;
    private E_WeaponState state;
    private string weaponName;

    // Getters
    public float DamagePerHit { get { return damagePerHit; }  }
    public float AttackIntervalSpeed { get { return attackIntervalSpeed; } }
    public float AttackDurationSpeed { get { return attackDurationSpeed; } }
    public float KnockBack { get { return knockBack; } }
    public E_WeaponRangeType RangeType { get { return rangeType; } }
    public E_WeaponState State { get { return state; } }
    public string WeaponName { get { return weaponName; } }


    //Constructor
    public WeaponBase(ItemDefinition itemDefinition, WeaponDefinition weaponDefinition) : base(itemDefinition)
    {
        Init(weaponDefinition);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Retrieve weapon info from a settings file
        damagePerHit = weaponDefinition.damagePerHit;
        attackIntervalSpeed = weaponDefinition.attackIntervalSpeed;
        attackDurationSpeed = weaponDefinition.attackDurationSpeed;
        knockBack = weaponDefinition.knockBack;
        rangeType = (E_WeaponRangeType) weaponDefinition.weaponRangeType;
        weaponName = weaponDefinition.weaponName;
    }

    // Update is called once per frame
    void Update()
    {
        // FSM
        if (state == E_WeaponState.Resting)
        {
            //weapon visible, don't do damage
        }
        else if (state == E_WeaponState.Attacking)
        {
            Vector3 tempPos = Vector3.zero; // TEMP
            Vector3 tempFwd = Vector3.forward; // TEMP
            Attack(tempPos, tempFwd);
        }
        

    }

    void Attack(Vector3 ownerPosition, Vector3 ownerForward)
    {
        if (rangeType == E_WeaponRangeType.CloseRangeMelee) 
        { 
            //Raycast to target, miss if not close or in right direction. 
        }
        else if (rangeType == E_WeaponRangeType.ConeAOEMelee)
        {
            //raycast forward, cone is ~50 deg to either side.

        }
        else if (rangeType == E_WeaponRangeType.RangedProjectiles)
        {
            //Raycast forward, spawn and fire a projectile 
        }

    }
}
