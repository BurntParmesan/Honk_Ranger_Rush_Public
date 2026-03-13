// File Created: 02/09/2026
// Author: Michael Vogl
// A derivative class for slingshot weapons with special sling-shotting functionality

// Ver 0.0.1: 03/09/2025: 
// +Modified existing slingshot definition to work with melee weapons which have a primary attack

using AudioEnums;
using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "WeaponLacrosseStickDefinition", menuName = "Game Data/Item Definitions/WeaponLacrosseStick")]
public class WeaponLacrosseStickDefinition : WeaponDefinition
{
    HonkObject honkObject;
    WeaponDefinition myDefinition;
    WeaponInstance myInstance;
    public bool isArmed;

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
        }

        if (PlayerObject.playerObjectInstance.HoldFireReleased)
        {
            if (PlayerObject.playerObjectInstance.holdFireTime > 0.3f)
            {            
               ChargeAttack();
            }
            else
            {
                PrimaryAttack();
            }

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
    }
    
    private void ChargeAttack()
    {
    }

    private void PrimaryAttack()
    {
        
    }
}