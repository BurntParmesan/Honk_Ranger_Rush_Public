using UnityEngine;
using UnityEngine.Rendering;

// File Created: 06/10/2025
// Author: Aimee Shields
// A class that controls the behaviour of a ranged projectile spawned and 
// fired by an equipped Ranged Weapon. The basic iteration of this initializes
// with a direction vector and given speed, and will move at speed per tick
// until it collides with an obstacle or despawns.
//
// Ver. 0.01: 06/10/2025: Aimee Shields
// +

public class RangedProjectile : MonoBehaviour
{
    // Variables
    private Vector3 direction;  //Travel direction, overridden if we implement homing projectiles as buff
    private float speedPerTick;
    private int damageDealt;
    private float lifespan;     //Time in world before despawning if it doesnt hit
    

    //public GameObject projectileMesh; //Assign projectile mesh according to weapon def
    
    //Timer
    float lifeTimer;

    // Here's where stuff like rigidbody goes when that exists

    public RangedProjectile()
    {
    }

    public void Init(Vector3 direction, float speed, int damageDealt)
    {
        this.direction = direction;
        this.speedPerTick = speed;
        this.damageDealt = damageDealt;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lifespan = 4;   // hardcode test number, can adjust later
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

    private void OnHitEnemy(int damage)
    {
        //send damage stats to hit enemy
        //destroy projectile
        //can be conditional if piercing bullets buff implemented
        DestroyProjectile();
    }

}
