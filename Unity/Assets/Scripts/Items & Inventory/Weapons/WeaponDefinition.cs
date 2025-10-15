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

[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Scriptable Objects/WeaponDefinition")]
public class WeaponDefinition : ItemDefinition
{
    //range type enum correspondance
    //0 = unknown
    //1 = CloseRangeMelee,
    //2 = ConeAOEMelee,
    //3 = Ranged
    public int weaponRangeType;   
    public int damagePerHit;
    public float attackIntervalSpeed;
    public float attackDurationSpeed;
    public float chargeTime = 0;
    public float knockBack;
    public string weaponName;
    public GameObject ammoPrefab;
    public bool canParry;
    public bool canBlock;
    public bool interuptsAnimations;
    public float switchingDelay = 1.0f; //change to length of switching anim later

}
