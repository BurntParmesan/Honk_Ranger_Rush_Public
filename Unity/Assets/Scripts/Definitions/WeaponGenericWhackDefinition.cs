// File Created: 03/25/2026
// Author: Michael Vogl
// A generic class for whacking things with

// Ver 0.0.1: 03/25/2026: 
// +Initial implementation

// Ver 0.0.1: 03/27/2026: 
// +Added usesLeft so that the definition will reset when the weapon is dropped. It seems that everything which shares the definition at runtime gets dropped automatically since the definitions are shared and reset when execution ends

using AudioEnums;
using UnityEngine;
using System.Collections;
using System.Runtime.Serialization;

[CreateAssetMenu(fileName = "WeaponGenericWhackDefinition", menuName = "Game Data/Item Definitions/WeaponGenericWhack")]
public class WeaponGenericWhackDefinition : WeaponDefinition
{
    HonkObject honkObject;
    WeaponDefinition myDefinition;
    WeaponInstance myInstance;
    public bool isArmed = false;
    private int usesLeft;
    public int maxUses = 4;                             //Maximum amount of times you can use this weapon before it drops

    //Yes, we do have some special stuff here
    public override bool OverrideWeaponBehavior()
    {
        return true;
    }

    /* Initializes the stick sword
     */
    public override void OverrideInit(HonkObject honkObject)
    {
        usesLeft = maxUses;
    }

    /* Update the positions of the slingshot lines */
    public override void OverrideUpdate(HonkObject honkObject)
    {
        if (!isArmed) return;

        usesLeft--;
        if (usesLeft <= 0)
        {
            //drop the object
            (myInstance.weaponHolder as PlayerInstance).playerInventory.slotA.UnequipItem((myInstance.weaponHolder.honkObject as PlayerObject).playerHand);
            (myInstance.weaponHolder as PlayerInstance).playerInventory.slotA.RemoveItem(true);
            (myInstance.weaponHolder as PlayerInstance).honkObject.playerUI?.BuildAbilitySlots();

            Destroy(myInstance.honkObject.gameObject);
        }

        isArmed = false;
    }

    //What we're doing instead of the default firing behaviour
    public override void Fire(HonkObject inHonkObject, WeaponDefinition inMyDefinition, WeaponInstance inMyWeaponInstance)
    {
        honkObject = inHonkObject;
        myDefinition = inMyDefinition;
        myInstance = inMyWeaponInstance;

        if (inMyWeaponInstance.OnDirectAttack(true))
            isArmed = true;
    }
}