// File Created: 01/26/2026
// Author: Michael Vogl
// A derivative class for gun weapons with special gun functionality

// Ver 0.0.2: 02/02/2025: Michael Vogl
// + Added functionality for holding and releasing the fire button
// + Bullets now fire using the attack interval
// + Weapon now reloads according to the weapon cooldown timer
// + Added Weapon Spray

// Ver 0.0.3: 02/09/2026: Michael Vogl
// + Added override init function
// + Added override update function

using AudioEnums;
using UnityEngine;
using System.Collections;
using TMPro;

[CreateAssetMenu(fileName = "WeaponGunDefinition", menuName = "Game Data/Item Definitions/WeaponGun")]
public class WeaponGunDefinition : WeaponDefinition
{
    [Header("Gun Configuration")]
    public int shotsPerAttack = 3;
    public bool holdToFire = false;
    public float weaponSprayPercentage = 0.025f;

    //Yes, we do have some special stuff here
    public override bool OverrideWeaponBehavior()
    {
        return true;
    }

    //No special sauce for overriding here at the start
    public override void OverrideInit(HonkObject honkObject = null)
    {
        base.OverrideInit();
        return;
    }

    public override void OverrideUpdate(HonkObject honkObject)
    {
        return;
    }

    //What we're doing instead of the default firing behaviour
    public override void Fire(HonkObject honkObject, WeaponDefinition myDefinition, WeaponInstance myWeaponInstance)
    {
        PlayerObject.playerObjectInstance.StartCoroutine(FireRepeatedly((honkObject as WeaponObject), myDefinition, myWeaponInstance));
    }

    private IEnumerator FireRepeatedly(HonkObject honkObject, WeaponDefinition myDefinition, WeaponInstance myWeaponInstance)
    {
        for (int i = 0; i < shotsPerAttack; i++)
        {
            RangedProjectile firedProjectile = GameObject.Instantiate(
                myDefinition.projectilePrefab,
                (honkObject as WeaponObject).firePosition.position,
                (honkObject as WeaponObject).firePosition.rotation
            ).GetComponent<RangedProjectile>();

            Vector3 projectileDirection = (honkObject as WeaponObject).transform.forward;

            Vector3 bulletSprayVector = new Vector3(Random.Range(-weaponSprayPercentage,weaponSprayPercentage), Random.Range(-weaponSprayPercentage,weaponSprayPercentage), Random.Range(-weaponSprayPercentage,weaponSprayPercentage));

            firedProjectile.Init(myWeaponInstance, (projectileDirection + new Vector3(0, myDefinition.projectileFiringAngle, 0) + bulletSprayVector) * myDefinition.projectileSpeed);

            if (myDefinition.projectileFireParticle)
                GameObject.Instantiate(myDefinition.projectileFireParticle, (honkObject as WeaponObject).firePosition.position, (honkObject as WeaponObject).firePosition.rotation);
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Attack));

            //If they're holding down the fire button, just keep going!
            if (PlayerObject.playerObjectInstance.HoldingFire && holdToFire && i == shotsPerAttack -1)
            {
                i = 0;
                yield return new WaitForSeconds(myDefinition.attackChargeTime);
                //PlayerObject.playerObjectInstance.StartCoroutine(WeaponCooldown(myDefinition.attackChargeTime));
            }

            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Weapon, EAudioAction.WeaponGunFire));

            yield return new WaitForSeconds(myDefinition.attackIntervalTime);
        }

        yield return null;
    }
}
