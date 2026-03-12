// File created: 11/03/2026:
// Author: Thomas Rozon
// Controls a goose drone spawned by GooseWarriors
//
// Ver 0.01: 23/09/2025: Thomas Rozon
// + Creation of script

using InstanceTools;
using UnityEngine;
using UnityEngine.XR;

public class GooseDrone : MonoBehaviour
{
    DamageData damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(gameObject.GetComponent<WeaponObject>().honkEntity == null)
        {
            gameObject.GetComponent<WeaponObject>().honkEntity = SharedTools.CreateWeaponInstance(gameObject.GetComponent<WeaponObject>().honkEntity.myDefinition);
            damage = gameObject.GetComponent<WeaponObject>().honkEntity.DamageData;
        }
    }

    public void OnCollisionEnter(UnityEngine.Collision other)
    {
        

        HonkObject? hitEntity = null;

        if (other.gameObject.TryGetComponent<HonkObject>(out hitEntity))
        {
            if (hitEntity as PlayerObject || other.collider.CompareTag("Player"))
            {
                hitEntity.honkEntity.ReceiveAttack(damage);
                this.gameObject.GetComponent<BoxCollider>().enabled = false;
            }
        }
    }
}
