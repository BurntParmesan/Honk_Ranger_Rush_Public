// File Created: 02/09/2026
// Author: Michael Vogl
// A derivative class for throwable weapons

// Ver 0.0.1: 03/09/2025: 
// +duplicated framework of the stick sword

// Ver 0.0.2: 03/25/2025: 
// +Expanded implementation with correct charge levels and scalars for max charge time, charge power scalar and charge cutoff

// Ver 0.0.2: 03/25/2025: 
// +Added 

using AudioEnums;
using System.Collections;
using UnityEngine;
using static TutorialManager;

[CreateAssetMenu(fileName = "WeaponThrowableDefinition", menuName = "Game Data/Item Definitions/WeaponThrowable")]
public class WeaponThrowableDefinition : WeaponDefinition
{
    HonkObject honkObject;
    WeaponDefinition myDefinition;
    WeaponInstance myInstance;
    public bool isArmed;
    public float chargePowerScalar = 1.0f;
    public float maxChargeTime = 2.0f;
    public float chargeCutoff = 0.3f;
    public float weaponSprayPercentage = 0.025f;        //Adds inaccuracy
    private int usesLeft;
    public int maxUses = 1;                             //Maximum amount of times you can use this weapon before it drops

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
            if (PlayerObject.playerObjectInstance.heldFireTime > chargeCutoff)
            {
                weaponChargeAmount = (PlayerObject.playerObjectInstance.heldFireTime / maxChargeTime);
                ChargeAttack(honkObject, myDefinition, myInstance);

                if (GameManager.Instance.inTutorial)
                {
                    if (TutorialManager.Instance.tutorials[ETutorialType.RangedAttack].IsActive)
                    {
                        TutorialManager.Instance.CompleteTutorial(ETutorialType.RangedAttack);
                    }
                }
            }
            else
            {
            }

            isArmed = false;
            weaponChargeAmount = 0;
            myInstance.DamageData = baseDamageData;

            usesLeft--;
            if (usesLeft <= 0)
            {
                //drop the object
                (myInstance.weaponHolder as PlayerInstance).playerInventory.slotA.UnequipItem((myInstance.weaponHolder.honkObject as PlayerObject).playerHand);
                (myInstance.weaponHolder as PlayerInstance).playerInventory.slotA.RemoveItem(true);
                (myInstance.weaponHolder as PlayerInstance).honkObject.playerUI?.BuildAbilitySlots();

                Destroy(myInstance.honkObject.gameObject);
            }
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

        weaponChargeAmount = 0;
    }
    
    private void ChargeAttack(HonkObject honkObject, WeaponDefinition myDefinition, WeaponInstance myWeaponInstance)
    {
        float calculatedAttackDamage = weaponChargeAmount * damageDataModifiers.attackDamage * chargePowerScalar;
        myInstance.DamageData.attackDamage = (int)calculatedAttackDamage;

        RangedProjectile firedProjectile = GameObject.Instantiate(
            myDefinition.projectilePrefab,
            (honkObject as WeaponObject).firePosition.position,
            (honkObject as WeaponObject).firePosition.rotation
        ).GetComponent<RangedProjectile>();

        Vector3 projectileDirection = (honkObject as WeaponObject).transform.forward;

        Vector3 bulletSprayVector = new Vector3(Random.Range(-weaponSprayPercentage,weaponSprayPercentage), Random.Range(-weaponSprayPercentage,weaponSprayPercentage), Random.Range(-weaponSprayPercentage,weaponSprayPercentage));

        firedProjectile.Init(myWeaponInstance, (projectileDirection + new Vector3(0, myDefinition.projectileFiringAngle, 0) + bulletSprayVector) * ((myDefinition.projectileSpeed * weaponChargeAmount) * chargePowerScalar));
        
        if (myDefinition.projectileFireParticle)
            GameObject.Instantiate(myDefinition.projectileFireParticle, (honkObject as WeaponObject).firePosition.position, (honkObject as WeaponObject).firePosition.rotation);
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Attack));
    }
}