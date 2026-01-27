// File Created: 01/26/2026
// Author: Michael Vogl
// A derivative class for gun weapons with special gun functionality

using AudioEnums;
using UnityEngine;
using System.Collections;
using TMPro;

[CreateAssetMenu(fileName = "WeaponGunDefinition", menuName = "Game Data/Item Definitions/WeaponGun")]
public class WeaponGunDefinition : WeaponDefinition
{
    [Header("Gun Configuration")]
    public int shotsPerAttack = 3;
    public float shotInterval = 0.1f;
    public bool holdToFire = false;

    //Yes, we do have some special stuff here
    public override bool OverrideWeaponBehavior()
    {
        return true;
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

            firedProjectile.Init(myWeaponInstance, (projectileDirection + new Vector3(0, myDefinition.projectileFiringAngle, 0)) * myDefinition.projectileSpeed);

            if (myDefinition.projectileFireParticle)
                GameObject.Instantiate(myDefinition.projectileFireParticle, (honkObject as WeaponObject).firePosition.position, (honkObject as WeaponObject).firePosition.rotation);
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Attack));

            yield return new WaitForSeconds(myDefinition.attackIntervalTime);
        }

        yield return null;
    }
}
