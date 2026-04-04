// File Created: 02/09/2026
// Author: Michael Vogl
// A derivative class for slingshot weapons with special sling-shotting functionality

// Ver 0.0.1: 03/09/2025: 
// +Modified existing slingshot definition to work with melee weapons which have a primary attack

using AudioEnums;
using PrimordialInterfaces;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static PlayerObject;
using static UnityEditor.Experimental.GraphView.GraphView;

[CreateAssetMenu(fileName = "WeaponSnowshovelDefinition", menuName = "Game Data/Item Definitions/WeaponSnowshovel")]
public class WeaponSnowshovelDefinition : WeaponDefinition
{
    HonkObject honkObject;
    WeaponDefinition myDefinition;
    WeaponInstance myInstance;
    bool isAttackReady;

    public int BonusChargedKnockback;
    public int BonusChargedStagger;
    public int BonusChargedDamage;
    DamageData baseDamageData;

    Vector3 ChargeDirection;
    float ChargeDuration = .5f;
    public float MaxChargeDuration = .5f;
    public float MaxChargeAoeCooldownDuration = .25f;
    float ChargeAoeCooldownDuration = .25f;
    Coroutine chargeCoroutine;
    bool isCharging = false;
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
        isCharging = false;
    }

    public override void OverrideUpdate(HonkObject honkObject)
    {
        //i dunno what to do here
        if (isAttackReady)
        {
            if (isCharging)
            {
                isAttackReady = false;
                return;
            }
            if (PlayerObject.playerObjectInstance.HoldingFire)
            {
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
        if (isCharging)
        {
            return;
        }
        honkObject = inHonkObject;
        myDefinition = inMyDefinition;
        myInstance = inMyWeaponInstance;
        isAttackReady = true;
    }

    private void ChargeAttack()
    {
        ChargeDirection = myInstance.weaponHolder.honkObject.transform.forward;
        ChargeDuration = MaxChargeDuration * Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime, 0.0f, 1.0f);
        if (myInstance.weaponHolder.honkObject is PlayerObject pO)
        {
            pO.OverrideAnimatorController(ChargeAttackOverride);
            pO.InstantRotateToFaceInput();
            pO.StartDash(ChargeDuration);
            chargeCoroutine = pO.StartCoroutine(ChargeAttackCoroutine());
        }
        myInstance.honkObject.transform.SetLocalPositionAndRotation(
             ChardedweaponEquippedPosition,
             Quaternion.Euler(ChardedweaponEquippedRotation)
            );
        myInstance.honkObject.transform.localScale = ChardedweaponEquippedScale;
    }

    IEnumerator ChargeAttackCoroutine()
    {
        if (myInstance.weaponHolder.honkObject is PlayerObject pO)
        {
            isCharging = true;
            ChargeAoeCooldownDuration = 0.0f;
            while ((ChargeDuration -= Time.deltaTime) > 0.0f)
            {
                pO.moveVector = ChargeDirection;
                pO.OverrideAnimatorController(ChargeAttackOverride);

                if ((ChargeAoeCooldownDuration -= Time.deltaTime) < 0.0f)
                {
                    ChargeAoeCooldownDuration = MaxChargeAoeCooldownDuration;
                    Vector3 attackPoint;
                    if (!myInstance.myHand || IgnoreHandPosition)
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
                        myInstance.DamageData.attackKnockback += (int)(BonusChargedKnockback * Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime, 0.0f, 1.0f));
                        myInstance.DamageData.attackStagger += (int)(BonusChargedStagger * Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime, 0.0f, 1.0f));
                        myInstance.DamageData.attackDamage += (int)(BonusChargedDamage * Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime, 0.0f, 1.0f));
                        wO.TriggerAoeAttack(attackPoint);
                    }
                    else
                    {
                        Debug.LogWarning("AOE ATTACK ATTEMPTED, BUT NO WEAPON OBJECT FOUND!");
                    }
                }
                yield return null;
            }
            pO.StopDash();
            pO.moveVector = Vector2.zero;
            pO.OverrideAnimatorController(myDefinition.AnimatorOverride);
            myInstance.honkObject.transform.SetLocalPositionAndRotation(
             (myInstance.myDefinition as WeaponDefinition).weaponEquippedPosition,
             Quaternion.Euler((myInstance.myDefinition as WeaponDefinition).weaponEquippedRotation)
            );
            myInstance.honkObject.transform.localScale = (myInstance.myDefinition as WeaponDefinition).weaponEquippedScale;
            isCharging = false;
        }
    }

    private void PrimaryAttack()
    {
        myInstance.OnDirectAttack(true);
    }
}