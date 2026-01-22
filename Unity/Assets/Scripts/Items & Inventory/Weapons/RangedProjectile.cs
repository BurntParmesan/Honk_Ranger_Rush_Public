using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using Unity.VisualScripting;

// File Created: 06/10/2025
// Author: Aimee Shields
// A class that controls the behaviour of a ranged projectile spawned and 
// fired by an equipped Ranged Weapon. The basic iteration of this initializes
// with a direction vector and given speed, and will move at speed per tick
// until it collides with an obstacle or despawns.
//
// Ver. 0.01: 06/10/2025: Aimee Shields
// + Initial version, sets up direction and speed of projectile
// + Projectile despawns after amt of time

// Ver. 0.02: 20/10/2025: Aimee Shields
// + Projectile now inherits damagedata from weapon
//
// Ver. 0.03: 30/10/2025: Aimee Shields
// + Projectile now delivers damage to hit entity
//
// Ver. 0.04: 26/11/2025: Michael Vogl
// + Removed Start()
// + Migrated Destroy call to Init()
// - Removed unused direction
// - Removed redundant speed
// - Made lifespan public as projecileLifespan
// + Converted damageData and DamageData to DamageData { get; private set; }
// - Removed damageData since it already comes from the origin weapon
// + Added placeholder variable for destroyParticlePrefab
//
// Ver. 0.05: 16/01/2026: Michael Vogl
// + Added Projectile Mode
// + Added arcing projectiles

public class RangedProjectile : MonoBehaviour
{
    protected enum EProjectileMode
    {
        None,
        Straight,
        Arc
    }

    //                  Projectile Configuration                //
    [Header("Projectile Configuration")]
    public float projectileLifespan;
    public float gravityAmount = -9.8f;
    EProjectileMode projectileMode;

    //NOT IMPLEMENTED -> public GameObject destroyParticlePrefab;

    //                      Runtime Variables                   //
    WeaponInstance originWeapon;
    float speedPerTick;
    Vector3 myVelocity;


    /* Initialize the projectile using the data from the weapon which fired it
    * -Move the projectile each frame, locked to deltaTime
    * -Destroy the projectile if it exceeds its range          */
    public void Init(WeaponInstance weapon, Vector3 velocity = default(Vector3))
    {
        originWeapon = weapon;
        speedPerTick = originWeapon.myDefinition.projectileSpeed;

        if (velocity == default(Vector3))
        { 
            velocity = new Vector3(0, 0, 0);
            projectileMode = EProjectileMode.Straight;
        }
        else
        {
            projectileMode = EProjectileMode.Arc;
        }

        myVelocity = velocity;

        Destroy(this.gameObject, projectileLifespan);
    }

    /* Update the projectile
     * -Move the projectile each frame, locked to deltaTime
     * -Destroy the projectile if it exceeds its range          */
    void FixedUpdate()
    {
        /*
        switch (projectileMode)
        {
            case EProjectileMode.Straight:
                transform.Translate(Vector3.forward * Time.deltaTime * speedPerTick);
                break;
            case EProjectileMode.Arc:
                transform.position += myVelocity * speedPerTick * Time.fixedDeltaTime;
                myVelocity.y += gravityAmount;
                break;
            case EProjectileMode.None:
            default:
                break;
        }
        */

        transform.position += myVelocity * Time.fixedDeltaTime;

        if (Vector3.Distance(originWeapon.honkObject.transform.position, transform.position) > originWeapon.myDefinition.weaponRange.magnitude)
            DestroyProjectile();
    }

    /* Utility function to destroy this projectile
     * -Any cleanup and/or particle effect triggers (for explosions, etc) go here   */
    public void DestroyProjectile()
    {
        //Destroy(this.gameObject);
    }

    /* Hit things and damage them
     * -Send damage stats to hit enemy
     * -Destroy projectile
     * -Proc buff-related code          */
    public void OnCollisionEnter(UnityEngine.Collision other)
    {
        HonkObject? hitEntity = null;

        if (other.gameObject.TryGetComponent<HonkObject>(out hitEntity))
        {
            if (hitEntity as PlayerObject || other.collider.CompareTag("Player"))
                return;

            hitEntity.honkEntity.ReceiveAttack(originWeapon.DamageData);
        }

        //DestroyProjectile();
    }
}