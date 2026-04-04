using ItemsGeneric;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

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
//
// Ver. 0.06: 23/01/2026: Michael Vogl
// + Removed projectile modes and made everything affected by gravity
// + Added hit particles
//
// Ver. 0.07: 26/01/2026: Michael Vogl
// + Made hit particles conditional
//
// Ver. 0.08: 19/02/2026: Thomas Rozon
// + Added null check for originWeapon.honkObject checking destroy condition
//
// Ver. 0.09: 29/03/2026: Thomas Rozon
// + Projectile looks in the direciton they are moving

// Ver  0.0.7: 03/04/2026: Felix Turgeon
// +Added hit effect
public class RangedProjectile : MonoBehaviour
{
    //                  Projectile Configuration                //
    [Header("Projectile Configuration")]
    public float projectileLifespan;
    public float gravityAmount = -9.8f;
    public GameObject? hitParticle;

    //NOT IMPLEMENTED -> public GameObject destroyParticlePrefab;

    //                      Runtime Variables                   //
    WeaponInstance originWeapon;
    float speedPerTick;
    Vector3 myVelocity;

    Vector3 previousPosition;

    [Header("Weapon Effect Configuration")]
    public GameObject SwingEffect;
    Coroutine WeaponEffectCoroutine;

    /* Initialize the projectile using the data from the weapon which fired it
    * -Move the projectile each frame, locked to deltaTime
    * -Destroy the projectile if it exceeds its range                               */
    public void Init(WeaponInstance weapon, Vector3 velocity)
    {
        originWeapon = weapon;
        speedPerTick = originWeapon.myDefinition.projectileSpeed;

        myVelocity = velocity;
        previousPosition = transform.position;

        transform.LookAt(transform.position + velocity);

        Destroy(this.gameObject, projectileLifespan);
        PlayWeaponEffect(EWeaponType.Swing, 100.0f);
    }

    public void Update()
    {
        //Rotate the projectile towards the direction vector
        Vector3 headingDirection = (transform.position - previousPosition).normalized;
        Quaternion headingChange = Quaternion.FromToRotation(transform.forward, headingDirection);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, transform.localRotation * headingChange, Time.deltaTime * 3);

        if (originWeapon == null)
        {
            Debug.LogError("Origin weapon is null!");
        }

        if (originWeapon.weaponHolder == null)
        {
            Debug.LogError("Origin weaponholder is null!");
            Debug.LogError(originWeapon.weaponHolder);
        }
    }

    /* Update the projectile
     * -Move the projectile each frame, locked to deltaTime
     * -Destroy the projectile if it exceeds its range                              */
    void FixedUpdate()
    {
        //Apply gravity and move the projectile in the direction in which it travels
        myVelocity.y += gravityAmount;
        transform.position += myVelocity * Time.fixedDeltaTime;

        if (originWeapon.honkObject != null)
        {
            if (Vector3.Distance(originWeapon.honkObject.transform.position, transform.position) > originWeapon.myDefinition.weaponRange.magnitude)
                DestroyProjectile();
        }

        previousPosition = transform.position;
    }

    /* Utility function to destroy this projectile
     * -Any cleanup and/or particle effect triggers (for explosions, etc) go here   */
    public void DestroyProjectile()
    {
        particleTrailFollower[] trailFollowers = gameObject.GetComponentsInChildren<particleTrailFollower>();
        foreach (particleTrailFollower trail in trailFollowers)
        {
            trail.Detatch();
        }

        Destroy(this.gameObject);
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
            if (originWeapon.weaponHolder as PlayerInstance != null)
            {
                if (hitEntity as PlayerObject || other.collider.CompareTag("Player"))
                    return;

                hitEntity.honkEntity.ReceiveAttack(originWeapon.DamageData);

                if (hitParticle)
                    Instantiate(hitParticle, transform.position, transform.rotation);
            }

            else if(originWeapon.weaponHolder as EnemyInstance != null)
            {
                if (hitEntity as EnemyObject || other.collider.CompareTag("Enemy"))
                    return;

                hitEntity.honkEntity.ReceiveAttack(originWeapon.DamageData);

                if (hitParticle)
                    Instantiate(hitParticle, transform.position, transform.rotation);
            }
        }

        DestroyProjectile();
    }

    public void PlayWeaponEffect(EWeaponType AttackType, float EffectDuration)
    {
            if (SwingEffect)
            {
                SwingEffect.GetComponent<VisualEffect>().enabled = true;
            }

            if (WeaponEffectCoroutine != null)
            {
                StopCoroutine(WeaponEffectCoroutine);
            }
            WeaponEffectCoroutine = StartCoroutine(UpdateWeaponEffect(AttackType, (EffectDuration > 0.0f ? EffectDuration : 0.75f)));
        
    }

    IEnumerator UpdateWeaponEffect(EWeaponType AttackType, float effectDuration)
    {
        while ((effectDuration -= Time.deltaTime) > 0.0f)
        {
            yield return null;
        }
        StopWeaponEffect(AttackType);
    }

    public void StopWeaponEffect(EWeaponType AttackType)
    {

        if (SwingEffect)
        {
            SwingEffect.GetComponent<VisualEffect>().enabled = false;
        }
    }

}