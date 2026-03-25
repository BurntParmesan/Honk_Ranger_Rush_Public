// File Created: 02/09/2026
// Author: Michael Vogl
// A derivative class for stick sword weapons with special sword-charging functionality

// Ver 0.0.1: 03/09/2025: 
// +Modified existing slingshot definition to work with melee weapons which have a primary attack

// Ver 0.0.2: 03/16/2025: 
// +Added charged attacks

// Ver 0.0.3: 03/18/2025: 
// +Fixed bug where charged attacks would not reset
// +Added charge power scalar
// +Added charge cutoff

// Ver 0.04: 03/23/2025: 
// +Added knockback and stagger multiplier for charge attacks

using AudioEnums;
using UnityEngine;
using System.Collections;
using System.Runtime.Serialization;

[CreateAssetMenu(fileName = "WeaponStickSwordDefinition", menuName = "Game Data/Item Definitions/WeaponStickSword")]
public class WeaponStickSwordDefinition : WeaponDefinition
{
    HonkObject honkObject;
    WeaponDefinition myDefinition;
    WeaponInstance myInstance;
    public bool isArmed;
    public float chargePowerScalar = 1.0f;
    public float chargeCutoff = 0.3f;
    public float maxChargeTime = 2.0f;

    //Yes, we do have some special stuff here
    public override bool OverrideWeaponBehavior()
    {
        return true;
    }

    /* Initializes the stick sword
     */
    public override void OverrideInit(HonkObject honkObject)
    {
    }

    /* Update the positions of the slingshot lines
     * -
     */
    public override void OverrideUpdate(HonkObject honkObject)
    {
        if (!isArmed) return;

        if (PlayerObject.playerObjectInstance.HoldingFire)
        {
            weaponChargeAmount += Time.deltaTime;
        }

        if (PlayerObject.playerObjectInstance.HoldFireReleased)
        {
            if (PlayerObject.playerObjectInstance.heldFireTime > chargeCutoff)
            {            
                ChargeAttack();
            }
            else
            {
                PrimaryAttack();
            }

            damageDataModifiers.attackDamage = baseDamageData.attackDamage;
            damageDataModifiers.attackKnockback = baseDamageData.attackKnockback;
            damageDataModifiers.attackStagger = baseDamageData.attackStagger;
            weaponChargeAmount = 0;

            isArmed = false;
        }
    }

    //What we're doing instead of the default firing behaviour
    public override void Fire(HonkObject inHonkObject, WeaponDefinition inMyDefinition, WeaponInstance inMyWeaponInstance)
    {
        honkObject = inHonkObject;
        myDefinition = inMyDefinition;
        myInstance = inMyWeaponInstance;
        isArmed = true;

        baseDamageData = myInstance.DamageData;
    }
    
    private void ChargeAttack()
    {
        damageDataModifiers = new DamageData(myInstance);
        float calculatedAttackDamage = weaponChargeAmount * damageDataModifiers.attackDamage * chargePowerScalar;
        float calculatedAttackKnockback = weaponChargeAmount * damageDataModifiers.attackKnockback * chargePowerScalar * 3;
        float calculatedAttackStagger = weaponChargeAmount * damageDataModifiers.attackStagger * chargePowerScalar * 2;
        damageDataModifiers.attackDamage = (int)calculatedAttackDamage;
        damageDataModifiers.attackKnockback = (int)calculatedAttackKnockback;
        damageDataModifiers.attackStagger = (int)calculatedAttackStagger;
        myInstance.OnDirectAttack(true);
        //Debug.Log("CHURGED ATTACK OF " + calculatedAttackDamage + " damge");
    }

    private void PrimaryAttack()
    {
        myInstance.OnDirectAttack(true);
    }
}