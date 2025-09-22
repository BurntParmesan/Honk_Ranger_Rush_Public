using UnityEngine;

// File Created: 22/09/2025
// Author: Aimee Shields
// Weapon definition settings that instatiate the weapon base
// into any type of weapon required.
//
//
// Ver. 0.01: 22/09/2025: Aimee Shields
// 

[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Scriptable Objects/WeaponDefinition")]
public class WeaponDefinition : ItemDefinition
{
    public int weaponRangeType;
    public float damagePerHit;
    public float attackIntervalSpeed;
    public float attackDurationSpeed;
    public float knockBack;
    public string weaponName;
}
