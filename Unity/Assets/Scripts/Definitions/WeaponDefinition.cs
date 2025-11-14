using ItemsGeneric;
using UnityEngine;

// File Created: 22/09/2025
// Author: Aimee Shields
// Weapon definition settings that instatiate the weapon base
// into any type of weapon required.
//
// Ver. 0.01: 22/09/2025: Aimee Shields
// +Created the file
// +Added basic weapon data
// 
// Ver. 0.02: 11/10/2025: Felix Turgeon
// +Added properties for parry, block, and if it interrupts animations
//
// Ver. 0.03: 17/10/2025: Aimee Shields
// +Fixed xooldown and duration names for clarity
// +Added property for weapon range length
//
// Ver. 0.04: 22/10/2025: Michael Vogl
// +Changed weaponRangeType to the enum EWeaponRangeType
// +Removed WeaponName and replaced all references to it with WeaponDefinition.name, as it already inherits that property
// +Unified menuName with other scriptable objects
//
// Ver. 0.05: 01/11/2025: Filipe Botelho
// +added Vector3 equipedPosition,equipedRotation and equipedScale to attach the weapon to the player @see InventorySlot.EquipItem(GameManager)

// Ver. 0.06 14/11/2025: Michael Vogl
// +Cleaned up code for code review
//
[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Game Data/Item Definitions/Weapon")]
public class WeaponDefinition : ItemDefinition
{
    //Base class overrides
    public override EItemType itemType => EItemType.Weapon;

    public EWeaponRangeType weaponRangeType;
    public float rangeLength;
    public int damagePerHit;
    public float attackIntervalLength;
    public float attackDuration;
    public float cooldown;                                                      //How long the cooldown between attacks is
    public float duration;                                                      //How long it takes the attack to execute when triggered    public float chargeTime = 0;
    public float switchingDelay = 1.0f;                                         //change to length of switching anim later
    public float knockBack;

    public bool canParry;
    public bool canBlock;
    public bool interuptsAnimations;

    public GameObject ammoPrefab;

    //Weapon equiped POS, ROT and scale
    public Vector3 equipedPosition;
    public Vector3 equipedRotation;
    public Vector3 equipedScale = new Vector3(1f,1f,1f);
}
