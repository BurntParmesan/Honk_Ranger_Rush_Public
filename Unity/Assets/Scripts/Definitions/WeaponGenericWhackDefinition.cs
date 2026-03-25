// File Created: 03/25/2026
// Author: Michael Vogl
// A generic class for whacking things with

// Ver 0.0.1: 03/25/2026: 
// +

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
    }

    /* Update the positions of the slingshot lines */
    public override void OverrideUpdate(HonkObject honkObject)
    {
        if (!isArmed) return;

        maxUses--;
        if (maxUses <= 0)
        {
            //drop the object
            (myInstance.weaponHolder as PlayerInstance).playerInventory.slotA.UnequipItem((myInstance.weaponHolder.honkObject as PlayerObject).playerHand);
            (myInstance.weaponHolder as PlayerInstance).playerInventory.slotA.RemoveItem(true);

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

        isArmed = true;

        inMyWeaponInstance.OnDirectAttack(true);
    }
}