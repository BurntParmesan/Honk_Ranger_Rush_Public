// File Created: 02/09/2026
// Author: Michael Vogl
// A derivative class for slingshot weapons with special sling-shotting functionality

// Ver 0.0.1: 03/09/2025: 
// +Modified existing slingshot definition to work with melee weapons which have a primary attack

using AudioEnums;
using PrimordialInterfaces;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR;

[CreateAssetMenu(fileName = "WeaponMalletDefinition", menuName = "Game Data/Item Definitions/WeaponMallet")]
public class WeaponMalletDefinition : WeaponDefinition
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
        //i dunno what to do here
    }

    //What we're doing instead of the default firing behaviour
    public override void Fire(HonkObject inHonkObject, WeaponDefinition inMyDefinition, WeaponInstance inMyWeaponInstance)
    {
        honkObject = inHonkObject;
        myDefinition = inMyDefinition;
        myInstance = inMyWeaponInstance;
        if (PlayerObject.playerObjectInstance.holdFireTime > 0.3f)
        {
            ChargeAttack();
        }
        else
        {
            PrimaryAttack();
        }
        PlayerObject.playerObjectInstance.holdFireTime = 0.0f;

    }

    private void ChargeAttack()
    {
        //do aoe here
        Debug.Log("woag im charged and attacking");
    }

    private void PrimaryAttack()
    {
        //honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), EWeaponState.Attacking)), 0, true, true, 0.2f, 1, 1);
        Debug.Log("im attacking");

        Collider[] hitObject = null;

        Vector3 attackPoint;

        //Calculate the origin of the attack hitbox
        if (!myInstance.myHand)
        {
            attackPoint = myInstance.honkObject.transform.position +
                (myInstance.weaponHolder.honkObject.transform.forward * myDefinition.weaponRange.z * 0.5f);
        }

        else
        {
            attackPoint = myInstance.myHand.transform.position +
                (myInstance.myHand.transform.forward * myDefinition.weaponRange.z * 0.5f);
        }

        //Check for the attack
        hitObject = Physics.OverlapBox(attackPoint, myDefinition.weaponRange / 2, myInstance.weaponHolder.honkObject.transform.rotation);

        //Draw debug if needed
        if ((myInstance.DamageData.attackOrigin.honkObject as WeaponObject).gizmosEnabled)
        {
            //DrawAttackDebug(attackPoint, myDefinition.weaponRange, hitObject);
            (myInstance.DamageData.attackOrigin.honkObject as WeaponObject).DebugAttackHitbox(myDefinition.weaponRange, attackPoint, myInstance.weaponHolder.honkObject.transform.rotation);
        }

        HitboxEffectController hitboxEffect = myInstance.weaponHolder.honkObject.gameObject.GetComponent<HitboxEffectController>();

        if (hitboxEffect != null)
        {
            hitboxEffect.TriggerEffect(myDefinition, attackPoint);
        }

        if (hitObject == null)
            return;

        //Returns all colliders in range, we filter for hit entities and send damage data
        foreach (Collider hit in hitObject)
        {
            if (hit.gameObject == myInstance.weaponHolder.honkObject.gameObject)
                continue;

            //preventing enemies from damaging each other
            if (hit.gameObject.GetComponent<HonkObject>() is EnemyObject && myInstance.weaponHolder.honkObject is EnemyObject)
            {
                continue;
            }
            else
            {
                if (myInstance.DamageData.attackOrigin.weaponHolder == null) { Debug.LogError("null"); }

                if (hit.gameObject.TryGetComponent<HonkObject>(out HonkObject honkObject))
                {
                    honkObject.honkEntity.ReceiveAttack(myInstance.DamageData);
                }
                else if (hit.gameObject.TryGetComponent<IHealth>(out IHealth damageObject))
                {
                    damageObject.ReceiveAttack(myInstance.DamageData);
                }
            }
        }
    }
}