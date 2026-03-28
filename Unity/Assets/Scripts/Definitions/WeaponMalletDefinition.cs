// File Created: 02/09/2026
// Author: Michael Vogl
// A derivative class for slingshot weapons with special sling-shotting functionality

// Ver 0.0.1: 03/09/2025: 
// +Modified existing slingshot definition to work with melee weapons which have a primary attack

using PrimordialInterfaces;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

[CreateAssetMenu(fileName = "WeaponMalletDefinition", menuName = "Game Data/Item Definitions/WeaponMallet")]
public class WeaponMalletDefinition : WeaponDefinition
{
    HonkObject honkObject;
    WeaponDefinition myDefinition;
    WeaponInstance myInstance;
    bool isAttackReady;
    
    public int BonusChargedKnockback;
    public int BonusChargedStagger;
    public int BonusChargedDamage;
    DamageData baseDamageData;

    public AnimatorOverrideController ChargeAttackOverride;

    public Vector3 ChardedweaponEquippedPosition;                      //The offset position for when the weapon spawns
    public Vector3 ChardedweaponEquippedRotation;                      //The offset rotation for when the weapon spawns
    public Vector3 ChardedweaponEquippedScale;                         //The scale scalar for when the weapon spawns
    public override bool OverrideWeaponBehavior()
    {
        return true;
    }

    public override void OverrideInit(HonkObject honkObject)
    {

    }

    public override void OverrideUpdate(HonkObject honkObject)
    {
        //i dunno what to do here
        if (isAttackReady)
        {
            if (PlayerObject.playerObjectInstance.HoldingFire)
            {
                Debug.Log("wait... we're charging this thing nasty style");
            }
            else
            {
                baseDamageData = myInstance.DamageData;
                if (PlayerObject.playerObjectInstance.heldFireTime > 0.3f)
                {
                    ChargeAttack();
                }
                else
                {
                    PrimaryAttack();
                }
                myInstance.DamageData = baseDamageData;
                isAttackReady = false;
                PlayerObject.playerObjectInstance.holdFireTime = 0.0f;

            }
        }
    }

    //What we're doing instead of the default firing behaviour
    public override void Fire(HonkObject inHonkObject, WeaponDefinition inMyDefinition, WeaponInstance inMyWeaponInstance)
    {
        honkObject = inHonkObject;
        myDefinition = inMyDefinition;
        myInstance = inMyWeaponInstance;
        isAttackReady = true;
    }

    private void ChargeAttack()
    {
        //do aoe here
        Debug.Log("woag im charged and attacking");
        PlayerObject.playerObjectInstance.OverrideAnimatorController(ChargeAttackOverride);
        myInstance.weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), EWeaponState.Attacking)), 0, true, true, 0.2f, 1, 1);
        myInstance.weaponHolder.honkObject.Play((EAnimation)Enum.Parse(typeof(EAnimation), Enum.GetName(typeof(EWeaponState), EWeaponState.Attacking)), 1, true, true, 0.2f, 1, 1);
        myInstance.honkObject.transform.SetLocalPositionAndRotation(
            ChardedweaponEquippedPosition,
            Quaternion.Euler(ChardedweaponEquippedRotation)
           );
        myInstance.honkObject.transform.localScale = ChardedweaponEquippedScale;

        myInstance.honkObject.StartCoroutine(EndOfChargeAttackCleanup());

        PrimaryAttack();
        //add a short delay here so it can do the animation,
        //aoe execution here
        Vector3 attackPoint;
        if (!myInstance.myHand)
        {
            attackPoint = myInstance.weaponHolder.honkObject.transform.position +
                (myInstance.weaponHolder.honkObject.transform.forward * myDefinition.weaponRange.z * 0.5f);
        }
        else
        {
            attackPoint = myInstance.myHand.transform.position +
                (myInstance.myHand.transform.forward * myDefinition.weaponRange.z * 0.5f);
        }
        if (myInstance.honkObject is WeaponObject wO)
        {
            wO.honkEntity = myInstance;
            myInstance.DamageData.attackKnockback +=(int) (BonusChargedKnockback * Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime,0.0f,1.0f));
            myInstance.DamageData.attackStagger +=(int) (BonusChargedStagger * Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime,0.0f,1.0f));
            myInstance.DamageData.attackDamage +=(int) (BonusChargedDamage * Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime,0.0f,1.0f));
            wO.TriggerAoeAttack(attackPoint);
        }
        else
        {
            Debug.LogWarning("AOE ATTACK ATTEMPTED, BUT NO WEAPON OBJECT FOUND!");
        }
    }
    IEnumerator EndOfChargeAttackCleanup()
    {

        yield return new WaitForSeconds(1.0f);
        myInstance.honkObject.transform.SetLocalPositionAndRotation(
            (myInstance.myDefinition as WeaponDefinition).weaponEquippedPosition,
            Quaternion.Euler((myInstance.myDefinition as WeaponDefinition).weaponEquippedRotation)
           );
        myInstance.honkObject.transform.localScale = (myInstance.myDefinition as WeaponDefinition).weaponEquippedScale;
        PlayerObject.playerObjectInstance.OverrideAnimatorController(myDefinition.AnimatorOverride);

    }
    private void PrimaryAttack()
    {
        //just stolen from the base on direct attack 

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