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

[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Scriptable Objects/WeaponDefinition")]
public class WeaponDefinition : ItemDefinition
{
    //range type enum correspondance
    //0 = unknown
    //1 = CloseRangeMelee,
    //2 = ConeAOEMelee,
    //3 = Ranged
    public int weaponRangeType;
    public float rangeLength;
    public int damagePerHit;
    public float attackIntervalLength;
    public float attackDuration;
    public float cooldown; //How long the cooldown between attacks is
    public float duration; //How long it takes the attack to execute when triggered    public float chargeTime = 0;
    public float knockBack;
    public string weaponName;
    public GameObject ammoPrefab;
    public bool canParry;
    public bool canBlock;
    public bool interuptsAnimations;
    public float switchingDelay = 1.0f; //change to length of switching anim later
    

}
