using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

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
// Ver. 0.02: 30/10/2025: Aimee Shields
// + Projectile now delivers damage to hit entity


public class RangedProjectile : MonoBehaviour
{
    // Variables
    WeaponInstance weaponInstance;
    private Vector3 direction;  //Travel direction, overridden if we implement homing projectiles as buff
    private float speedPerTick;
    private float lifespan;     //Time in world before despawning if it doesnt hit

    DamageData damageData;
    public DamageData DamageData { get { return damageData; } }


    //Timer
    float lifeTimer;

    // Here's where stuff like rigidbody goes when that exists

    public RangedProjectile()
    {
    }

    public void Init(WeaponInstance weapon)
    {
        damageData = new DamageData(weapon);
        this.direction = weapon.weaponHolder.honkObject.transform.forward; // TODO: fix when aim becomes decoupled from faced direction
        this.speedPerTick = weapon.weaponDefinition.rangeLength; // projectiles travel range length per tick
        this.lifespan = 5; 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, lifespan);
    }

    // Update is called once per frame
    void Update()
    {
        //Vector3 projectilePosition = transform.position;
        //projectilePosition = projectilePosition + (direction * speedPerTick);
        transform.Translate(transform.forward * Time.deltaTime * speedPerTick);
    }

    void DestroyProjectile()
    {
        //Any cleanup and/or particle effects like explosions go here
        Destroy(this.gameObject);
    }

    public void OnCollisionEnter(UnityEngine.Collision other)
    {
        //send damage stats to hit enemy
        //destroy projectile
        //can be conditional if piercing bullets buff implemented

        HonkEntity? hitEntity = null;

        if (other.gameObject.TryGetComponent<HonkEntity>(out hitEntity))
        {
            hitEntity.ReceiveAttack(damageData);
        }

        DestroyProjectile();
    }

}
